using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using AstatRadon.Core.Models;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Npgsql;
using SkiaSharp;

namespace AstatRadon.Server;

internal static class CommunityEndpoints
{
    private static readonly SemaphoreSlim ProfileImageValidationGate = new(1, 1);
    private static readonly HashSet<string> ProfileVisibilityKeys = new(StringComparer.Ordinal)
    {
        "displayName", "about", "specialization", "skills", "languages", "operatingSystems", "interests", "github",
        "experience", "avatar", "banner", "customLinks", "achievements", "activity"
    };
    private const long MaximumProfileImagePixels = 2_097_152;
    private static readonly string[] NewsCategories = ["Platform Update", "Security Advisory", "Announcement", "New Tools", "Maintenance", "Research"];
    private static readonly string[] AllowedMessageReactions = ["👍", "❤️", "😂", "🎉", "👀", "🙏"];
    private static readonly string[] ForumCategories = ["General", "OSINT Research", "Red Team", "Blue Team", "Digital Forensics", "Programming", "Tool Requests", "Bug Reports", "Showcase"];
    private static readonly string[] LegacyForumCategories = ["Research", "Questions", "Tools", "Security", "Community"];
    private static readonly IReadOnlyDictionary<string,(int Answer,string? Achievement)> Courses = new Dictionary<string,(int,string?)>(StringComparer.Ordinal)
    {
        ["osint-fundamentals"]=(1,"investigator"), ["ethical-hacking"]=(1,null), ["digital-forensics"]=(1,null),
        ["network-security"]=(0,"network_hunter"), ["web-security"]=(1,"cyber_defender"),
        ["linux-fundamentals"]=(1,null), ["programming"]=(1,"code_master"), ["ctf-challenges"]=(1,null),
        ["digital-privacy"]=(1,"digital_ghost")
    };
    private static readonly IReadOnlyDictionary<string,(string Answer,string Difficulty,int Xp)> CtfChallenges = new Dictionary<string,(string,string,int)>(StringComparer.Ordinal)
    {
        ["lab-base64-warmup"]=("ASTAT{offline_lab}","Beginner",50),
        ["lab-auth-source"]=("198.51.100.23","Easy",100),
        ["lab-evidence-sha256"]=("7C14DC8C50F0ECD91F49F037DFBF50101FAB322866029A3D4E49E3A655E6BA3B","Medium",250),
        ["lab-auth-pattern"]=("password-spray","Hard",500),
        ["lab-auth-timeline"]=("00:03:42","Expert",750),
        ["lab-version-applicability"]=("affected","Medium",150)
    };
    public static void Map(WebApplication app, NpgsqlDataSource? db, Guid? ownerAccountId, IPasswordHasher<string> passwordHasher, string? totpEncryptionKey)
    {
        app.MapGet("/achievements/catalog", () => Results.Ok(AchievementProgression.Catalog.Values
            .Select((item,index) => new { code = item.Hidden ? $"hidden_{index+1:00}" : item.Code,
                title = item.Hidden ? "Скрытое достижение" : item.Title,
                description = item.Hidden ? "Выполните особые условия, чтобы открыть этот значок." : item.Description,
                category = item.Category, rarity = item.Hidden ? "Hidden" : item.Rarity,
                condition = item.Hidden ? "Скрытое условие" : item.Condition,
                icon = item.Hidden ? "lock-keyhole" : item.Icon, xpReward = item.XpReward, hidden = item.Hidden,
                seasonal = item.Seasonal, limited = item.Limited, availableUntil = item.AvailableUntil }).ToArray()));
        app.MapGet("/academy/catalog", async (HttpContext ctx,CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            try
            {
                ctx.Response.Headers.CacheControl="no-store";
                var catalog = JsonNode.Parse(await GetAcademyCatalogJsonAsync(db, ct))!.AsArray();
                foreach (var course in catalog) course?.AsObject().Remove("correct");
                return Results.Content(catalog.ToJsonString(), "application/json; charset=utf-8");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch { return Results.StatusCode(503); }
        });
        app.MapGet("/account/admin/academy/catalog", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct);
            if (actor is null) return Results.Unauthorized();
            if (!await HasPermission(db, actor.Value.Id, actor.Value.Role, ownerAccountId, PlatformPermission.ManageAcademy, ct)) return Results.StatusCode(403);
            ctx.Response.Headers.CacheControl="no-store";
            ctx.Response.Headers["X-Content-Type-Options"]="nosniff";
            return Results.Content(await GetAcademyCatalogJsonAsync(db, ct), "application/json; charset=utf-8");
        });
        app.MapPut("/account/admin/academy/catalog", async (HttpContext ctx, AcademyCatalogWriteRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var content = request.Courses.ValueKind == JsonValueKind.Array ? request.Courses.GetRawText() : "";
            if (!ValidAcademyCatalog(content, out var count)) return Results.BadRequest(new { message = "Каталог не прошёл проверку структуры, размеров или тестовых ответов." });
            await using var connection = await db.OpenConnectionAsync(ct);
            await using var tx = await connection.BeginTransactionAsync(ct);
            var actor = await LockedActor(connection, tx, ctx, ct);
            if (actor is null) return Results.Unauthorized();
            var authority = await RolePermissions.ReadAssignmentSnapshotAsync(connection, tx, actor.Value.Role, actor.Value.Role, actor.Value.Role, ownerAccountId == actor.Value.Id, ct);
            if (!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAcademy))) return Results.StatusCode(403);
            await using (var save = new NpgsqlCommand("INSERT INTO astatradon.academy_catalog(singleton,content,updated_by,updated_at) VALUES(true,$1::jsonb,$2,now()) ON CONFLICT(singleton) DO UPDATE SET content=excluded.content,updated_by=excluded.updated_by,updated_at=excluded.updated_at", connection, tx))
            {
                save.Parameters.AddWithValue(content); save.Parameters.AddWithValue(actor.Value.Id); await save.ExecuteNonQueryAsync(ct);
            }
            await using (var audit = new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'academy_catalog_updated',$2)", connection, tx))
            {
                audit.Parameters.AddWithValue(actor.Value.Id); audit.Parameters.AddWithValue($"Учебный каталог обновлён · курсов: {count}"); await audit.ExecuteNonQueryAsync(ct);
            }
            await tx.CommitAsync(ct);
            return Results.Ok(new { saved = true, courses = count, updatedAt = DateTimeOffset.UtcNow });
        });
        app.MapPost("/academy/quiz/check", async (HttpContext ctx, AcademyCompletionRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct);
            if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl="no-store";
            if (request.CourseId is null || request.CourseId.Length > 48) return Results.BadRequest();
            var correct = await GetAcademyAnswerAsync(db, request.CourseId, ct);
            return correct is null ? Results.NotFound() : Results.Ok(new { correct = request.AnswerIndex == correct.Value });
        });
        app.MapGet("/forum/topics", async (HttpContext ctx,string? q,string? category,int? limit,bool? bookmarked,CancellationToken ct) =>
        {
            ctx.Response.Headers.CacheControl="no-store";
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(category is not null&&!ForumCategories.Concat(LegacyForumCategories).Contains(category,StringComparer.Ordinal))return Results.BadRequest();
            var query=string.IsNullOrWhiteSpace(q)?null:q.Trim();if(query?.Length>100)return Results.BadRequest();var take=Math.Clamp(limit??30,1,50);
            await using var cmd=db.CreateCommand("""
                SELECT t.id,t.category,t.title,t.body,t.pinned,t.locked,t.created_at,t.updated_at,a.name,a.public_id,a.role,
                (SELECT count(*) FROM astatradon.forum_posts p WHERE p.topic=t.id AND p.deleted_at IS NULL),
                EXISTS(SELECT 1 FROM astatradon.forum_subscriptions fs WHERE fs.topic=t.id AND fs.account=$1),t.author=$1,t.tags,
                (SELECT count(*)::int FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.helpful),
                (SELECT count(*)::int FROM astatradon.forum_votes v WHERE v.topic=t.id AND NOT v.helpful),
                (SELECT v.helpful FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.account=$1 LIMIT 1),
                (SELECT count(*)::int FROM astatradon.forum_topic_views v WHERE v.topic=t.id),
                EXISTS(SELECT 1 FROM astatradon.forum_bookmarks b WHERE b.topic=t.id AND b.account=$1),
                COALESCE((SELECT json_agg(json_build_object('emoji',r.emoji,'count',r.reaction_count,'reacted',r.reacted))::text
                          FROM (SELECT emoji,count(*) AS reaction_count,bool_or(account=$1) AS reacted
                                FROM astatradon.forum_topic_reactions WHERE topic=t.id GROUP BY emoji) r),'[]')
                FROM astatradon.forum_topics t JOIN astatradon.accounts a ON a.id=t.author
                WHERE t.deleted_at IS NULL AND ($2::text IS NULL OR t.category=$2) AND ($3::text IS NULL OR t.title ILIKE '%'||$3||'%' OR t.body ILIKE '%'||$3||'%')
                  AND ($4::boolean IS NULL OR EXISTS(SELECT 1 FROM astatradon.forum_bookmarks b WHERE b.topic=t.id AND b.account=$1)=$4)
                ORDER BY t.pinned DESC,t.updated_at DESC LIMIT $5
                """);
            cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue((object?)category??DBNull.Value);cmd.Parameters.AddWithValue((object?)query??DBNull.Value);cmd.Parameters.AddWithValue((object?)bookmarked??DBNull.Value);cmd.Parameters.AddWithValue(take);
            await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),category=rd.GetString(1),title=rd.GetString(2),body=rd.GetString(3),pinned=rd.GetBoolean(4),locked=rd.GetBoolean(5),createdAt=rd.GetDateTime(6),updatedAt=rd.GetDateTime(7),author=rd.GetString(8),astatId=rd.GetInt64(9),role=rd.GetString(10),replies=rd.GetInt64(11),subscribed=rd.GetBoolean(12),own=rd.GetBoolean(13),tags=rd.GetFieldValue<string[]>(14),helpful=rd.GetInt32(15),notHelpful=rd.GetInt32(16),myVote=rd.IsDBNull(17)?(bool?)null:rd.GetBoolean(17),views=rd.GetInt32(18),bookmarked=rd.GetBoolean(19),reactions=JsonSerializer.Deserialize<JsonElement>(rd.GetString(20))});return Results.Ok(rows);
        });
        app.MapPost("/forum/topics",async(HttpContext ctx,ForumTopicRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var tags=(request.Tags??[]).Select(x=>(x??"").Trim()).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).Take(9).ToArray();
            if(request.Title?.Trim().Length is <4 or >140||request.Body?.Trim().Length is <1 or >12000||!ForumCategories.Contains(request.Category,StringComparer.Ordinal)||tags.Length>8||tags.Any(x=>x.Length>24||x.Any(c=>!char.IsLetterOrDigit(c)&&c is not '_' and not '-')))return Results.BadRequest();
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.forum_topics(author,category,title,body,tags) VALUES($1,$2,$3,$4,$5) RETURNING id");cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Category);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Body!.Trim());cmd.Parameters.AddWithValue(tags);var id=(long)(await cmd.ExecuteScalarAsync(ct))!;return Results.Created($"/forum/topics/{id}",new{id});
        });
        app.MapPut("/forum/topics/{id:long}",async(HttpContext ctx,long id,ForumTopicRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var tags=(request.Tags??[]).Select(x=>(x??"").Trim()).Where(x=>x.Length>0).Distinct(StringComparer.OrdinalIgnoreCase).Take(9).ToArray();
            if(request.Title?.Trim().Length is <4 or >140||request.Body?.Trim().Length is <1 or >12000||!ForumCategories.Contains(request.Category,StringComparer.Ordinal)||tags.Length>8||tags.Any(x=>x.Length>24||x.Any(c=>!char.IsLetterOrDigit(c)&&c is not '_' and not '-')))return Results.BadRequest();
            await using var cmd=db.CreateCommand("UPDATE astatradon.forum_topics SET category=$3,title=$4,body=$5,tags=$6,updated_at=now() WHERE id=$1 AND author=$2 AND deleted_at IS NULL AND NOT locked RETURNING id");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Category);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Body!.Trim());cmd.Parameters.AddWithValue(tags);
            return await cmd.ExecuteScalarAsync(ct) is null?Results.NotFound():Results.NoContent();
        });
        app.MapPut("/forum/topics/{id:long}/vote",async(HttpContext ctx,long id,ForumVoteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Helpful is null){await using var remove=db.CreateCommand("DELETE FROM astatradon.forum_votes WHERE topic=$1 AND account=$2");remove.Parameters.AddWithValue(id);remove.Parameters.AddWithValue(actor.Value.Id);await remove.ExecuteNonQueryAsync(ct);return Results.NoContent();}
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var selfCheck=connection.CreateCommand())
            {
                selfCheck.Transaction=tx;selfCheck.CommandText="SELECT EXISTS(SELECT 1 FROM astatradon.forum_topics WHERE id=$1 AND author=$2 AND deleted_at IS NULL)";selfCheck.Parameters.AddWithValue(id);selfCheck.Parameters.AddWithValue(actor.Value.Id);
                if((bool)(await selfCheck.ExecuteScalarAsync(ct)??false))return Results.BadRequest(new{error="Нельзя голосовать за собственную тему."});
            }
            await using(var vote=connection.CreateCommand())
            {
                vote.Transaction=tx;vote.CommandText="INSERT INTO astatradon.forum_votes(topic,account,helpful) SELECT t.id,$2,$3 FROM astatradon.forum_topics t WHERE t.id=$1 AND t.deleted_at IS NULL AND t.author<>$2 ON CONFLICT(topic,account) DO UPDATE SET helpful=EXCLUDED.helpful,created_at=now()";
                vote.Parameters.AddWithValue(id);vote.Parameters.AddWithValue(actor.Value.Id);vote.Parameters.AddWithValue(request.Helpful.Value);
                if(await vote.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();
            }
            if(request.Helpful.Value)
            {
                Guid? authorId=null;
                await using(var lockAuthor=connection.CreateCommand())
                {
                    lockAuthor.Transaction=tx;lockAuthor.CommandText="SELECT a.id FROM astatradon.accounts a JOIN astatradon.forum_topics t ON t.author=a.id WHERE t.id=$1 AND t.deleted_at IS NULL FOR UPDATE OF a";lockAuthor.Parameters.AddWithValue(id);
                    var locked=await lockAuthor.ExecuteScalarAsync(ct);if(locked is Guid ownerId)authorId=ownerId;
                }
                if(authorId is null){await tx.CommitAsync(ct);return Results.NotFound();}
                await using var award=connection.CreateCommand();award.Transaction=tx;award.CommandText="""
                    INSERT INTO astatradon.xp_events(account,event_key,source,amount)
                    SELECT t.author,'forum-helpful:'||t.id::text,'forum_helpful',25
                    FROM astatradon.forum_topics t
                    WHERE t.id=$1 AND t.deleted_at IS NULL AND t.author=$2
                      AND (SELECT count(*) FROM astatradon.forum_votes v JOIN astatradon.accounts voter ON voter.id=v.account
                           WHERE v.topic=t.id AND v.helpful AND v.account<>t.author AND voter.confirmed AND voter.deleted_at IS NULL
                             AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=v.account AND (m.blocked OR m.suspended_until>now())))>=3
                      AND (SELECT count(*) FROM astatradon.xp_events x
                           WHERE x.account=t.author AND x.source='forum_helpful' AND x.created_at>now()-interval '24 hours')<5
                    ON CONFLICT(account,event_key) DO NOTHING
                    RETURNING account
                    """;award.Parameters.AddWithValue(id);award.Parameters.AddWithValue(authorId.Value);
                if(await award.ExecuteScalarAsync(ct) is Guid rewardedAccountId)
                {
                    await using var addXp=connection.CreateCommand();addXp.Transaction=tx;addXp.CommandText="UPDATE astatradon.accounts SET xp=xp+25 WHERE id=$1";addXp.Parameters.AddWithValue(rewardedAccountId);await addXp.ExecuteNonQueryAsync(ct);
                }
            }
            await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapGet("/forum/topics/{id:long}/posts",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            ctx.Response.Headers.CacheControl="no-store";
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var cmd=db.CreateCommand("SELECT p.id,p.body,p.created_at,p.edited_at,a.name,a.public_id,a.role,p.author=$2 FROM astatradon.forum_posts p JOIN astatradon.accounts a ON a.id=p.author JOIN astatradon.forum_topics t ON t.id=p.topic WHERE p.topic=$1 AND p.deleted_at IS NULL AND t.deleted_at IS NULL ORDER BY p.created_at LIMIT 200");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),body=rd.GetString(1),createdAt=rd.GetDateTime(2),editedAt=rd.IsDBNull(3)?(DateTime?)null:rd.GetDateTime(3),author=rd.GetString(4),astatId=rd.GetInt64(5),role=rd.GetString(6),own=rd.GetBoolean(7)});return rows.Count==0?Results.NotFound():Results.Ok(rows);
        });
        app.MapPost("/forum/topics/{id:long}/posts",async(HttpContext ctx,long id,ForumPostRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(request.Body?.Trim().Length is <1 or >8000)return Results.BadRequest();
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.forum_posts(topic,author,body) SELECT t.id,$2,$3 FROM astatradon.forum_topics t WHERE t.id=$1 AND t.deleted_at IS NULL AND NOT t.locked RETURNING id");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Body!.Trim());var newId=await cmd.ExecuteScalarAsync(ct);if(newId is null)return Results.Conflict();await using var touch=db.CreateCommand("UPDATE astatradon.forum_topics SET updated_at=now() WHERE id=$1");touch.Parameters.AddWithValue(id);await touch.ExecuteNonQueryAsync(ct);return Results.Created($"/forum/topics/{id}/posts",new{id=Convert.ToInt64(newId)});
        });
        app.MapPut("/forum/topics/{id:long}/posts/{postId:long}",async(HttpContext ctx,long id,long postId,ForumPostRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(request.Body?.Trim().Length is <1 or >8000)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var update=connection.CreateCommand()){update.Transaction=tx;update.CommandText="UPDATE astatradon.forum_posts p SET body=$4,edited_at=now() FROM astatradon.forum_topics t WHERE p.id=$1 AND p.topic=$2 AND p.author=$3 AND p.topic=t.id AND p.deleted_at IS NULL AND t.deleted_at IS NULL AND NOT t.locked RETURNING p.id";update.Parameters.AddWithValue(postId);update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(actor.Value.Id);update.Parameters.AddWithValue(request.Body!.Trim());if(await update.ExecuteScalarAsync(ct) is null)return Results.NotFound();}
            await using(var touch=connection.CreateCommand()){touch.Transaction=tx;touch.CommandText="UPDATE astatradon.forum_topics SET updated_at=now() WHERE id=$1";touch.Parameters.AddWithValue(id);await touch.ExecuteNonQueryAsync(ct);}await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPut("/forum/topics/{id:long}/subscription",async(HttpContext ctx,long id,ForumSubscriptionRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();await using var cmd=db.CreateCommand(request.Subscribed?"INSERT INTO astatradon.forum_subscriptions(account,topic) SELECT $1,id FROM astatradon.forum_topics WHERE id=$2 AND deleted_at IS NULL ON CONFLICT DO NOTHING":"DELETE FROM astatradon.forum_subscriptions WHERE account=$1 AND topic=$2");cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(id);var count=await cmd.ExecuteNonQueryAsync(ct);return count==0&&!request.Subscribed?Results.NotFound():Results.NoContent();
        });
        app.MapPut("/forum/topics/{id:long}/bookmark",async(HttpContext ctx,long id,ForumBookmarkRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var exists=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.forum_topics WHERE id=$1 AND deleted_at IS NULL)",connection,tx)){exists.Parameters.AddWithValue(id);if(!Convert.ToBoolean(await exists.ExecuteScalarAsync(ct))){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await using(var cmd=new NpgsqlCommand(request.Bookmarked?"INSERT INTO astatradon.forum_bookmarks(account,topic) VALUES($1,$2) ON CONFLICT DO NOTHING":"DELETE FROM astatradon.forum_bookmarks WHERE account=$1 AND topic=$2",connection,tx)){cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(id);await cmd.ExecuteNonQueryAsync(ct);}await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPost("/forum/topics/{id:long}/views",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var record=new NpgsqlCommand("INSERT INTO astatradon.forum_topic_views(topic,account) SELECT id,$2 FROM astatradon.forum_topics WHERE id=$1 AND deleted_at IS NULL ON CONFLICT DO NOTHING",connection,tx)){record.Parameters.AddWithValue(id);record.Parameters.AddWithValue(actor.Value.Id);await record.ExecuteNonQueryAsync(ct);}
            await using(var exists=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.forum_topics WHERE id=$1 AND deleted_at IS NULL)",connection,tx)){exists.Parameters.AddWithValue(id);if(!Convert.ToBoolean(await exists.ExecuteScalarAsync(ct))){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await using var count=new NpgsqlCommand("SELECT count(*)::int FROM astatradon.forum_topic_views WHERE topic=$1",connection,tx);count.Parameters.AddWithValue(id);var views=(int)(await count.ExecuteScalarAsync(ct)??0);await tx.CommitAsync(ct);return Results.Ok(new{views});
        });
        app.MapPost("/forum/topics/{id:long}/reactions",async(HttpContext ctx,long id,ForumReactionRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!AllowedMessageReactions.Contains(request.Emoji,StringComparer.Ordinal))return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);int removed;
            await using(var delete=new NpgsqlCommand("DELETE FROM astatradon.forum_topic_reactions WHERE topic=$1 AND account=$2 AND emoji=$3",connection,tx)){delete.Parameters.AddWithValue(id);delete.Parameters.AddWithValue(actor.Value.Id);delete.Parameters.AddWithValue(request.Emoji);removed=await delete.ExecuteNonQueryAsync(ct);}
            if(removed==0){await using var insert=new NpgsqlCommand("INSERT INTO astatradon.forum_topic_reactions(topic,account,emoji) SELECT id,$2,$3 FROM astatradon.forum_topics WHERE id=$1 AND deleted_at IS NULL ON CONFLICT DO NOTHING",connection,tx);insert.Parameters.AddWithValue(id);insert.Parameters.AddWithValue(actor.Value.Id);insert.Parameters.AddWithValue(request.Emoji);if(await insert.ExecuteNonQueryAsync(ct)==0){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPost("/forum/topics/{id:long}/reports",async(HttpContext ctx,long id,ForumReportRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();await using var cmd=db.CreateCommand("INSERT INTO astatradon.forum_reports(reporter,topic,reason) SELECT $1,id,$3 FROM astatradon.forum_topics WHERE id=$2 AND deleted_at IS NULL RETURNING id");cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Reason!.Trim());var report=await cmd.ExecuteScalarAsync(ct);return report is null?Results.NotFound():Results.Accepted(value:new{id=Convert.ToInt64(report)});
        });
        app.MapGet("/account/admin/forum/reports",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ModerateCommunity,ct))return Results.StatusCode(403);
            await using var cmd=db.CreateCommand("SELECT r.id,r.topic,t.title,r.reason,r.created_at,a.name,a.public_id FROM astatradon.forum_reports r JOIN astatradon.forum_topics t ON t.id=r.topic JOIN astatradon.accounts a ON a.id=r.reporter WHERE r.resolved_at IS NULL ORDER BY r.created_at LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),topicId=rd.GetInt64(1),title=rd.GetString(2),reason=rd.GetString(3),createdAt=rd.GetDateTime(4),reporter=rd.GetString(5),reporterAstatId=rd.GetInt64(6)});return Results.Ok(rows);
        });
        app.MapPut("/account/admin/forum/reports/{id:long}",async(HttpContext ctx,long id,ForumResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity)))return Results.StatusCode(403);
            await using var cmd=connection.CreateCommand();cmd.Transaction=tx;cmd.CommandText="UPDATE astatradon.forum_reports SET resolved_by=$2,resolved_at=now() WHERE id=$1 AND resolved_at IS NULL";cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();
            await using var audit=connection.CreateCommand();audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'forum.report_resolved',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"report:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPut("/account/admin/forum/topics/{id:long}",async(HttpContext ctx,long id,ForumModerationRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            Guid targetId;string targetRole;
            await using(var target=new NpgsqlCommand("SELECT t.author,a.role FROM astatradon.forum_topics t JOIN astatradon.accounts a ON a.id=t.author WHERE t.id=$1 AND t.deleted_at IS NULL AND a.deleted_at IS NULL FOR UPDATE OF t,a",connection,tx))
            {target.Parameters.AddWithValue(id);await using var reader=await target.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();targetId=reader.GetGuid(0);targetRole=reader.GetString(1);}
            var authority=await RolePermissions.ReadModerationSnapshotAsync(connection,tx,actor.Value.Role,targetRole,ownerAccountId==actor.Value.Id,ct);
            var moderator=authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity))&&targetRole!="Owner"&&authority.TargetPriority>0&&authority.MemberPriority>0&&authority.TargetPriority<=authority.MemberPriority;
            var administrator=authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageAccounts))&&targetRole!="Owner"&&authority.TargetPriority>0&&authority.ActorPriority>authority.TargetPriority;
            if(actor.Value.Id==targetId||!(moderator||administrator))return Results.StatusCode(403);
            await using var cmd=connection.CreateCommand();cmd.Transaction=tx;cmd.CommandText="UPDATE astatradon.forum_topics SET pinned=$2,locked=$3,deleted_at=CASE WHEN $4 THEN now() ELSE deleted_at END,updated_at=now() WHERE id=$1 AND deleted_at IS NULL";cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Pinned);cmd.Parameters.AddWithValue(request.Locked);cmd.Parameters.AddWithValue(request.Deleted);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();
            await using var audit=connection.CreateCommand();audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'forum.moderate',$3)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(targetId);audit.Parameters.AddWithValue($"topic:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapGet("/releases",async(CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var cmd=db.CreateCommand("SELECT version,channel,title,notes,download_url,sha256,size_bytes,min_os,published_at FROM astatradon.releases WHERE published_at IS NOT NULL AND withdrawn_at IS NULL ORDER BY published_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{version=rd.GetString(0),channel=rd.GetString(1),title=rd.GetString(2),notes=rd.GetString(3),downloadUrl=rd.GetString(4),sha256=rd.GetString(5),sizeBytes=rd.GetInt64(6),minOs=rd.GetString(7),publishedAt=rd.GetDateTime(8)});return Results.Ok(rows);
        });
        app.MapGet("/account/admin/releases",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);
            await using var cmd=db.CreateCommand("SELECT id,version,channel,title,notes,download_url,sha256,size_bytes,min_os,published_at,withdrawn_at FROM astatradon.releases ORDER BY published_at DESC NULLS LAST,id DESC LIMIT 200");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),version=rd.GetString(1),channel=rd.GetString(2),title=rd.GetString(3),notes=rd.GetString(4),downloadUrl=rd.GetString(5),sha256=rd.GetString(6),sizeBytes=rd.GetInt64(7),minOs=rd.GetString(8),publishedAt=rd.IsDBNull(9)?(DateTime?)null:rd.GetDateTime(9),withdrawnAt=rd.IsDBNull(10)?(DateTime?)null:rd.GetDateTime(10)});return Results.Ok(rows);
        });
        app.MapGet("/roadmap/items",async(string? status,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(status is not null&&!new[]{"Planned","In Development","Testing","Released"}.Contains(status,StringComparer.Ordinal))return Results.BadRequest();await using var cmd=db.CreateCommand("SELECT id,title,description,category,status,priority,updated_at FROM astatradon.roadmap_items WHERE deleted_at IS NULL AND ($1::text IS NULL OR status=$1) ORDER BY array_position(ARRAY['In Development','Testing','Planned','Released'],status),priority DESC,updated_at DESC LIMIT 200");cmd.Parameters.AddWithValue((object?)status??DBNull.Value);await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),title=rd.GetString(1),description=rd.GetString(2),category=rd.GetString(3),status=rd.GetString(4),priority=rd.GetString(5),updatedAt=rd.GetDateTime(6)});return Results.Ok(rows);
        });
        app.MapPost("/account/admin/roadmap",async(HttpContext ctx,RoadmapWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(!ValidRoadmap(request))return Results.BadRequest();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            long id;await using(var cmd=new NpgsqlCommand("INSERT INTO astatradon.roadmap_items(title,description,category,status,priority,updated_by) VALUES($1,$2,$3,$4,$5,$6) RETURNING id",connection,transaction)){cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Description!.Trim());cmd.Parameters.AddWithValue(request.Category!.Trim());cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue(actor.Value.Id);id=(long)(await cmd.ExecuteScalarAsync(ct))!;}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'roadmap.created',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"roadmap:{id} · {request.Title!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/roadmap/items/{id}",new{id});
        });
        app.MapPut("/account/admin/roadmap/{id:long}",async(HttpContext ctx,long id,RoadmapWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(!ValidRoadmap(request))return Results.BadRequest();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            await using(var cmd=new NpgsqlCommand("UPDATE astatradon.roadmap_items SET title=$2,description=$3,category=$4,status=$5,priority=$6,updated_by=$7,updated_at=now() WHERE id=$1 AND deleted_at IS NULL",connection,transaction)){cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Description!.Trim());cmd.Parameters.AddWithValue(request.Category!.Trim());cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'roadmap.updated',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"roadmap:{id} · {request.Title!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.NoContent();
        });
        app.MapDelete("/account/admin/roadmap/{id:long}",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            string? title;await using(var cmd=new NpgsqlCommand("UPDATE astatradon.roadmap_items SET deleted_at=now(),updated_by=$2 WHERE id=$1 AND deleted_at IS NULL RETURNING title",connection,transaction)){cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);title=(string?)await cmd.ExecuteScalarAsync(ct);if(title is null)return Results.NotFound();}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'roadmap.deleted',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"roadmap:{id} · {title}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPost("/account/admin/releases",async(HttpContext ctx,ReleaseWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(!ValidRelease(request))return Results.BadRequest();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            long id;await using(var cmd=new NpgsqlCommand("INSERT INTO astatradon.releases(version,channel,title,notes,download_url,sha256,size_bytes,min_os,published_at,created_by) VALUES($1,$2,$3,$4,$5,$6,$7,$8,now(),$9) RETURNING id",connection,transaction)){cmd.Parameters.AddWithValue(request.Version!.Trim());cmd.Parameters.AddWithValue(request.Channel);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Notes!.Trim());cmd.Parameters.AddWithValue(request.DownloadUrl!.Trim());cmd.Parameters.AddWithValue(request.Sha256!.ToUpperInvariant());cmd.Parameters.AddWithValue(request.SizeBytes);cmd.Parameters.AddWithValue(request.MinOs!.Trim());cmd.Parameters.AddWithValue(actor.Value.Id);id=(long)(await cmd.ExecuteScalarAsync(ct))!;}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'release.published',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"release:{id} · {request.Version!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/releases/{id}",new{id});
        });
        app.MapPut("/account/admin/releases/{id:long}",async(HttpContext ctx,long id,ReleaseWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(!ValidRelease(request))return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            try
            {
                await using var update=new NpgsqlCommand("UPDATE astatradon.releases SET version=$2,channel=$3,title=$4,notes=$5,download_url=$6,sha256=$7,size_bytes=$8,min_os=$9 WHERE id=$1 AND withdrawn_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.releases WHERE version=$2 AND id<>$1) RETURNING version",connection,transaction);
                update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(request.Version!.Trim());update.Parameters.AddWithValue(request.Channel);update.Parameters.AddWithValue(request.Title!.Trim());update.Parameters.AddWithValue(request.Notes!.Trim());update.Parameters.AddWithValue(request.DownloadUrl!.Trim());update.Parameters.AddWithValue(request.Sha256!.ToUpperInvariant());update.Parameters.AddWithValue(request.SizeBytes);update.Parameters.AddWithValue(request.MinOs!.Trim());
                var version=(string?)await update.ExecuteScalarAsync(ct);
                if(version is null)
                {
                    await transaction.RollbackAsync(ct);
                    await using var conflict=db.CreateCommand("SELECT CASE WHEN NOT EXISTS(SELECT 1 FROM astatradon.releases WHERE id=$2 AND withdrawn_at IS NULL) THEN 'missing' WHEN EXISTS(SELECT 1 FROM astatradon.releases WHERE version=$1 AND id<>$2) THEN 'conflict' ELSE 'missing' END");conflict.Parameters.AddWithValue(request.Version!.Trim());conflict.Parameters.AddWithValue(id);
                    return (string)(await conflict.ExecuteScalarAsync(ct))! == "conflict" ? Results.Conflict(new{message="Эта версия уже используется другим релизом."}) : Results.NotFound();
                }
                await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'release.updated',$2)",connection,transaction);
                audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"release:{id} · Обновлена опубликованная версия {version} · {request.Title!.Trim()}");await audit.ExecuteNonQueryAsync(ct);await transaction.CommitAsync(ct);return Results.NoContent();
            }
            catch(PostgresException ex) when(ex.SqlState==PostgresErrorCodes.UniqueViolation)
            {
                await transaction.RollbackAsync(ct);return Results.Conflict(new{message="Эта версия уже используется другим релизом."});
            }
        });
        app.MapDelete("/account/admin/releases/{id:long}",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            string? version;await using(var cmd=new NpgsqlCommand("UPDATE astatradon.releases SET withdrawn_at=now() WHERE id=$1 AND withdrawn_at IS NULL RETURNING version",connection,transaction)){cmd.Parameters.AddWithValue(id);version=(string?)await cmd.ExecuteScalarAsync(ct);if(version is null)return Results.NotFound();}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'release.withdrawn',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"release:{id} · {version}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.NoContent();
        });
        app.MapGet("/status/incidents",async(CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var cmd=db.CreateCommand("SELECT id,component,status,title,message,starts_at,ends_at,created_at,resolved_at FROM astatradon.status_incidents ORDER BY starts_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),component=rd.GetString(1),status=rd.GetString(2),title=rd.GetString(3),message=rd.GetString(4),startsAt=rd.GetDateTime(5),endsAt=rd.IsDBNull(6)?(DateTime?)null:rd.GetDateTime(6),createdAt=rd.GetDateTime(7),resolvedAt=rd.IsDBNull(8)?(DateTime?)null:rd.GetDateTime(8)});return Results.Ok(rows);
        });
        app.MapPost("/account/admin/status/incidents",async(HttpContext ctx,StatusIncidentRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(!ValidIncident(request))return Results.BadRequest();var starts=request.StartsAt??DateTimeOffset.UtcNow;
            await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            long id;await using(var cmd=new NpgsqlCommand("INSERT INTO astatradon.status_incidents(component,status,title,message,starts_at,ends_at,created_by) VALUES($1,$2,$3,$4,$5,$6,$7) RETURNING id",connection,transaction)){cmd.Parameters.AddWithValue(request.Component);cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Message!.Trim());cmd.Parameters.AddWithValue(starts);cmd.Parameters.AddWithValue((object?)request.EndsAt??DBNull.Value);cmd.Parameters.AddWithValue(actor.Value.Id);id=(long)(await cmd.ExecuteScalarAsync(ct))!;}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'status.incident_created',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"incident:{id} · {request.Title!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.Created($"/status/incidents/{id}",new{id});
        });
        app.MapPut("/account/admin/status/incidents/{id:long}/resolve",async(HttpContext ctx,long id,StatusIncidentResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,transaction,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(403);
            await using(var cmd=new NpgsqlCommand("UPDATE astatradon.status_incidents SET resolved_by=$2,resolved_at=now() WHERE id=$1 AND resolved_at IS NULL",connection,transaction)){cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();}
            await using(var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'status.incident_resolved',$2)",connection,transaction)){audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"incident:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}await transaction.CommitAsync(ct);return Results.NoContent();
        });
        app.MapGet("/community/channels", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            var actorRank = await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            await using var cmd = db.CreateCommand("SELECT c.slug,c.title,c.post_mode,c.is_closed FROM astatradon.chat_channels c WHERE " +
                "(array_position($1::text[],c.access_role) IS NOT NULL OR $2='Owner') AND " +
                "(NOT c.is_closed OR EXISTS(SELECT 1 FROM astatradon.chat_channel_members m WHERE m.channel=c.slug AND m.account=$3)) ORDER BY c.created_at");
            cmd.Parameters.AddWithValue(await ChannelAccessRolesAsync(db, actorRank, ct));
            cmd.Parameters.AddWithValue(actorRole);
            cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { slug=rd.GetString(0), title=rd.GetString(1), postMode=rd.GetString(2), isClosed=rd.GetBoolean(3) });
            return Results.Ok(rows);
        });
        app.MapGet("/community/role-catalog", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            if (await Actor(db, ctx, ct) is null) return Results.Unauthorized();
            await using var cmd = db.CreateCommand("SELECT role_key,title,color,icon,priority,assignable FROM astatradon.platform_roles ORDER BY priority DESC,role_key");
            await using var reader = await cmd.ExecuteReaderAsync(ct);
            var roles = new List<object>();
            while (await reader.ReadAsync(ct)) roles.Add(new
            {
                key = reader.GetString(0), title = reader.GetString(1), color = reader.GetString(2),
                icon = reader.GetString(3), priority = reader.GetInt32(4), assignable = reader.GetBoolean(5)
            });
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.Ok(roles);
        });
        app.MapGet("/community/professional-status-catalog", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            if (await Actor(db, ctx, ct) is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            await using var command = db.CreateCommand("SELECT status_key,title,color,icon,display_priority FROM astatradon.professional_statuses ORDER BY display_priority DESC,status_key");
            await using var reader = await command.ExecuteReaderAsync(ct);
            var statuses = new List<object>();
            while (await reader.ReadAsync(ct)) statuses.Add(new
            {
                key = reader.GetString(0), title = reader.GetString(1), color = reader.GetString(2),
                icon = reader.GetString(3), priority = reader.GetInt32(4)
            });
            return Results.Ok(statuses);
        });
        app.MapGet("/community/blocks", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var cmd = db.CreateCommand("SELECT a.public_id,a.name,b.created_at FROM astatradon.chat_user_blocks b JOIN astatradon.accounts a ON a.id=b.blocked WHERE b.blocker=$1 AND a.confirmed AND a.deleted_at IS NULL ORDER BY b.created_at DESC");
            cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { astatId=rd.GetInt64(0), username=rd.GetString(1), createdAt=rd.GetDateTime(2) });
            return Results.Ok(rows);
        });
        app.MapGet("/community/blocks/{astatId:long}", async (HttpContext ctx, long astatId, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var cmd = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b JOIN astatradon.accounts a ON a.id=b.blocked WHERE b.blocker=$1 AND a.public_id=$2 AND a.confirmed AND a.deleted_at IS NULL)");
            cmd.Parameters.AddWithValue(actor.Value.Id); cmd.Parameters.AddWithValue(astatId);
            return Results.Ok(new { blocked=(bool)(await cmd.ExecuteScalarAsync(ct) ?? false) });
        });
        app.MapPost("/community/blocks/{astatId:long}", async (HttpContext ctx, long astatId, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var cmd = db.CreateCommand("INSERT INTO astatradon.chat_user_blocks(blocker,blocked) SELECT $1,a.id FROM astatradon.accounts a WHERE a.public_id=$2 AND a.confirmed AND a.deleted_at IS NULL AND a.id<>$1 ON CONFLICT(blocker,blocked) DO NOTHING RETURNING blocked");
            cmd.Parameters.AddWithValue(actor.Value.Id); cmd.Parameters.AddWithValue(astatId);
            var result = await cmd.ExecuteScalarAsync(ct);
            if (result is null)
            {
                await using var target = db.CreateCommand("SELECT id FROM astatradon.accounts WHERE public_id=$1 AND confirmed AND deleted_at IS NULL"); target.Parameters.AddWithValue(astatId);
                var targetId = await target.ExecuteScalarAsync(ct);
                if (targetId is null) return Results.NotFound();
                if ((Guid)targetId == actor.Value.Id) return Results.BadRequest(new { message="Нельзя заблокировать собственный аккаунт." });
            }
            return Results.NoContent();
        });
        app.MapDelete("/community/blocks/{astatId:long}", async (HttpContext ctx, long astatId, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var cmd = db.CreateCommand("DELETE FROM astatradon.chat_user_blocks b USING astatradon.accounts a WHERE b.blocker=$1 AND b.blocked=a.id AND a.public_id=$2 RETURNING b.blocked");
            cmd.Parameters.AddWithValue(actor.Value.Id); cmd.Parameters.AddWithValue(astatId);
            return await cmd.ExecuteScalarAsync(ct) is null ? Results.NotFound() : Results.NoContent();
        });
        app.MapGet("/community/dialogs", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            await using var cmd = db.CreateCommand("""
                SELECT d.id,peer.name,peer.public_id,peer.role,m.id,m.body,m.created_at
                FROM astatradon.community_dialogs d
                JOIN astatradon.accounts peer ON peer.id=CASE WHEN d.participant_low=$1 THEN d.participant_high ELSE d.participant_low END
                LEFT JOIN LATERAL (SELECT id,body,created_at FROM astatradon.community_direct_messages WHERE dialog=d.id ORDER BY id DESC LIMIT 1) m ON true
                WHERE (d.participant_low=$1 OR d.participant_high=$1) AND peer.confirmed AND peer.deleted_at IS NULL
                  AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE (b.blocker=$1 AND b.blocked=peer.id) OR (b.blocker=peer.id AND b.blocked=$1))
                ORDER BY COALESCE(m.created_at,d.created_at) DESC,d.id DESC LIMIT 100
                """);
            cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct);
            var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new
            {
                id = rd.GetInt64(0), username = rd.GetString(1), astatId = rd.GetInt64(2), role = rd.GetString(3),
                lastMessageId = rd.IsDBNull(4) ? (long?)null : rd.GetInt64(4),
                lastMessage = rd.IsDBNull(5) ? null : rd.GetString(5),
                lastMessageAt = rd.IsDBNull(6) ? (DateTime?)null : rd.GetDateTime(6)
            });
            return Results.Ok(rows);
        });
        app.MapPost("/community/dialogs", async (HttpContext ctx, DirectDialogRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            if (request.RecipientAstatId <= 0 || request.RecipientAstatId > 9_999_999_999_999_999) return Results.BadRequest();
            await using var target = db.CreateCommand("SELECT id FROM astatradon.accounts WHERE public_id=$1 AND confirmed AND deleted_at IS NULL");
            target.Parameters.AddWithValue(request.RecipientAstatId);
            var recipient = await target.ExecuteScalarAsync(ct);
            if (recipient is not Guid recipientId) return Results.NotFound();
            if (recipientId == actor.Value.Id) return Results.BadRequest(new { message = "Нельзя открыть диалог с собственным аккаунтом." });
            await using var blocked = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks WHERE (blocker=$1 AND blocked=$2) OR (blocker=$2 AND blocked=$1))");
            blocked.Parameters.AddWithValue(actor.Value.Id); blocked.Parameters.AddWithValue(recipientId);
            if ((bool)(await blocked.ExecuteScalarAsync(ct) ?? false)) return Results.NotFound();
            await using var create = db.CreateCommand("""
                INSERT INTO astatradon.community_dialogs(participant_low,participant_high)
                VALUES(LEAST($1::uuid,$2::uuid),GREATEST($1::uuid,$2::uuid))
                ON CONFLICT(participant_low,participant_high) DO UPDATE SET participant_low=EXCLUDED.participant_low
                RETURNING id
                """);
            create.Parameters.AddWithValue(actor.Value.Id); create.Parameters.AddWithValue(recipientId);
            var dialogId = (long)(await create.ExecuteScalarAsync(ct))!;
            return Results.Ok(new { id = dialogId });
        });
        app.MapGet("/community/dialogs/{id:long}/messages", async (HttpContext ctx, long id, long? before, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            if (id <= 0 || before is <= 0) return Results.BadRequest();
            await using (var access = db.CreateCommand("""
                SELECT EXISTS(SELECT 1 FROM astatradon.community_dialogs d
                    WHERE d.id=$1 AND (d.participant_low=$2 OR d.participant_high=$2)
                      AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE
                        (b.blocker=$2 AND b.blocked=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END) OR
                        (b.blocked=$2 AND b.blocker=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END)))
                """))
            {
                access.Parameters.AddWithValue(id); access.Parameters.AddWithValue(actor.Value.Id);
                if ((bool)(await access.ExecuteScalarAsync(ct) ?? false) is false) return Results.NotFound();
            }
            await using var cmd = db.CreateCommand("""
                SELECT m.id,m.body,m.created_at,m.author=$2,a.name,a.public_id,a.role
                FROM astatradon.community_direct_messages m
                JOIN astatradon.community_dialogs d ON d.id=m.dialog
                JOIN astatradon.accounts a ON a.id=m.author
                WHERE d.id=$1 AND (d.participant_low=$2 OR d.participant_high=$2)
                  AND ($3::bigint IS NULL OR m.id<$3)
                  AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE
                    (b.blocker=$2 AND b.blocked=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END) OR
                    (b.blocked=$2 AND b.blocker=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END))
                ORDER BY m.id DESC LIMIT 100
                """);
            cmd.Parameters.AddWithValue(id); cmd.Parameters.AddWithValue(actor.Value.Id); cmd.Parameters.AddWithValue((object?)before ?? DBNull.Value);
            await using var rd = await cmd.ExecuteReaderAsync(ct);
            var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { id = rd.GetInt64(0), body = rd.GetString(1), createdAt = rd.GetDateTime(2), own = rd.GetBoolean(3), author = rd.GetString(4), astatId = rd.GetInt64(5), role = rd.GetString(6) });
            return Results.Ok(rows);
        });
        app.MapPost("/community/dialogs/{id:long}/messages", async (HttpContext ctx, long id, DirectMessageRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            if (id <= 0 || request.Body is null || request.Body.Trim().Length is < 1 or > 4000 || request.Body.Any(c => char.IsControl(c) && c is not '\n' and not '\r' and not '\t')) return Results.BadRequest();
            await using (var mute = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.moderation_state WHERE account=$1 AND muted_until>now())"))
            { mute.Parameters.AddWithValue(actor.Value.Id); if ((bool)(await mute.ExecuteScalarAsync(ct) ?? false)) return Results.StatusCode(423); }
            await using var insert = db.CreateCommand("""
                INSERT INTO astatradon.community_direct_messages(dialog,author,body)
                SELECT d.id,$2,$3 FROM astatradon.community_dialogs d
                WHERE d.id=$1 AND (d.participant_low=$2 OR d.participant_high=$2)
                  AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE
                    (b.blocker=$2 AND b.blocked=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END) OR
                    (b.blocked=$2 AND b.blocker=CASE WHEN d.participant_low=$2 THEN d.participant_high ELSE d.participant_low END))
                RETURNING id,created_at
                """);
            insert.Parameters.AddWithValue(id); insert.Parameters.AddWithValue(actor.Value.Id); insert.Parameters.AddWithValue(request.Body.Trim());
            await using var rd = await insert.ExecuteReaderAsync(ct);
            if (!await rd.ReadAsync(ct)) return Results.NotFound();
            var messageId = rd.GetInt64(0); var createdAt = rd.GetDateTime(1);
            return Results.Created($"/community/dialogs/{id}/messages/{messageId}", new { id = messageId, createdAt });
        });
        app.MapGet("/community/channels/{channel}/messages", async (HttpContext ctx, string channel, long? before, string? roleFilter, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            if (!await CanRead(db, channel, actor.Value.Id, actorRole, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd = db.CreateCommand("""
                SELECT m.id,m.reply_to,m.body,m.created_at,m.edited_at,m.pinned,a.name,a.public_id,a.role,
                       (m.author=$3) AS own,CASE WHEN p.visibility->>'avatar'='true' THEN p.avatar_data ELSE NULL END,a.professional_status,
                       COALESCE((SELECT json_agg(json_build_object('emoji',r.emoji,'count',r.reaction_count,'reacted',r.reacted))::text
                                 FROM (SELECT emoji,count(*) AS reaction_count,bool_or(account=$3) AS reacted
                                       FROM astatradon.chat_message_reactions WHERE message=m.id GROUP BY emoji) r),'[]')
                FROM astatradon.chat_messages m JOIN astatradon.accounts a ON a.id=m.author
                LEFT JOIN astatradon.profiles p ON p.account=a.id
                WHERE m.channel=$1 AND m.deleted_at IS NULL AND ($2::bigint IS NULL OR m.id<$2)
                  AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE (b.blocker=$3 AND b.blocked=m.author) OR (b.blocker=m.author AND b.blocked=$3))
                  AND (cardinality($4::text[])=0 AND cardinality($5::text[])=0 OR a.role=ANY($4::text[]) OR a.professional_status=ANY($5::text[]))
                ORDER BY m.created_at DESC,m.id DESC LIMIT 100
                """);
            var resolvedRoleFilter = await ResolveCommunityRoleFilterAsync(db, roleFilter, ct);
            if (resolvedRoleFilter is null) return Results.BadRequest();
            cmd.Parameters.AddWithValue(channel); cmd.Parameters.AddWithValue((object?)before ?? DBNull.Value); cmd.Parameters.AddWithValue(actor.Value.Id);
            cmd.Parameters.AddWithValue(resolvedRoleFilter.Roles); cmd.Parameters.AddWithValue(resolvedRoleFilter.ProfessionalStatuses);
            await using var rd=await cmd.ExecuteReaderAsync(ct); var rows=new List<object>();
            while(await rd.ReadAsync(ct)) rows.Add(new { id=rd.GetInt64(0), replyTo=rd.IsDBNull(1)?(long?)null:rd.GetInt64(1), body=rd.GetString(2),
                createdAt=rd.GetDateTime(3), editedAt=rd.IsDBNull(4)?(DateTime?)null:rd.GetDateTime(4), pinned=rd.GetBoolean(5), author=rd.GetString(6),
                astatId=rd.GetInt64(7), role=rd.GetString(8), own=rd.GetBoolean(9),avatar=rd.IsDBNull(10)?null:rd.GetString(10),professionalStatus=rd.GetString(11),reactions=JsonSerializer.Deserialize<JsonElement>(rd.GetString(12)) });
            return Results.Ok(rows);
        });
        app.MapGet("/community/channels/{channel}/events", async (HttpContext ctx, string channel, CommunityEventBroker events, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            if (!await CanRead(db, channel, actor.Value.Id, actorRole, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);

            ctx.Response.StatusCode = StatusCodes.Status200OK;
            ctx.Response.ContentType = "text/event-stream; charset=utf-8";
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            ctx.Response.Headers["X-Accel-Buffering"] = "no";
            using var subscription = events.Subscribe(channel);
            async Task<(Guid Id, bool CanRead)?> CurrentReaderAsync()
            {
                var currentActor = await Actor(db, ctx, ct);
                if (currentActor is null) return null;
                var canRead = await CanRead(db, channel, currentActor.Value.Id,
                    EffectiveRole(currentActor.Value.Id, currentActor.Value.Role, ownerAccountId), ct);
                return (currentActor.Value.Id, canRead);
            }
            await ctx.Response.WriteAsync("retry: 5000\n\n", ct);
            await ctx.Response.Body.FlushAsync(ct);
            while (!ct.IsCancellationRequested)
            {
                using var wait = CancellationTokenSource.CreateLinkedTokenSource(ct);
                wait.CancelAfter(TimeSpan.FromSeconds(15));
                try
                {
                    var messageId = await subscription.Reader.ReadAsync(wait.Token);
                    var reader = await CurrentReaderAsync();
                    if (reader is null || !reader.Value.CanRead) break;
                    await using var visible = db.CreateCommand("""
                        SELECT NOT EXISTS(
                            SELECT 1 FROM astatradon.chat_messages m
                            WHERE m.id=$1 AND m.channel=$2 AND (
                                EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE b.blocker=$3 AND b.blocked=m.author)
                                OR EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE b.blocker=m.author AND b.blocked=$3)
                            )
                        )
                        """);
                    visible.Parameters.AddWithValue(messageId);
                    visible.Parameters.AddWithValue(channel);
                    visible.Parameters.AddWithValue(reader.Value.Id);
                    if ((bool)(await visible.ExecuteScalarAsync(ct) ?? false))
                        await ctx.Response.WriteAsync($"event: message\ndata: {messageId}\n\n", ct);
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                {
                    var reader = await CurrentReaderAsync();
                    if (reader is null || !reader.Value.CanRead) break;
                    await ctx.Response.WriteAsync(": keepalive\n\n", ct);
                }
                await ctx.Response.Body.FlushAsync(ct);
            }
            return Results.Empty;
        });
        app.MapPost("/community/channels/{channel}/messages", async (HttpContext ctx, string channel, MessageRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor=await Actor(db,ctx,ct); if(actor is null)return Results.Unauthorized();
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);
            if(!await CanRead(db,channel,actor.Value.Id,actorRole,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.Body is null || request.Body.Trim().Length is <1 or >4000 || request.Body.Any(c=>char.IsControl(c)&&c is not '\n' and not '\r' and not '\t')) return Results.BadRequest();
            var actorRank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            var readableChannelRoles=await ChannelAccessRolesAsync(db,actorRank,ct);
            await using (var mute=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.moderation_state WHERE account=$1 AND muted_until>now())"))
            { mute.Parameters.AddWithValue(actor.Value.Id); if((bool)(await mute.ExecuteScalarAsync(ct)??false))return Results.StatusCode(423); }
            await using var connection=await db.OpenConnectionAsync(ct);
            await using var transaction=await connection.BeginTransactionAsync(ct);
            string mode; string[] allowed;
            await using(var access=new NpgsqlCommand("SELECT post_mode,allowed_roles FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,transaction))
            { access.Parameters.AddWithValue(channel); await using var rd=await access.ExecuteReaderAsync(ct); if(!await rd.ReadAsync(ct))return Results.NotFound(); mode=rd.GetString(0);allowed=rd.GetFieldValue<string[]>(1); }
            // Serialize message creation with channel closure and membership revocation. The
            // first authorization check above is only a fast rejection; this check uses the
            // same transaction after locking the channel row, so it sees committed changes.
            if(!await CanRead(connection,transaction,channel,actor.Value.Id,readableChannelRoles,ct))
            { await transaction.RollbackAsync(ct); return Results.StatusCode(StatusCodes.Status403Forbidden); }
            var memberRoleRank=await ChannelRolePriorityAsync(db,"Member",ct);
            var professionalStatus=await ReadProfessionalStatusAsync(connection,transaction,actor.Value.Id,ct);
            var canPost=actorRole=="Owner" || mode switch { "Everyone"=>memberRoleRank>0&&actorRank>=memberRoleRank,
                "Admin"=>await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageCommunitySettings,ct),
                "Moderator"=>await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ModerateCommunity,ct),
                "Selected"=>allowed.Contains(actorRole,StringComparer.Ordinal) || allowed.Contains(professionalStatus,StringComparer.Ordinal), _=>false };
            if(!canPost)return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.ReplyTo is long reply)
            { await using var check=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_messages WHERE id=$1 AND channel=$2 AND deleted_at IS NULL)",connection,transaction);check.Parameters.AddWithValue(reply);check.Parameters.AddWithValue(channel);if(!(bool)(await check.ExecuteScalarAsync(ct)??false))return Results.BadRequest(); }
            await using var insert=new NpgsqlCommand("INSERT INTO astatradon.chat_messages(channel,author,reply_to,body) VALUES($1,$2,$3,$4) RETURNING id,created_at",connection,transaction);
            insert.Parameters.AddWithValue(channel);insert.Parameters.AddWithValue(actor.Value.Id);insert.Parameters.AddWithValue((object?)request.ReplyTo??DBNull.Value);insert.Parameters.AddWithValue(request.Body.Trim());
            await using var reader=await insert.ExecuteReaderAsync(ct);await reader.ReadAsync(ct);var id=reader.GetInt64(0);var created=reader.GetDateTime(1);await reader.CloseAsync();
            await transaction.CommitAsync(ct); app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id); return Results.Created($"/community/messages/{id}",new {id,createdAt=created});
        });
        app.MapPut("/community/messages/{id:long}", async (HttpContext ctx,long id,MessageRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Body is null||request.Body.Trim().Length is <1 or >4000)return Results.BadRequest();
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var rank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            var readableRoles=await ChannelAccessRolesAsync(db,rank,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            string? channel;
            await using(var lookup=new NpgsqlCommand("SELECT channel FROM astatradon.chat_messages WHERE id=$1 AND author=$2 AND deleted_at IS NULL",connection,tx))
            {lookup.Parameters.AddWithValue(id);lookup.Parameters.AddWithValue(actor.Value.Id);channel=(string?)await lookup.ExecuteScalarAsync(ct);}
            if(channel is null){await tx.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status403Forbidden);}
            await using(var channelLock=new NpgsqlCommand("SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,tx))
            {channelLock.Parameters.AddWithValue(channel);if(await channelLock.ExecuteScalarAsync(ct) is null){await tx.RollbackAsync(ct);return Results.NotFound();}}
            if(!await CanRead(connection,tx,channel,actor.Value.Id,readableRoles,ct)){await tx.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status403Forbidden);}
            await using(var update=new NpgsqlCommand("UPDATE astatradon.chat_messages SET body=$1,edited_at=now() WHERE id=$2 AND author=$3 AND channel=$4 AND deleted_at IS NULL",connection,tx))
            {update.Parameters.AddWithValue(request.Body.Trim());update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(actor.Value.Id);update.Parameters.AddWithValue(channel);if(await update.ExecuteNonQueryAsync(ct)!=1){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await tx.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapDelete("/community/messages/{id:long}", async (HttpContext ctx,long id,string? reason,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var rank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            var readableRoles=await ChannelAccessRolesAsync(db,rank,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            Guid author;string channel;
            await using(var lookup=new NpgsqlCommand("SELECT author,channel FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL",connection,tx))
            {lookup.Parameters.AddWithValue(id);await using var rd=await lookup.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();author=rd.GetGuid(0);channel=rd.GetString(1);}
            await using(var channelLock=new NpgsqlCommand("SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,tx))
            {channelLock.Parameters.AddWithValue(channel);if(await channelLock.ExecuteScalarAsync(ct) is null){await tx.RollbackAsync(ct);return Results.NotFound();}}
            if(!await CanRead(connection,tx,channel,actor.Value.Id,readableRoles,ct)){await tx.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status403Forbidden);}
            await using(var lockMessage=new NpgsqlCommand("SELECT author FROM astatradon.chat_messages WHERE id=$1 AND channel=$2 AND deleted_at IS NULL FOR UPDATE",connection,tx))
            {lockMessage.Parameters.AddWithValue(id);lockMessage.Parameters.AddWithValue(channel);if(await lockMessage.ExecuteScalarAsync(ct) is not Guid lockedAuthor){await tx.RollbackAsync(ct);return Results.NotFound();}author=lockedAuthor;}
            if(author!=actor.Value.Id&&!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ModerateCommunity,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var del=new NpgsqlCommand("UPDATE astatradon.chat_messages SET deleted_at=now(),body='[удалено]' WHERE id=$1",connection,tx)){del.Parameters.AddWithValue(id);await del.ExecuteNonQueryAsync(ct);}
            if(author!=actor.Value.Id){await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'chat_message_deleted',$3)",connection,tx);audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(author);audit.Parameters.AddWithValue(Reason(reason));await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapPost("/community/messages/{id:long}/pin", async(HttpContext ctx,long id,PinRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ModerateCommunity,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var rank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);var readableRoles=await ChannelAccessRolesAsync(db,rank,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);string? channel;
            await using(var lookup=new NpgsqlCommand("SELECT channel FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL",connection,tx)){lookup.Parameters.AddWithValue(id);channel=(string?)await lookup.ExecuteScalarAsync(ct);}
            if(channel is null){await tx.RollbackAsync(ct);return Results.NotFound();}
            await using(var channelLock=new NpgsqlCommand("SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,tx)){channelLock.Parameters.AddWithValue(channel);if(await channelLock.ExecuteScalarAsync(ct) is null){await tx.RollbackAsync(ct);return Results.NotFound();}}
            if(!await CanRead(connection,tx,channel,actor.Value.Id,readableRoles,ct)){await tx.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status403Forbidden);}
            await using(var update=new NpgsqlCommand("UPDATE astatradon.chat_messages SET pinned=$1 WHERE id=$2 AND channel=$3 AND deleted_at IS NULL",connection,tx)){update.Parameters.AddWithValue(request.Pinned);update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(channel);if(await update.ExecuteNonQueryAsync(ct)!=1){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await tx.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapPost("/community/messages/{id:long}/reactions", async(HttpContext ctx,long id,MessageReactionRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);
            var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(!AllowedMessageReactions.Contains(request.Emoji,StringComparer.Ordinal))return Results.BadRequest();
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var rank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            var readableRoles=await ChannelAccessRolesAsync(db,rank,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var transaction=await connection.BeginTransactionAsync(ct);
            string? channel;
            await using(var read=new NpgsqlCommand("SELECT channel FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL",connection,transaction))
            {read.Parameters.AddWithValue(id);channel=(string?)await read.ExecuteScalarAsync(ct);}
            if(channel is null){await transaction.RollbackAsync(ct);return Results.NotFound();}
            await using(var channelLock=new NpgsqlCommand("SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,transaction))
            {channelLock.Parameters.AddWithValue(channel);if(await channelLock.ExecuteScalarAsync(ct) is null){await transaction.RollbackAsync(ct);return Results.NotFound();}}
            if(!await CanRead(connection,transaction,channel,actor.Value.Id,readableRoles,ct)){await transaction.RollbackAsync(ct);return Results.StatusCode(StatusCodes.Status403Forbidden);}
            await using(var lockMessage=new NpgsqlCommand("SELECT id FROM astatradon.chat_messages WHERE id=$1 AND channel=$2 AND deleted_at IS NULL FOR UPDATE",connection,transaction))
            {lockMessage.Parameters.AddWithValue(id);lockMessage.Parameters.AddWithValue(channel);if(await lockMessage.ExecuteScalarAsync(ct) is null){await transaction.RollbackAsync(ct);return Results.NotFound();}}
            int removed;
            await using(var delete=new NpgsqlCommand("DELETE FROM astatradon.chat_message_reactions WHERE message=$1 AND account=$2 AND emoji=$3",connection,transaction))
            {delete.Parameters.AddWithValue(id);delete.Parameters.AddWithValue(actor.Value.Id);delete.Parameters.AddWithValue(request.Emoji);removed=await delete.ExecuteNonQueryAsync(ct);}
            if(removed==0)
            {
                await using var insert=new NpgsqlCommand("INSERT INTO astatradon.chat_message_reactions(message,account,emoji) VALUES($1,$2,$3) ON CONFLICT DO NOTHING",connection,transaction);
                insert.Parameters.AddWithValue(id);insert.Parameters.AddWithValue(actor.Value.Id);insert.Parameters.AddWithValue(request.Emoji);await insert.ExecuteNonQueryAsync(ct);
            }
            await transaction.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);
            await using var summary=db.CreateCommand("SELECT emoji,count(*),bool_or(account=$2) FROM astatradon.chat_message_reactions WHERE message=$1 GROUP BY emoji ORDER BY emoji");
            summary.Parameters.AddWithValue(id);summary.Parameters.AddWithValue(actor.Value.Id);await using var rows=await summary.ExecuteReaderAsync(ct);var result=new List<object>();
            while(await rows.ReadAsync(ct))result.Add(new{emoji=rows.GetString(0),count=rows.GetInt64(1),reacted=rows.GetBoolean(2)});
            return Results.Ok(result);
        });
        app.MapPost("/community/messages/{id:long}/reports", async(HttpContext ctx,long id,ReportRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Reason is null||request.Reason.Trim().Length is <3 or >500)return Results.BadRequest();
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var rank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);var readableRoles=await ChannelAccessRolesAsync(db,rank,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);string? channel;
            await using(var lookup=new NpgsqlCommand("SELECT channel FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL",connection,tx)){lookup.Parameters.AddWithValue(id);channel=(string?)await lookup.ExecuteScalarAsync(ct);}
            if(channel is null){await tx.RollbackAsync(ct);return Results.NotFound();}
            await using(var channelLock=new NpgsqlCommand("SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,tx)){channelLock.Parameters.AddWithValue(channel);if(await channelLock.ExecuteScalarAsync(ct) is null){await tx.RollbackAsync(ct);return Results.NotFound();}}
            if(!await CanRead(connection,tx,channel,actor.Value.Id,readableRoles,ct)){await tx.RollbackAsync(ct);return Results.NotFound();}
            await using(var report=new NpgsqlCommand("INSERT INTO astatradon.chat_reports(message,reporter,reason) SELECT id,$2,$3 FROM astatradon.chat_messages WHERE id=$1 AND channel=$4 AND deleted_at IS NULL ON CONFLICT(message,reporter) DO NOTHING",connection,tx))
            {report.Parameters.AddWithValue(id);report.Parameters.AddWithValue(actor.Value.Id);report.Parameters.AddWithValue(request.Reason.Trim());report.Parameters.AddWithValue(channel);if(await report.ExecuteNonQueryAsync(ct)!=1){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await tx.CommitAsync(ct);return Results.Accepted();
        });
        app.MapGet("/community/search",async(HttpContext ctx,string q,string? channel,string? roleFilter,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(q.Trim().Length is <2 or >100)return Results.BadRequest();
            var resolvedRoleFilter=await ResolveCommunityRoleFilterAsync(db,roleFilter,ct);
            if(resolvedRoleFilter is null)return Results.BadRequest();
            await using var cmd=db.CreateCommand("SELECT m.id,m.reply_to,m.body,m.created_at,m.edited_at,m.pinned,a.name,a.public_id,a.role,(m.author=$5) AS own,CASE WHEN p.visibility->>'avatar'='true' THEN p.avatar_data ELSE NULL END,m.channel,a.professional_status,COALESCE((SELECT json_agg(json_build_object('emoji',r.emoji,'count',r.reaction_count,'reacted',r.reacted))::text FROM (SELECT emoji,count(*) AS reaction_count,bool_or(account=$5) AS reacted FROM astatradon.chat_message_reactions WHERE message=m.id GROUP BY emoji) r),'[]') FROM astatradon.chat_messages m JOIN astatradon.accounts a ON a.id=m.author JOIN astatradon.chat_channels c ON c.slug=m.channel LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE m.deleted_at IS NULL AND m.body ILIKE '%'||$1||'%' AND ($2::text IS NULL OR m.channel=$2) AND array_position($3::text[],c.access_role) IS NOT NULL AND (NOT c.is_closed OR EXISTS(SELECT 1 FROM astatradon.chat_channel_members cm WHERE cm.channel=c.slug AND cm.account=$5)) AND (cardinality($4::text[])=0 AND cardinality($6::text[])=0 OR a.role=ANY($4::text[]) OR a.professional_status=ANY($6::text[])) AND NOT EXISTS(SELECT 1 FROM astatradon.chat_user_blocks b WHERE (b.blocker=$5 AND b.blocked=m.author) OR (b.blocker=m.author AND b.blocked=$5)) ORDER BY m.pinned DESC,m.created_at DESC LIMIT 50");
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);
            var actorRank=await ChannelRankAsync(db,actor.Value.Id,actorRole,ct);
            cmd.Parameters.AddWithValue(q.Trim());cmd.Parameters.AddWithValue((object?)channel??DBNull.Value);cmd.Parameters.AddWithValue(await ChannelAccessRolesAsync(db,actorRank,ct));cmd.Parameters.AddWithValue(resolvedRoleFilter.Roles);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(resolvedRoleFilter.ProfessionalStatuses);
            await using var rd=await cmd.ExecuteReaderAsync(ct);var list=new List<object>();while(await rd.ReadAsync(ct))list.Add(new{id=rd.GetInt64(0),replyTo=rd.IsDBNull(1)?(long?)null:rd.GetInt64(1),body=rd.GetString(2),createdAt=rd.GetDateTime(3),editedAt=rd.IsDBNull(4)?(DateTime?)null:rd.GetDateTime(4),pinned=rd.GetBoolean(5),author=rd.GetString(6),astatId=rd.GetInt64(7),role=rd.GetString(8),own=rd.GetBoolean(9),avatar=rd.IsDBNull(10)?null:rd.GetString(10),channel=rd.GetString(11),professionalStatus=rd.GetString(12),reactions=JsonSerializer.Deserialize<JsonElement>(rd.GetString(13))});return Results.Ok(list);
        });
        app.MapPut("/account/profile",async(HttpContext ctx,ProfileUpdateRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var containsImages=request.AvatarData is not null||request.BannerData is not null;
            if(containsImages&&!ProfileImageValidationGate.Wait(0))
            {
                ctx.Response.Headers.RetryAfter="1";
                return Results.StatusCode(429);
            }
            bool validProfile;
            try { validProfile=ValidProfile(request); }
            finally { if(containsImages)ProfileImageValidationGate.Release(); }
            if(!validProfile)return Results.BadRequest(new{message="Некорректные поля профиля."});
            var visibility=request.Visibility is null?new Dictionary<string,bool>(StringComparer.Ordinal):new Dictionary<string,bool>(request.Visibility,StringComparer.Ordinal);
            visibility.TryAdd("displayName",true);
            if(request.FeaturedAchievements is { Length: > 0 } featuredAchievements)
            {
                await using var earned=db.CreateCommand("SELECT count(DISTINCT code)::int FROM astatradon.achievements WHERE account=$1 AND code=ANY($2)");
                earned.Parameters.AddWithValue(actor.Value.Id);earned.Parameters.AddWithValue(featuredAchievements);
                if((int)(await earned.ExecuteScalarAsync(ct)??0)!=featuredAchievements.Length)
                    return Results.BadRequest(new{message="Можно показывать только полученные достижения."});
            }
            await using var cmd=db.CreateCommand("""
                INSERT INTO astatradon.profiles AS current_profile(account,display_name,about,specialization,skills,languages,operating_systems,interests,github_url,experience,avatar_data,banner_data,visibility,featured_achievements,custom_links,updated_at)
                VALUES($1,$2,$3,$4,$5::jsonb,$6::jsonb,$7::jsonb,$8::jsonb,$9,$10,$11,$12,$13::jsonb,COALESCE($14::jsonb,'[]'::jsonb),COALESCE($15::jsonb,'[]'::jsonb),now())
                ON CONFLICT(account) DO UPDATE SET display_name=excluded.display_name,about=excluded.about,specialization=excluded.specialization,
                skills=excluded.skills,languages=excluded.languages,operating_systems=excluded.operating_systems,interests=excluded.interests,
                github_url=excluded.github_url,experience=excluded.experience,avatar_data=excluded.avatar_data,banner_data=excluded.banner_data,visibility=excluded.visibility,
                featured_achievements=COALESCE($14::jsonb,current_profile.featured_achievements),custom_links=COALESCE($15::jsonb,current_profile.custom_links),updated_at=now()
                """);
            cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue((object?)Clean(request.DisplayName)??DBNull.Value);cmd.Parameters.AddWithValue((object?)Clean(request.About)??DBNull.Value);
            cmd.Parameters.AddWithValue((object?)Clean(request.Specialization)??DBNull.Value);cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Skills??[]));cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Languages??[]));
            cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.OperatingSystems??[]));cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Interests??[]));cmd.Parameters.AddWithValue((object?)request.GitHubUrl??DBNull.Value);
            cmd.Parameters.AddWithValue((object?)Clean(request.Experience)??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.AvatarData??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.BannerData??DBNull.Value);cmd.Parameters.AddWithValue(JsonSerializer.Serialize(visibility));
            cmd.Parameters.AddWithValue((object?)(request.FeaturedAchievements is null ? null : JsonSerializer.Serialize(request.FeaturedAchievements))??DBNull.Value);
            cmd.Parameters.AddWithValue((object?)(request.CustomLinks is null ? null : JsonSerializer.Serialize(request.CustomLinks.Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).ToArray()))??DBNull.Value);
            await cmd.ExecuteNonQueryAsync(ct);return Results.NoContent();
        });
        app.MapGet("/profiles/{username}",async(string username,HttpContext ctx,CancellationToken ct)=>
        {
            ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers.XContentTypeOptions="nosniff";
            if(db is null)return Results.StatusCode(503);
            var requester=await Actor(db,ctx,ct);
            await using var cmd=db.CreateCommand("""
                SELECT a.name,a.public_id,a.role,a.created_at,p.display_name,p.about,p.specialization,p.skills,p.languages,p.operating_systems,p.interests,p.github_url,p.experience,p.avatar_data,p.visibility,p.banner_data,a.xp,
                       COALESCE((SELECT jsonb_agg(jsonb_build_object('code',b.code,'earnedAt',b.earned_at) ORDER BY b.earned_at) FROM astatradon.achievements b WHERE b.account=a.id),'[]'::jsonb),a.id,p.custom_links
                FROM astatradon.accounts a LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE lower(a.name)=lower($1) AND a.confirmed AND a.deleted_at IS NULL
                """);cmd.Parameters.AddWithValue(username);await using var rd=await cmd.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();
            var profileId=rd.GetGuid(18);var isSelf=requester?.Id==profileId;
            using var visibility=JsonDocument.Parse(rd.IsDBNull(14)?"{}":rd.GetString(14));bool show(string key)=>isSelf||(visibility.RootElement.TryGetProperty(key,out var v)&&v.ValueKind==JsonValueKind.True);
            string? optional(int index,string key)=>show(key)&&!rd.IsDBNull(index)?rd.GetString(index):null;
            JsonElement? json(int index,string key)=>show(key)&&!rd.IsDBNull(index)?JsonDocument.Parse(rd.GetString(index)).RootElement.Clone():null;
            var createdAt=rd.GetDateTime(3);var canViewAchievements=show("achievements");var achievements=new List<(string Code,DateTimeOffset EarnedAt)>();
            if(canViewAchievements&&!rd.IsDBNull(17))
            {
                using var badges=JsonDocument.Parse(rd.GetString(17));
                foreach(var badge in badges.RootElement.EnumerateArray())if(badge.TryGetProperty("code",out var code)&&code.GetString() is string key&&badge.TryGetProperty("earnedAt",out var earned))achievements.Add((key,earned.GetDateTimeOffset()));
                if(ownerAccountId==profileId&&rd.GetString(2)=="Owner")achievements.Add(("founder",new DateTimeOffset(createdAt.ToUniversalTime())));
                if(createdAt<=DateTime.UtcNow.AddDays(-365))achievements.Add(("astat_veteran",new DateTimeOffset(createdAt.ToUniversalTime()).AddDays(365)));
            }
            var publicAchievements=achievements.Where(b=>AchievementProgression.Catalog.ContainsKey(b.Code)).GroupBy(b=>b.Code,StringComparer.Ordinal).Select(g=>g.First()).OrderBy(b=>b.EarnedAt).Select(b=>new{code=b.Code,title=AchievementProgression.Catalog[b.Code].Title,description=AchievementProgression.Catalog[b.Code].Description,category=AchievementProgression.Catalog[b.Code].Category,rarity=AchievementProgression.Catalog[b.Code].Rarity,icon=AchievementProgression.Catalog[b.Code].Icon,earnedAt=b.EarnedAt}).ToArray();
            var publicXp=canViewAchievements?rd.GetInt64(16):(long?)null;var publicLevel=publicXp is long value?AstatRankProgression.LevelForXp(value):(int?)null;
            var publicName=rd.GetString(0);var astatId=rd.GetInt64(1);var role=rd.GetString(2);var displayName=optional(4,"displayName");var linksJson=rd.IsDBNull(19)?"[]":rd.GetString(19);
            var about=optional(5,"about");var specialization=optional(6,"specialization");var skills=json(7,"skills");var languages=json(8,"languages");var systems=json(9,"operatingSystems");var interests=json(10,"interests");var github=optional(11,"github");var experience=optional(12,"experience");var avatar=show("avatar")&&!rd.IsDBNull(13)?rd.GetString(13):null;var banner=show("banner")&&!rd.IsDBNull(15)?rd.GetString(15):null;
            var publicVisibility=visibility.RootElement.Clone();await rd.DisposeAsync();
            string[]? customLinks=null;
            if(show("customLinks"))
            {
                using var links=JsonDocument.Parse(linksJson);
                customLinks=links.RootElement.ValueKind==JsonValueKind.Array?links.RootElement.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String&&Uri.TryCreate(x.GetString(),UriKind.Absolute,out var linkUri)&&linkUri.Scheme==Uri.UriSchemeHttps&&string.IsNullOrEmpty(linkUri.UserInfo)).Select(x=>x.GetString()!).Take(5).ToArray():[];
            }
            object? activity=null;int? courseCount=null,ctfCount=null;string[]? completedCourses=null,ctfCompletions=null;
            if(show("activity"))
            {
                await using(var progressCmd=db.CreateCommand("""
                    SELECT (SELECT count(*)::int FROM astatradon.academy_completions WHERE account=$1),
                           (SELECT count(*)::int FROM astatradon.academy_ctf_completions WHERE account=$1),
                           COALESCE((SELECT jsonb_agg(course ORDER BY completed_at DESC) FROM (SELECT course,completed_at FROM astatradon.academy_completions WHERE account=$1 ORDER BY completed_at DESC LIMIT 10) recent_courses),'[]'::jsonb),
                           COALESCE((SELECT jsonb_agg(challenge ORDER BY completed_at DESC) FROM (SELECT challenge,completed_at FROM astatradon.academy_ctf_completions WHERE account=$1 ORDER BY completed_at DESC LIMIT 10) recent_ctf),'[]'::jsonb)
                    """))
                {
                    progressCmd.Parameters.AddWithValue(profileId);
                    await using var progressReader=await progressCmd.ExecuteReaderAsync(ct);
                    if(await progressReader.ReadAsync(ct))
                    {
                        courseCount=progressReader.GetInt32(0);ctfCount=progressReader.GetInt32(1);
                        using var coursesJson=JsonDocument.Parse(progressReader.GetString(2));using var ctfJson=JsonDocument.Parse(progressReader.GetString(3));
                        completedCourses=coursesJson.RootElement.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!).ToArray();
                        ctfCompletions=ctfJson.RootElement.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String).Select(x=>x.GetString()!).ToArray();
                    }
                }
                await using var activityCmd=db.CreateCommand("""
                    SELECT kind,title,category,created_at,topic_id FROM (
                        SELECT 'Тема'::text AS kind,t.title,t.category,t.created_at,t.id AS topic_id
                        FROM astatradon.forum_topics t WHERE t.author=$1 AND t.deleted_at IS NULL
                        UNION ALL
                        SELECT 'Ответ'::text,t.title,t.category,p.created_at,t.id
                        FROM astatradon.forum_posts p JOIN astatradon.forum_topics t ON t.id=p.topic
                        WHERE p.author=$1 AND p.deleted_at IS NULL AND t.deleted_at IS NULL
                    ) public_activity ORDER BY created_at DESC LIMIT 20
                    """);activityCmd.Parameters.AddWithValue(profileId);
                await using var activityReader=await activityCmd.ExecuteReaderAsync(ct);var entries=new List<object>();
                while(await activityReader.ReadAsync(ct))entries.Add(new{kind=activityReader.GetString(0),title=activityReader.GetString(1),category=activityReader.GetString(2),createdAt=activityReader.GetDateTime(3),topicId=activityReader.GetInt64(4)});
                activity=entries;
            }
            string[] featured=[];
            if(canViewAchievements)
            {
                await using var featuredCmd=db.CreateCommand("SELECT featured_achievements FROM astatradon.profiles WHERE account=$1");featuredCmd.Parameters.AddWithValue(profileId);
                var featuredJson=await featuredCmd.ExecuteScalarAsync(ct) as string;
                if(!string.IsNullOrWhiteSpace(featuredJson))
                {
                    using var selected=JsonDocument.Parse(featuredJson);
                    var earnedCodes=publicAchievements.Select(b=>(string)b.code).ToHashSet(StringComparer.Ordinal);
                    featured=selected.RootElement.ValueKind==JsonValueKind.Array?selected.RootElement.EnumerateArray().Where(x=>x.ValueKind==JsonValueKind.String&&earnedCodes.Contains(x.GetString()!)).Select(x=>x.GetString()!).Distinct(StringComparer.Ordinal).Take(3).ToArray():[];
                }
            }
            return Results.Ok(new {username=publicName,astatId,role,createdAt,displayName,about,specialization,skills,languages,operatingSystems=systems,interests,github,experience,customLinks,avatarData=avatar,visibility=publicVisibility,bannerData=banner,xp=publicXp,level=publicLevel,rank=publicLevel is int level?AstatRankProgression.RankForLevel(level):null,achievements=canViewAchievements?publicAchievements:null,featuredAchievements=featured,courseCount,ctfCount,completedCourses,ctfCompletions,activity});
        });
        app.MapGet("/dispatch/public",async(CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);
            await using var cmd=db.CreateCommand("SELECT n.id,n.title,n.summary,n.category,n.image_url,n.created_at,a.name,n.pinned FROM astatradon.news n JOIN astatradon.accounts a ON a.id=n.author WHERE n.deleted_at IS NULL ORDER BY n.pinned DESC,n.created_at DESC LIMIT 8");
            await using var rd=await cmd.ExecuteReaderAsync(ct);var items=new List<object>();
            while(await rd.ReadAsync(ct))items.Add(new{id=rd.GetInt64(0),title=rd.GetString(1),summary=rd.GetString(2),category=rd.GetString(3),imageUrl=rd.IsDBNull(4)?null:rd.GetString(4),createdAt=rd.GetDateTime(5),author=rd.GetString(6),pinned=rd.GetBoolean(7)});
            return Results.Ok(items);
        });
        app.MapGet("/dispatch",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var cmd=db.CreateCommand("SELECT n.id,n.title,n.summary,n.body,n.category,n.image_url,n.app_version,n.created_at,a.name,a.public_id,n.pinned,(r.account IS NOT NULL) FROM astatradon.news n JOIN astatradon.accounts a ON a.id=n.author LEFT JOIN astatradon.news_reads r ON r.news=n.id AND r.account=$1 WHERE n.deleted_at IS NULL ORDER BY n.pinned DESC,n.created_at DESC LIMIT 100");cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);var list=new List<object>();
            while(await rd.ReadAsync(ct))list.Add(new{id=rd.GetInt64(0),title=rd.GetString(1),summary=rd.GetString(2),body=rd.GetString(3),category=rd.GetString(4),imageUrl=rd.IsDBNull(5)?null:rd.GetString(5),appVersion=rd.IsDBNull(6)?null:rd.GetString(6),createdAt=rd.GetDateTime(7),author=rd.GetString(8),astatId=rd.GetInt64(9),pinned=rd.GetBoolean(10),read=rd.GetBoolean(11)});return Results.Ok(list);
        });
        app.MapPost("/dispatch/{id:long}/read",async(HttpContext ctx,long id,CancellationToken ct)=>
        { if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();await using var cmd=db.CreateCommand("INSERT INTO astatradon.news_reads(news,account) SELECT id,$2 FROM astatradon.news WHERE id=$1 AND deleted_at IS NULL ON CONFLICT DO NOTHING");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);return await cmd.ExecuteNonQueryAsync(ct)==1?Results.NoContent():Results.NotFound();});
        app.MapPost("/account/admin/news",async(HttpContext ctx,NewsRequest request,CancellationToken ct)=>await SaveNews(db,ownerAccountId,ctx,request,null,passwordHasher,totpEncryptionKey,ct));
        app.MapPut("/account/admin/news/{id:long}",async(HttpContext ctx,long id,NewsRequest request,CancellationToken ct)=>await SaveNews(db,ownerAccountId,ctx,request,id,passwordHasher,totpEncryptionKey,ct));
        app.MapPost("/account/admin/news/{id:long}/delete",async(HttpContext ctx,long id,AdminReauthenticationRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.PublishNews)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            var reauthentication=await AdminReauthentication.VerifyAsync(connection,tx,actor.Value.Id,request.ReauthPassword,request.ReauthTotpCode,passwordHasher,totpEncryptionKey,ct);
            if(AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure)return reauthenticationFailure;
            await using(var remove=connection.CreateCommand()){remove.Transaction=tx;remove.CommandText="UPDATE astatradon.news SET deleted_at=now(),updated_at=now() WHERE id=$1 AND deleted_at IS NULL";remove.Parameters.AddWithValue(id);if(await remove.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();}
            await using(var audit=connection.CreateCommand()){audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'dispatch.deleted',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"news:{id}");await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapGet("/account/admin/community/channels/{slug}/members",async(HttpContext ctx,string slug,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageCommunitySettings,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers.XContentTypeOptions="nosniff";
            await using var exists=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_channels WHERE slug=$1)");exists.Parameters.AddWithValue(slug);if(await exists.ExecuteScalarAsync(ct) is not true)return Results.NotFound();
            await using var cmd=db.CreateCommand("SELECT a.public_id,a.name,m.granted_at FROM astatradon.chat_channel_members m JOIN astatradon.accounts a ON a.id=m.account WHERE m.channel=$1 AND a.confirmed AND a.deleted_at IS NULL ORDER BY a.name,a.public_id");cmd.Parameters.AddWithValue(slug);await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{astatId=rd.GetInt64(0),username=rd.GetString(1),grantedAt=rd.GetDateTime(2)});return Results.Ok(rows);});
        app.MapGet("/account/admin/community/channels",async(HttpContext ctx,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageCommunitySettings,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers.XContentTypeOptions="nosniff";
            await using var cmd=db.CreateCommand("SELECT slug,title,post_mode,allowed_roles,is_closed FROM astatradon.chat_channels ORDER BY created_at");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{slug=rd.GetString(0),title=rd.GetString(1),postMode=rd.GetString(2),allowedRoles=rd.GetFieldValue<string[]>(3),isClosed=rd.GetBoolean(4)});return Results.Ok(rows);});
        app.MapPut("/account/admin/community/channels/{slug}/members/{astatId:long}",async(HttpContext ctx,string slug,long astatId,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageCommunitySettings)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            Guid accountId;
            await using(var account=connection.CreateCommand()){account.Transaction=tx;account.CommandText="SELECT id FROM astatradon.accounts WHERE public_id=$1 AND confirmed AND deleted_at IS NULL FOR KEY SHARE";account.Parameters.AddWithValue(astatId);var value=await account.ExecuteScalarAsync(ct);if(value is not Guid id){await tx.RollbackAsync(ct);return Results.NotFound();}accountId=id;}
            await using(var exists=connection.CreateCommand()){exists.Transaction=tx;exists.CommandText="SELECT EXISTS(SELECT 1 FROM astatradon.chat_channels WHERE slug=$1)";exists.Parameters.AddWithValue(slug);if(await exists.ExecuteScalarAsync(ct) is not true){await tx.RollbackAsync(ct);return Results.NotFound();}}
            var added=false;await using(var grant=connection.CreateCommand()){grant.Transaction=tx;grant.CommandText="INSERT INTO astatradon.chat_channel_members(channel,account,granted_by) VALUES($1,$2,$3) ON CONFLICT(channel,account) DO NOTHING";grant.Parameters.AddWithValue(slug);grant.Parameters.AddWithValue(accountId);grant.Parameters.AddWithValue(actor.Value.Id);added=await grant.ExecuteNonQueryAsync(ct)==1;}
            if(added)await using(var audit=connection.CreateCommand()){audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_channel_member_added',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"{slug}: {astatId}");await audit.ExecuteNonQueryAsync(ct);}await tx.CommitAsync(ct);return Results.NoContent();});
        app.MapDelete("/account/admin/community/channels/{slug}/members/{astatId:long}",async(HttpContext ctx,string slug,long astatId,CancellationToken ct)=>
            {if(db is null)return Results.StatusCode(503);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageCommunitySettings)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var channelLock=connection.CreateCommand()){channelLock.Transaction=tx;channelLock.CommandText="SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE";channelLock.Parameters.AddWithValue(slug);if(await channelLock.ExecuteScalarAsync(ct) is not string){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await using(var remove=connection.CreateCommand()){remove.Transaction=tx;remove.CommandText="DELETE FROM astatradon.chat_channel_members m USING astatradon.accounts a WHERE m.account=a.id AND m.channel=$1 AND a.public_id=$2";remove.Parameters.AddWithValue(slug);remove.Parameters.AddWithValue(astatId);if(await remove.ExecuteNonQueryAsync(ct)==0){await tx.RollbackAsync(ct);return Results.NotFound();}}
            await using(var audit=connection.CreateCommand()){audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_channel_member_removed',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"{slug}: {astatId}");await audit.ExecuteNonQueryAsync(ct);}await tx.CommitAsync(ct);return Results.NoContent();});
        app.MapPut("/account/admin/community/channels/{slug}",async(HttpContext ctx,string slug,ChannelPolicyRequest request,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);
            var allowed=request.AllowedRoles??[];if(request.PostMode is not("Everyone" or "Admin" or "Moderator" or "Selected")||!await AreValidChannelPostRolesAsync(db,allowed,ct))return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageCommunitySettings)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var channelLock=connection.CreateCommand()){channelLock.Transaction=tx;channelLock.CommandText="SELECT slug FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE";channelLock.Parameters.AddWithValue(slug);if(await channelLock.ExecuteScalarAsync(ct) is not string)return Results.NotFound();}
            await using(var cmd=connection.CreateCommand()){cmd.Transaction=tx;cmd.CommandText="UPDATE astatradon.chat_channels SET post_mode=$1,allowed_roles=$2,is_closed=COALESCE($3,is_closed) WHERE slug=$4";cmd.Parameters.AddWithValue(request.PostMode);cmd.Parameters.AddWithValue(allowed);cmd.Parameters.AddWithValue((object?)request.IsClosed??DBNull.Value);cmd.Parameters.AddWithValue(slug);if(await cmd.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();}
            await using(var audit=connection.CreateCommand()){audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_channel_policy_changed',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"{slug}: {request.PostMode}; closed={request.IsClosed?.ToString()??"unchanged"}");await audit.ExecuteNonQueryAsync(ct);}await tx.CommitAsync(ct);return Results.NoContent();});
        app.MapGet("/account/admin/community/reports",async(HttpContext ctx,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ModerateCommunity,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd=db.CreateCommand("SELECT r.id,r.message,r.reason,r.created_at,a.name,a.public_id,m.channel,m.body FROM astatradon.chat_reports r JOIN astatradon.accounts a ON a.id=r.reporter JOIN astatradon.chat_messages m ON m.id=r.message WHERE r.resolved_at IS NULL ORDER BY r.created_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),messageId=rd.GetInt64(1),reason=rd.GetString(2),createdAt=rd.GetDateTime(3),reporter=rd.GetString(4),reporterAstatId=rd.GetInt64(5),channel=rd.GetString(6),body=rd.GetString(7)});return Results.Ok(rows);});
        app.MapPut("/account/admin/community/reports/{id:long}",async(HttpContext ctx,long id,ChatReportResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ModerateCommunity)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var resolve=connection.CreateCommand())
            {resolve.Transaction=tx;resolve.CommandText="UPDATE astatradon.chat_reports SET resolved_by=$2,resolved_at=now(),resolution=$3 WHERE id=$1 AND resolved_at IS NULL";resolve.Parameters.AddWithValue(id);resolve.Parameters.AddWithValue(actor.Value.Id);resolve.Parameters.AddWithValue(request.Reason!.Trim());if(await resolve.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();}
            await using(var audit=connection.CreateCommand())
            {audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_report.resolved',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"report:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);return Results.NoContent();
        });

        app.MapGet("/account/notifications",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var blackOpsAllowed=await BlackOperationsPermissions.HasAsync(db,ctx,actor.Value.Id,"ReadSurface",ct);
            await using var cmd=db.CreateCommand("SELECT n.id,n.ticket,n.summary,n.created_at,t.subject,n.operation,o.title FROM astatradon.support_notifications n LEFT JOIN astatradon.support_tickets t ON t.id=n.ticket LEFT JOIN astatradon.black_ops_operations o ON o.id=n.operation WHERE n.account=$1 AND n.read_at IS NULL AND (n.operation IS NULL OR ($2 AND EXISTS(SELECT 1 FROM astatradon.black_ops_operation_members m WHERE m.operation=n.operation AND m.account=n.account))) ORDER BY n.created_at DESC,n.id DESC LIMIT 50");cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(blackOpsAllowed);await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct)){var hasTicket=!rd.IsDBNull(1);var hasOperation=!rd.IsDBNull(5);var ticketId=hasTicket?rd.GetInt64(1):0L;rows.Add(new{id=rd.GetInt64(0),ticketId,operationId=hasOperation?rd.GetGuid(5):(Guid?)null,summary=rd.GetString(2),createdAt=rd.GetDateTime(3),subject=hasTicket?rd.GetString(4):hasOperation?rd.GetString(6):"Уведомление аккаунта",type=hasTicket?"support":hasOperation?"black_ops":"account"});}ctx.Response.Headers.CacheControl="no-store";return Results.Ok(rows);
        });
        app.MapPut("/account/notifications/{id:long}/read", async (HttpContext ctx, long id, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct);
            if (actor is null) return Results.Unauthorized();
            var blackOpsAllowed = await BlackOperationsPermissions.HasAsync(db, ctx, actor.Value.Id, "ReadSurface", ct);
            await using var cmd = db.CreateCommand("""
                UPDATE astatradon.support_notifications n SET read_at=now()
                WHERE n.id=$1 AND n.account=$2 AND n.read_at IS NULL
                  AND (n.operation IS NULL OR ($3 AND EXISTS(
                    SELECT 1 FROM astatradon.black_ops_operation_members m
                    WHERE m.operation=n.operation AND m.account=n.account)))
                """);
            cmd.Parameters.AddWithValue(id);
            cmd.Parameters.AddWithValue(actor.Value.Id);
            cmd.Parameters.AddWithValue(blackOpsAllowed);
            return await cmd.ExecuteNonQueryAsync(ct)>0 ? Results.NoContent() : Results.NotFound();
        });
        app.MapGet("/support/tickets", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var staff = await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct);
            await using var cmd = db.CreateCommand("""
                SELECT t.id,t.category,t.subject,t.status,t.priority,t.created_at,t.updated_at,a.name,a.public_id,t.assignee,assignee.name,t.rating,
                       (SELECT count(*) FROM astatradon.support_messages m WHERE m.ticket=t.id)
                FROM astatradon.support_tickets t JOIN astatradon.accounts a ON a.id=t.owner LEFT JOIN astatradon.accounts assignee ON assignee.id=t.assignee
                WHERE ($1 OR t.owner=$2) ORDER BY t.updated_at DESC LIMIT 200
                """);
            cmd.Parameters.AddWithValue(staff); cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { id=rd.GetInt64(0), category=rd.GetString(1), subject=rd.GetString(2), status=rd.GetString(3), priority=rd.GetString(4), createdAt=rd.GetDateTime(5), updatedAt=rd.GetDateTime(6), owner=rd.GetString(7), ownerAstatId=rd.GetInt64(8), assigneeId=staff&&!rd.IsDBNull(9)?rd.GetGuid(9):(Guid?)null, assignee=staff&&!rd.IsDBNull(10)?rd.GetString(10):null, rating=rd.IsDBNull(11)?(int?)null:rd.GetInt16(11), messages=rd.GetInt64(12) });
            return Results.Ok(rows);
        });
        app.MapGet("/account/admin/support/assignees",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(!await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct))return Results.StatusCode(403);
            await using var command=db.CreateCommand("SELECT a.id,a.name,a.public_id,a.role FROM astatradon.accounts a JOIN astatradon.platform_roles r ON r.role_key=a.role WHERE a.confirmed AND a.deleted_at IS NULL AND (a.role<>'Owner' OR a.id=$1) AND 'ManageSupport'=ANY(r.permissions) ORDER BY r.priority DESC,a.name LIMIT 100");command.Parameters.AddWithValue((object?)ownerAccountId??DBNull.Value);
            await using var reader=await command.ExecuteReaderAsync(ct);var users=new List<object>();while(await reader.ReadAsync(ct))users.Add(new{id=reader.GetGuid(0),username=reader.GetString(1),astatId=reader.GetInt64(2),role=reader.GetString(3)});return Results.Ok(users);
        });
        app.MapPost("/support/tickets", async (HttpContext ctx, SupportTicketRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            string[] categories = ["Technical","Account","Security","Suggestion","Report","Appeal"];
            string[] priorities = ["Low","Normal","High","Urgent"];
            var priority = request.Priority ?? "Normal";
            if (request.Subject is null || request.Subject.Trim().Length is <3 or >140 || request.Body is null || request.Body.Trim().Length is <1 or >8000 || !categories.Contains(request.Category) || !priorities.Contains(priority, StringComparer.Ordinal)) return Results.BadRequest();
            await using var connection = await db.OpenConnectionAsync(ct); await using var tx = await connection.BeginTransactionAsync(ct);
            long id;
            await using (var create = new NpgsqlCommand("INSERT INTO astatradon.support_tickets(owner,category,subject,priority) VALUES($1,$2,$3,$4) RETURNING id", connection, tx))
            { create.Parameters.AddWithValue(actor.Value.Id); create.Parameters.AddWithValue(request.Category); create.Parameters.AddWithValue(request.Subject.Trim()); create.Parameters.AddWithValue(priority); id = (long)(await create.ExecuteScalarAsync(ct))!; }
            await using (var message = new NpgsqlCommand("INSERT INTO astatradon.support_messages(ticket,sender,body) VALUES($1,$2,$3)", connection, tx))
            { message.Parameters.AddWithValue(id); message.Parameters.AddWithValue(actor.Value.Id); message.Parameters.AddWithValue(request.Body.Trim()); await message.ExecuteNonQueryAsync(ct); }
            await NotifySupportStaffAsync(connection,tx,id,actor.Value.Id,$"ticket-created:{id}",$"Новое обращение #{id}: {request.Subject.Trim()}",ct);
            await tx.CommitAsync(ct); return Results.Created($"/support/tickets/{id}", new { id });
        });
        app.MapGet("/support/tickets/{id:long}/messages", async (HttpContext ctx, long id, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var check = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.support_tickets WHERE id=$1 AND (owner=$2 OR $3))");
            var staff = await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct);
            check.Parameters.AddWithValue(id); check.Parameters.AddWithValue(actor.Value.Id); check.Parameters.AddWithValue(staff);
            if (!(bool)(await check.ExecuteScalarAsync(ct) ?? false)) return Results.NotFound();
            await using var cmd=db.CreateCommand("SELECT m.id,m.body,m.created_at,a.name,a.public_id,a.role,x.id,x.file_name FROM astatradon.support_messages m JOIN astatradon.accounts a ON a.id=m.sender LEFT JOIN astatradon.support_attachments x ON x.message=m.id WHERE m.ticket=$1 ORDER BY m.created_at");
            cmd.Parameters.AddWithValue(id); await using var rd=await cmd.ExecuteReaderAsync(ct); var rows=new List<object>();
            while(await rd.ReadAsync(ct)) rows.Add(new{id=rd.GetInt64(0),body=rd.GetString(1),createdAt=rd.GetDateTime(2),sender=rd.GetString(3),senderAstatId=rd.GetInt64(4),role=rd.GetString(5),attachmentId=rd.IsDBNull(6)?(long?)null:rd.GetInt64(6),attachmentName=rd.IsDBNull(7)?null:rd.GetString(7)});
            return Results.Ok(rows);
        });
        app.MapPost("/support/tickets/{id:long}/messages", async (HttpContext ctx, long id, SupportMessageRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor=await Actor(db,ctx,ct); if(actor is null)return Results.Unauthorized();
            if(request.Body is null||request.Body.Trim().Length is <1 or >8000)return Results.BadRequest();
            var staff=await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using var cmd=connection.CreateCommand();cmd.Transaction=tx;cmd.CommandText="INSERT INTO astatradon.support_messages(ticket,sender,body) SELECT t.id,$2,$3 FROM astatradon.support_tickets t WHERE t.id=$1 AND (t.owner=$2 OR $4) AND t.status NOT IN ('Resolved','Closed') RETURNING id";
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(staff);
            var inserted=await cmd.ExecuteScalarAsync(ct);if(inserted is null)return Results.NotFound();var messageId=(long)inserted;
            await using(var update=connection.CreateCommand())
            {update.Transaction=tx;update.CommandText="UPDATE astatradon.support_tickets SET updated_at=now(),status=CASE WHEN status='Waiting for User' AND $2 THEN 'In Progress' ELSE status END WHERE id=$1";update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(staff);await update.ExecuteNonQueryAsync(ct);}
            Guid ownerId;Guid? assigneeId;string subject;
            await using(var owner=connection.CreateCommand())
            {owner.Transaction=tx;owner.CommandText="SELECT owner,assignee,subject FROM astatradon.support_tickets WHERE id=$1";owner.Parameters.AddWithValue(id);await using var reader=await owner.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();ownerId=reader.GetGuid(0);assigneeId=reader.IsDBNull(1)?null:reader.GetGuid(1);subject=reader.GetString(2);}
            var eventKey="message:"+messageId;var summary=$"Новый ответ в обращении #{id}: {subject}";
            if(staff)await AddSupportNotificationAsync(connection,tx,ownerId,id,eventKey,summary,ct);
            else if(assigneeId is Guid assigned&&assigned!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,assigned,id,eventKey,summary,ct);
            else await NotifySupportStaffAsync(connection,tx,id,actor.Value.Id,eventKey,summary,ct);
            await tx.CommitAsync(ct);return Results.Created($"/support/tickets/{id}/messages/{messageId}",new{id=messageId});
        });
        app.MapPost("/support/tickets/{id:long}/reopen", async (HttpContext ctx, long id, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var connection = await db.OpenConnectionAsync(ct);
            await using var tx = await connection.BeginTransactionAsync(ct);
            string status;
            string subject;
            await using (var current = new NpgsqlCommand("SELECT status,subject FROM astatradon.support_tickets WHERE id=$1 AND owner=$2 FOR UPDATE", connection, tx))
            {
                current.Parameters.AddWithValue(id);
                current.Parameters.AddWithValue(actor.Value.Id);
                await using var reader = await current.ExecuteReaderAsync(ct);
                if (!await reader.ReadAsync(ct)) return Results.NotFound();
                status = reader.GetString(0);
                subject = reader.GetString(1);
            }
            if (status is not ("Resolved" or "Closed")) return Results.Conflict();
            await using (var update = new NpgsqlCommand("UPDATE astatradon.support_tickets SET status='Open',updated_at=now() WHERE id=$1 AND owner=$2", connection, tx))
            {
                update.Parameters.AddWithValue(id);
                update.Parameters.AddWithValue(actor.Value.Id);
                if (await update.ExecuteNonQueryAsync(ct) != 1) return Results.NotFound();
            }
            await NotifySupportStaffAsync(connection, tx, id, actor.Value.Id,
                $"ticket-reopened:{id}:{DateTimeOffset.UtcNow.UtcTicks}", $"Пользователь переоткрыл обращение #{id}: {subject}.", ct);
            await tx.CommitAsync(ct);
            return Results.NoContent();
        });
        app.MapPut("/support/tickets/{id:long}/rating", async (HttpContext ctx, long id, SupportRatingRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            if (request.Rating is < 1 or > 5) return Results.BadRequest(new { message = "Оценка должна быть от 1 до 5." });
            await using var connection = await db.OpenConnectionAsync(ct);
            await using var tx = await connection.BeginTransactionAsync(ct);
            string? status;
            await using (var ticket = new NpgsqlCommand("SELECT status FROM astatradon.support_tickets WHERE id=$1 AND owner=$2 FOR UPDATE", connection, tx))
            {
                ticket.Parameters.AddWithValue(id); ticket.Parameters.AddWithValue(actor.Value.Id);
                status = await ticket.ExecuteScalarAsync(ct) as string;
            }
            if (status is null) return Results.NotFound();
            if (status is not ("Resolved" or "Closed")) return Results.Conflict(new { message = "Оценить можно только завершённое обращение." });
            await using (var save = new NpgsqlCommand("UPDATE astatradon.support_tickets SET rating=$3,updated_at=now() WHERE id=$1 AND owner=$2", connection, tx))
            {
                save.Parameters.AddWithValue(id); save.Parameters.AddWithValue(actor.Value.Id); save.Parameters.AddWithValue((short)request.Rating);
                if (await save.ExecuteNonQueryAsync(ct) != 1) return Results.NotFound();
            }
            await tx.CommitAsync(ct);
            return Results.Ok(new { rating = request.Rating });
        });
        app.MapPost("/support/tickets/{id:long}/attachments",async(HttpContext ctx,long id,SupportAttachmentRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.FileName is null||request.ContentBase64 is null||request.ContentBase64.Length>180000)return Results.BadRequest();
            var fileName=request.FileName.Trim().Replace('\\','/').Split('/').Last();
            if(fileName.Length is <1 or >100||fileName.Any(char.IsControl)||Path.GetExtension(fileName).ToLowerInvariant() is not(".txt" or ".log" or ".csv" or ".json"))return Results.BadRequest();
            byte[] content;try{content=Convert.FromBase64String(request.ContentBase64);}catch(FormatException){return Results.BadRequest();}
            if(content.Length is <1 or >131072)return Results.BadRequest();
            string text;try{text=new UTF8Encoding(false,true).GetString(content);}catch(DecoderFallbackException){return Results.BadRequest();}
            if(text.Any(c=>char.IsControl(c)&&c is not '\r' and not '\n' and not '\t'))return Results.BadRequest();
            var digest=SHA256.HashData(content);var staff=await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);string ticketStatus;
            await using(var check=new NpgsqlCommand("SELECT status FROM astatradon.support_tickets WHERE id=$1 AND (owner=$2 OR $3) FOR UPDATE",connection,tx))
            {check.Parameters.AddWithValue(id);check.Parameters.AddWithValue(actor.Value.Id);check.Parameters.AddWithValue(staff);var value=await check.ExecuteScalarAsync(ct);if(value is not string found)return Results.NotFound();ticketStatus=found;}
            if(ticketStatus is "Resolved" or "Closed")return Results.Conflict();
            long messageId;await using(var message=new NpgsqlCommand("INSERT INTO astatradon.support_messages(ticket,sender,body) VALUES($1,$2,$3) RETURNING id",connection,tx))
            {message.Parameters.AddWithValue(id);message.Parameters.AddWithValue(actor.Value.Id);message.Parameters.AddWithValue("Вложение: "+fileName+" · SHA-256 "+Convert.ToHexString(digest));messageId=(long)(await message.ExecuteScalarAsync(ct))!;}
            long attachmentId;await using(var upload=new NpgsqlCommand("INSERT INTO astatradon.support_attachments(message,file_name,sha256,content) VALUES($1,$2,$3,$4) RETURNING id",connection,tx))
            {upload.Parameters.AddWithValue(messageId);upload.Parameters.AddWithValue(fileName);upload.Parameters.AddWithValue(digest);upload.Parameters.AddWithValue(content);attachmentId=(long)(await upload.ExecuteScalarAsync(ct))!;}
            await using(var update=new NpgsqlCommand("UPDATE astatradon.support_tickets SET updated_at=now() WHERE id=$1",connection,tx)){update.Parameters.AddWithValue(id);await update.ExecuteNonQueryAsync(ct);}
            Guid ownerId;Guid? assigneeId;string subject;
            await using(var owner=new NpgsqlCommand("SELECT owner,assignee,subject FROM astatradon.support_tickets WHERE id=$1",connection,tx)){owner.Parameters.AddWithValue(id);await using var reader=await owner.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();ownerId=reader.GetGuid(0);assigneeId=reader.IsDBNull(1)?null:reader.GetGuid(1);subject=reader.GetString(2);}
            var eventKey="message:"+messageId;var summary=$"Вложение добавлено в обращение #{id}: {subject}";if(staff)await AddSupportNotificationAsync(connection,tx,ownerId,id,eventKey,summary,ct);else if(assigneeId is Guid assigned&&assigned!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,assigned,id,eventKey,summary,ct);else await NotifySupportStaffAsync(connection,tx,id,actor.Value.Id,eventKey,summary,ct);
            await tx.CommitAsync(ct);return Results.Created($"/support/tickets/{id}/attachments/{attachmentId}",new{id=attachmentId,fileName,size=content.Length,sha256=Convert.ToHexString(digest)});
        });
        app.MapGet("/support/tickets/{id:long}/attachments/{attachmentId:long}",async(HttpContext ctx,long id,long attachmentId,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();var staff=await HasPermission(db,actor.Value.Id,actor.Value.Role,ownerAccountId,PlatformPermission.ManageSupport,ct);
            await using var cmd=db.CreateCommand("SELECT x.file_name,x.sha256,x.content FROM astatradon.support_attachments x JOIN astatradon.support_messages m ON m.id=x.message JOIN astatradon.support_tickets t ON t.id=m.ticket WHERE t.id=$1 AND x.id=$2 AND (t.owner=$3 OR $4)");
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(attachmentId);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(staff);
            await using var rd=await cmd.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();var fileName=rd.GetString(0);var expectedHash=(byte[])rd[1];var content=(byte[])rd[2];
            var actualHash=SHA256.HashData(content);
            if(expectedHash.Length!=SHA256.HashSizeInBytes||!CryptographicOperations.FixedTimeEquals(actualHash,expectedHash))return Results.StatusCode(StatusCodes.Status500InternalServerError);
            var hash=Convert.ToHexString(expectedHash);
            ctx.Response.Headers.XContentTypeOptions="nosniff";ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers["X-Content-SHA256"]=hash;
            return Results.File(content,"application/octet-stream",fileName,enableRangeProcessing:false);
        });
        app.MapPut("/account/admin/support/tickets/{id:long}", async (HttpContext ctx,long id,SupportTicketStatusRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);
            string[] statuses=["Open","In Progress","Waiting for User","Resolved","Closed"];
            string[] priorities=["Low","Normal","High","Urgent"];
            if(!statuses.Contains(request.Status)||!priorities.Contains(request.Priority)||(request.ClearAssignee&&request.Assignee is not null))return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
            string assigneeRole=actor.Value.Role;
            if(request.Assignee is Guid assigneeId)
            {
                await using var assigneeCheck=new NpgsqlCommand("SELECT role FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL FOR UPDATE",connection,tx);assigneeCheck.Parameters.AddWithValue(assigneeId);
                assigneeRole=(string?)await assigneeCheck.ExecuteScalarAsync(ct)??"";if(assigneeRole.Length==0)return Results.BadRequest();
            }
            var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,assigneeRole,assigneeRole,ownerAccountId==actor.Value.Id,ct);
            if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.ManageSupport)))return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.Assignee is not null&&!authority.RequestedPermissions.Contains(nameof(PlatformPermission.ManageSupport)))return Results.BadRequest();
            Guid ownerId;Guid? previousAssignee;string previousStatus;string subject;
            await using(var current=connection.CreateCommand())
            {current.Transaction=tx;current.CommandText="SELECT owner,status,subject,assignee FROM astatradon.support_tickets WHERE id=$1 FOR UPDATE";current.Parameters.AddWithValue(id);await using var reader=await current.ExecuteReaderAsync(ct);if(!await reader.ReadAsync(ct))return Results.NotFound();ownerId=reader.GetGuid(0);previousStatus=reader.GetString(1);subject=reader.GetString(2);previousAssignee=reader.IsDBNull(3)?null:reader.GetGuid(3);}
            await using(var cmd=connection.CreateCommand())
            {cmd.Transaction=tx;cmd.CommandText="UPDATE astatradon.support_tickets SET status=$1,priority=$2,assignee=CASE WHEN $3 THEN NULL WHEN $4::uuid IS NULL THEN assignee ELSE $4 END,updated_at=now() WHERE id=$5";cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue(request.ClearAssignee);cmd.Parameters.AddWithValue((object?)request.Assignee??DBNull.Value);cmd.Parameters.AddWithValue(id);await cmd.ExecuteNonQueryAsync(ct);}
            await using(var audit=connection.CreateCommand())
            {audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'support_ticket_updated',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"Ticket {id}: {request.Status}/{request.Priority}; assignee={(request.ClearAssignee?"cleared":request.Assignee?.ToString()??"unchanged")}");await audit.ExecuteNonQueryAsync(ct);}
            if(previousStatus!=request.Status)await AddSupportNotificationAsync(connection,tx,ownerId,id,$"status:{id}:{DateTimeOffset.UtcNow.UtcTicks}",$"Статус обращения «{subject}» изменён на {request.Status}.",ct);
            var nextAssignee=request.ClearAssignee?null:request.Assignee??previousAssignee;
            if(nextAssignee!=previousAssignee)
            {
                if(previousAssignee is Guid previous&&previous!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,previous,id,$"unassignment:{id}:{DateTimeOffset.UtcNow.UtcTicks}",$"Назначение ответственного по обращению #{id} изменено.",ct);
                if(nextAssignee is Guid assigned)
                {
                    if(assigned!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,assigned,id,$"assignment:{id}:{DateTimeOffset.UtcNow.UtcTicks}",$"Вам назначено обращение #{id}: {subject}.",ct);
                    if(ownerId!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,ownerId,id,$"assignee-change:{id}:{DateTimeOffset.UtcNow.UtcTicks}",$"По вашему обращению назначен ответственный сотрудник.",ct);
                }
                else if(ownerId!=actor.Value.Id)await AddSupportNotificationAsync(connection,tx,ownerId,id,$"assignee-clear:{id}:{DateTimeOffset.UtcNow.UtcTicks}",$"Ответственный сотрудник по вашему обращению снят.",ct);
            }
            await tx.CommitAsync(ct);return Results.NoContent();
        });

        app.MapGet("/account/admin/academy/progression/{target:guid}",async(HttpContext ctx,Guid target,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);
            await using var account=db.CreateCommand("SELECT name,public_id,created_at,xp FROM astatradon.accounts WHERE id=$1 AND deleted_at IS NULL");account.Parameters.AddWithValue(target);await using var rd=await account.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();var name=rd.GetString(0);var astatId=rd.GetInt64(1);var created=rd.GetDateTime(2);var xp=rd.GetInt64(3);await rd.CloseAsync();var completions=new List<object>();await using(var courses=db.CreateCommand("SELECT course,score,completed_at FROM astatradon.academy_completions WHERE account=$1 ORDER BY completed_at DESC")){courses.Parameters.AddWithValue(target);await using var cr=await courses.ExecuteReaderAsync(ct);while(await cr.ReadAsync(ct))completions.Add(new{courseId=cr.GetString(0),score=cr.GetInt32(1),completedAt=cr.GetDateTime(2)});}var badges=new List<object>();await using(var awards=db.CreateCommand("SELECT code,reason,earned_at FROM astatradon.achievements WHERE account=$1 ORDER BY earned_at DESC")){awards.Parameters.AddWithValue(target);await using var ar=await awards.ExecuteReaderAsync(ct);while(await ar.ReadAsync(ct))badges.Add(new{code=ar.GetString(0),reason=ar.GetString(1),earnedAt=ar.GetDateTime(2)});}var level=AstatRankProgression.LevelForXp(xp);return Results.Ok(new{userName=name,astatId,createdAt=created,xp,level,rank=AstatRankProgression.RankForLevel(level),completions,achievements=badges});
        });
        app.MapGet("/account/progression", async (HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            var achievementProgress=await AchievementProgression.EvaluateAsync(db,actor.Value.Id,ownerAccountId,ct);
            long xp;DateTimeOffset joined;
            await using(var account=db.CreateCommand("SELECT xp,created_at FROM astatradon.accounts WHERE id=$1"))
            {account.Parameters.AddWithValue(actor.Value.Id);await using var rd=await account.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.Unauthorized();xp=rd.GetInt64(0);joined=rd.GetFieldValue<DateTimeOffset>(1);}
            var awards=new Dictionary<string,DateTimeOffset>(StringComparer.Ordinal);
            await using(var cmd=db.CreateCommand("SELECT code,earned_at FROM astatradon.achievements WHERE account=$1"))
            {cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))awards[rd.GetString(0)]=rd.GetFieldValue<DateTimeOffset>(1);}
            if(ownerAccountId==actor.Value.Id&&actor.Value.Role=="Owner")awards.TryAdd("founder",joined);
            if(joined<=DateTimeOffset.UtcNow.AddDays(-365))awards.TryAdd("astat_veteran",joined.AddDays(365));
            var badges=awards.Where(x=>AchievementProgression.Catalog.ContainsKey(x.Key)).Select(x=>new{code=x.Key,title=AchievementProgression.Catalog[x.Key].Title,description=AchievementProgression.Catalog[x.Key].Description,category=AchievementProgression.Catalog[x.Key].Category,rarity=AchievementProgression.Catalog[x.Key].Rarity,icon=AchievementProgression.Catalog[x.Key].Icon,earnedAt=x.Value}).OrderBy(x=>x.earnedAt).ToArray();
            var completions=new List<object>();
            await using(var cmd=db.CreateCommand("SELECT course,score,completed_at FROM astatradon.academy_completions WHERE account=$1 ORDER BY completed_at"))
            {cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))completions.Add(new{courseId=rd.GetString(0),score=rd.GetInt32(1),completedAt=rd.GetFieldValue<DateTimeOffset>(2)});}
            var ctfCompletions=new List<string>();await using(var cmd=db.CreateCommand("SELECT challenge FROM astatradon.academy_ctf_completions WHERE account=$1 ORDER BY completed_at")){cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))ctfCompletions.Add(rd.GetString(0));}
            var level=AstatRankProgression.LevelForXp(xp);return Results.Ok(new{xp,level,rank=AstatRankProgression.RankForLevel(level),xpToNextLevel=AstatRankProgression.XpToNextLevel(xp),achievements=badges,achievementProgress,completions,ctfCompletions});
        });
        app.MapGet("/account/progression/history",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();var events=new List<object>();
            await using var cmd=db.CreateCommand("SELECT source,amount,created_at FROM astatradon.xp_events WHERE account=$1 ORDER BY created_at DESC,id DESC LIMIT 100");cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))events.Add(new{source=rd.GetString(0),xp=rd.GetInt32(1),createdAt=rd.GetFieldValue<DateTimeOffset>(2)});return Results.Ok(events);
        });
        app.MapGet("/rank/leaderboard",async(HttpContext ctx,string? period,string? direction,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            period=string.IsNullOrWhiteSpace(period)?"overall":period.Trim().ToLowerInvariant();direction=string.IsNullOrWhiteSpace(direction)?"overall":direction.Trim().ToLowerInvariant();
            if(period is not ("overall" or "season")||direction is not ("overall" or "academy" or "ctf" or "community"))return Results.BadRequest(new{message="Проверьте период и направление рейтинга."});
            var rows=new List<object>();
            if(period=="overall"&&direction=="overall")
            {
                await using var cmd=db.CreateCommand("SELECT a.name,a.public_id,a.xp FROM astatradon.accounts a LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE a.confirmed AND a.deleted_at IS NULL AND COALESCE((p.visibility->>'achievements')::boolean,true) ORDER BY a.xp DESC,a.created_at ASC LIMIT 25");await using var rd=await cmd.ExecuteReaderAsync(ct);var place=0;while(await rd.ReadAsync(ct)){var xp=rd.GetInt64(2);var level=AstatRankProgression.LevelForXp(xp);rows.Add(new{place=++place,username=rd.GetString(0),astatId=rd.GetInt64(1),xp,level,rank=AstatRankProgression.RankForLevel(level)});}return Results.Ok(rows);
            }
            const string sql="""
                SELECT a.name,a.public_id,COALESCE(SUM(x.amount),0)::bigint
                FROM astatradon.accounts a
                LEFT JOIN astatradon.profiles p ON p.account=a.id
                JOIN astatradon.xp_events x ON x.account=a.id
                    AND ($2='overall' OR ($2='academy' AND x.source='academy_course') OR
                         ($2='ctf' AND left(x.source,4)='ctf_') OR ($2='community' AND x.source='forum_helpful'))
                    AND ($1='overall' OR x.created_at >= (date_trunc('quarter',now() AT TIME ZONE 'UTC') AT TIME ZONE 'UTC'))
                WHERE a.confirmed AND a.deleted_at IS NULL AND COALESCE((p.visibility->>'achievements')::boolean,true)
                GROUP BY a.id,a.name,a.public_id,a.created_at ORDER BY SUM(x.amount) DESC,a.created_at ASC LIMIT 25
                """;
            await using(var cmd=db.CreateCommand(sql)){cmd.Parameters.AddWithValue(period);cmd.Parameters.AddWithValue(direction);await using var rd=await cmd.ExecuteReaderAsync(ct);var place=0;while(await rd.ReadAsync(ct)){var xp=rd.GetInt64(2);var level=AstatRankProgression.LevelForXp(xp);rows.Add(new{place=++place,username=rd.GetString(0),astatId=rd.GetInt64(1),xp,level,rank=AstatRankProgression.RankForLevel(level)});}}
            return Results.Ok(rows);
        });
        app.MapPost("/academy/ctf/submit",async(HttpContext ctx,CtfSubmissionRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.ChallengeId is null||!CtfChallenges.TryGetValue(request.ChallengeId,out var challenge)||request.Answer is null||request.Answer.Trim().Length is <3 or >160||request.Answer.Any(char.IsControl))return Results.BadRequest(new{message="Проверьте идентификатор задания и формат ответа."});
            if(!string.Equals(request.Answer.Trim(),challenge.Answer,StringComparison.OrdinalIgnoreCase))return Results.BadRequest(new{message="Ответ не совпал с учебными данными."});
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using var insert=new NpgsqlCommand("INSERT INTO astatradon.academy_ctf_completions(account,challenge,difficulty,score) VALUES($1,$2,$3,$4) ON CONFLICT(account,challenge) DO NOTHING RETURNING challenge",connection,tx);
            insert.Parameters.AddWithValue(actor.Value.Id);insert.Parameters.AddWithValue(request.ChallengeId);insert.Parameters.AddWithValue(challenge.Difficulty);insert.Parameters.AddWithValue(challenge.Xp);
            if(await insert.ExecuteScalarAsync(ct) is null){await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=true,xpAdded=0,difficulty=challenge.Difficulty});}
            long xp;await using(var add=new NpgsqlCommand("UPDATE astatradon.accounts SET xp=xp+$2 WHERE id=$1 RETURNING xp",connection,tx)){add.Parameters.AddWithValue(actor.Value.Id);add.Parameters.AddWithValue(challenge.Xp);xp=(long)(await add.ExecuteScalarAsync(ct))!;}
            await using(var evt=new NpgsqlCommand("INSERT INTO astatradon.xp_events(account,event_key,source,amount) VALUES($1,$2,$3,$4) ON CONFLICT(account,event_key) DO NOTHING",connection,tx)){evt.Parameters.AddWithValue(actor.Value.Id);evt.Parameters.AddWithValue("ctf:"+request.ChallengeId);evt.Parameters.AddWithValue("ctf_"+challenge.Difficulty.ToLowerInvariant());evt.Parameters.AddWithValue(challenge.Xp);await evt.ExecuteNonQueryAsync(ct);}
            var level=AstatRankProgression.LevelForXp(xp);await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=false,xpAdded=challenge.Xp,difficulty=challenge.Difficulty,xp,level,rank=AstatRankProgression.RankForLevel(level),xpToNextLevel=AstatRankProgression.XpToNextLevel(xp)});
        });
        app.MapPost("/academy/complete", async (HttpContext ctx,AcademyCompletionRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.CourseId is null||request.CourseId.Length>48)return Results.BadRequest(new{message="Курс или ответ не прошёл проверку."});
            var correctAnswer=await GetAcademyAnswerAsync(db,request.CourseId,ct);
            if(correctAnswer is null||request.AnswerIndex!=correctAnswer.Value)return Results.BadRequest(new{message="Курс или ответ не прошёл проверку."});
            var achievement=Courses.TryGetValue(request.CourseId,out var course)?course.Achievement:null;
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using var insert=new NpgsqlCommand("INSERT INTO astatradon.academy_completions(account,course,score) VALUES($1,$2,100) ON CONFLICT(account,course) DO NOTHING RETURNING course",connection,tx);
            insert.Parameters.AddWithValue(actor.Value.Id);insert.Parameters.AddWithValue(request.CourseId);var created=await insert.ExecuteScalarAsync(ct);
            if(created is null){await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=true,xpAdded=0});}
            long xp;
            await using(var addXp=new NpgsqlCommand("UPDATE astatradon.accounts SET xp=xp+75 WHERE id=$1 RETURNING xp",connection,tx))
            {addXp.Parameters.AddWithValue(actor.Value.Id);xp=(long)(await addXp.ExecuteScalarAsync(ct))!;}
            await using(var eventXp=new NpgsqlCommand("INSERT INTO astatradon.xp_events(account,event_key,source,amount) VALUES($1,$2,'academy_course',75) ON CONFLICT(account,event_key) DO NOTHING",connection,tx))
            {eventXp.Parameters.AddWithValue(actor.Value.Id);eventXp.Parameters.AddWithValue("academy:"+request.CourseId);await eventXp.ExecuteNonQueryAsync(ct);}
            var awardCodes=new List<string>();
            await using(var first=new NpgsqlCommand("INSERT INTO astatradon.achievements(account,code,reason) SELECT $1,'first_trace','Completed first Academy course' WHERE (SELECT count(*) FROM astatradon.academy_completions WHERE account=$1)=1 ON CONFLICT DO NOTHING RETURNING code",connection,tx))
            {first.Parameters.AddWithValue(actor.Value.Id);if(await first.ExecuteScalarAsync(ct) is string c)awardCodes.Add(c);}
            if(achievement is string achievementCode)
            {
                await using var award=new NpgsqlCommand("INSERT INTO astatradon.achievements(account,code,reason) VALUES($1,$2,$3) ON CONFLICT DO NOTHING RETURNING code",connection,tx);
                award.Parameters.AddWithValue(actor.Value.Id);award.Parameters.AddWithValue(achievementCode);award.Parameters.AddWithValue("Completed Academy course "+request.CourseId);if(await award.ExecuteScalarAsync(ct) is string awarded)awardCodes.Add(awarded);
            }
            var level=AstatRankProgression.LevelForXp(xp);await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=false,xpAdded=75,lessonXp=25,quizXp=50,xp,level,rank=AstatRankProgression.RankForLevel(level),xpToNextLevel=AstatRankProgression.XpToNextLevel(xp),newAchievements=awardCodes});
        });
        app.MapPost("/account/admin/achievements/{target:guid}",async(HttpContext ctx,Guid target,ManualAchievementRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);
            if(request.Code is not("early_access" or "bug_hunter")||request.Reason is null||request.Reason.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var targetLock=new NpgsqlCommand("SELECT id FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL FOR UPDATE",connection,tx)){targetLock.Parameters.AddWithValue(target);if(await targetLock.ExecuteScalarAsync(ct) is not Guid)return Results.NotFound();}
            await using var award=new NpgsqlCommand("INSERT INTO astatradon.achievements(account,code,actor,reason) VALUES($1,$2,$3,$4) ON CONFLICT DO NOTHING RETURNING code",connection,tx);
            award.Parameters.AddWithValue(target);award.Parameters.AddWithValue(request.Code);award.Parameters.AddWithValue(actor.Value.Id);award.Parameters.AddWithValue(request.Reason.Trim());
            if(await award.ExecuteScalarAsync(ct) is null)return Results.Conflict(new{message="Эта награда уже назначена аккаунту."});
            await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'achievement_awarded',$3)",connection,tx);
            audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(target);audit.Parameters.AddWithValue(request.Code+": "+request.Reason.Trim());await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.Created($"/account/progression",new{target,code=request.Code});
        });
    }

    private static async Task<IResult> SaveNews(NpgsqlDataSource? db,Guid? ownerAccountId,HttpContext ctx,NewsRequest request,long? id,IPasswordHasher<string> passwordHasher,string? totpEncryptionKey,CancellationToken ct)
    {
        if(db is null)return Results.StatusCode(503);
        if(request.Title is null||request.Title.Trim().Length is <1 or >180||request.Summary is null||request.Summary.Trim().Length is <1 or >500||request.Body is null||request.Body.Trim().Length is <1 or >20000||!NewsCategories.Contains(request.Category)||!SafeHttps(request.ImageUrl)||request.AppVersion?.Length>40)return Results.BadRequest();
        await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
        var actor=await LockedActor(connection,tx,ctx,ct);if(actor is null)return Results.Unauthorized();
        var authority=await RolePermissions.ReadAssignmentSnapshotAsync(connection,tx,actor.Value.Role,actor.Value.Role,actor.Value.Role,ownerAccountId==actor.Value.Id,ct);
        if(!authority.ActorPermissions.Contains(nameof(PlatformPermission.PublishNews)))return Results.StatusCode(StatusCodes.Status403Forbidden);
        var reauthentication=await AdminReauthentication.VerifyAsync(connection,tx,actor.Value.Id,request.ReauthPassword,request.ReauthTotpCode,passwordHasher,totpEncryptionKey,ct);
        if(AdminReauthentication.FailureResult(reauthentication) is IResult reauthenticationFailure)return reauthenticationFailure;
        long newsId;
        if(id is null)
        {
            await using var create=connection.CreateCommand();create.Transaction=tx;create.CommandText="INSERT INTO astatradon.news(title,summary,body,category,image_url,app_version,author,pinned) VALUES($1,$2,$3,$4,$5,$6,$7,$8) RETURNING id";
            create.Parameters.AddWithValue(request.Title.Trim());create.Parameters.AddWithValue(request.Summary.Trim());create.Parameters.AddWithValue(request.Body.Trim());create.Parameters.AddWithValue(request.Category);create.Parameters.AddWithValue((object?)request.ImageUrl??DBNull.Value);create.Parameters.AddWithValue((object?)request.AppVersion??DBNull.Value);create.Parameters.AddWithValue(actor.Value.Id);create.Parameters.AddWithValue(request.Pinned);newsId=(long)(await create.ExecuteScalarAsync(ct))!;
        }
        else
        {
            newsId=id.Value;await using var update=connection.CreateCommand();update.Transaction=tx;update.CommandText="UPDATE astatradon.news SET title=$1,summary=$2,body=$3,category=$4,image_url=$5,app_version=$6,pinned=$7,updated_at=now() WHERE id=$8 AND deleted_at IS NULL";
            update.Parameters.AddWithValue(request.Title.Trim());update.Parameters.AddWithValue(request.Summary.Trim());update.Parameters.AddWithValue(request.Body.Trim());update.Parameters.AddWithValue(request.Category);update.Parameters.AddWithValue((object?)request.ImageUrl??DBNull.Value);update.Parameters.AddWithValue((object?)request.AppVersion??DBNull.Value);update.Parameters.AddWithValue(request.Pinned);update.Parameters.AddWithValue(newsId);if(await update.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();
        }
        await using(var audit=connection.CreateCommand())
        {
            audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,$2,$3)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(id is null?"dispatch.created":"dispatch.updated");audit.Parameters.AddWithValue($"news:{newsId} · {request.Category} · pinned:{request.Pinned} · {request.Title.Trim()}");await audit.ExecuteNonQueryAsync(ct);
        }
        await tx.CommitAsync(ct);return id is null?Results.Created($"/dispatch/{newsId}",new{id=newsId}):Results.NoContent();
    }
    private static bool SafeHttps(string? value)=>string.IsNullOrWhiteSpace(value)||(Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme=="https"&&string.IsNullOrEmpty(u.UserInfo));
    private static async Task<string> GetAcademyCatalogJsonAsync(NpgsqlDataSource db,CancellationToken ct)
    {
        await using(var command=db.CreateCommand("SELECT content::text FROM astatradon.academy_catalog WHERE singleton=true"))
            if(await command.ExecuteScalarAsync(ct) is string saved)return saved;
        var path=Path.Combine(AppContext.BaseDirectory,"Academy","courses.json");
        if(!File.Exists(path))throw new FileNotFoundException("Academy course catalog is not included in the server package.");
        var catalog=JsonNode.Parse(await File.ReadAllTextAsync(path,ct))?.AsArray()??throw new InvalidDataException("Academy catalog is invalid.");
        foreach(var item in catalog)
        {
            if(item is not JsonObject course||course["id"]?.GetValue<string>() is not string id)continue;
            if(!course.ContainsKey("correct")&&Courses.TryGetValue(id,out var definition))course["correct"]=definition.Answer;
        }
        return catalog.ToJsonString();
    }
    private static async Task<int?> GetAcademyAnswerAsync(NpgsqlDataSource db,string courseId,CancellationToken ct)
    {
        using var document=JsonDocument.Parse(await GetAcademyCatalogJsonAsync(db,ct));
        foreach(var course in document.RootElement.EnumerateArray())
            if(course.TryGetProperty("id",out var id)&&id.ValueKind==JsonValueKind.String&&id.GetString()==courseId&&course.TryGetProperty("correct",out var correct)&&correct.TryGetInt32(out var index))return index;
        return null;
    }
    private static bool ValidAcademyCatalog(string content,out int count)
    {
        count=0;
        if(string.IsNullOrWhiteSpace(content)||Encoding.UTF8.GetByteCount(content)>262144)return false;
        try
        {
            using var document=JsonDocument.Parse(content,new JsonDocumentOptions{MaxDepth=20});
            var root=document.RootElement;
            if(root.ValueKind!=JsonValueKind.Array||root.GetArrayLength() is <1 or >30)return false;
            var ids=new HashSet<string>(StringComparer.Ordinal);
            foreach(var course in root.EnumerateArray())
            {
                if(course.ValueKind!=JsonValueKind.Object||!ReadString(course,"id",2,48,out var id)||!System.Text.RegularExpressions.Regex.IsMatch(id,"^[a-z0-9][a-z0-9-]{1,47}$")||!ids.Add(id)||
                    !ReadString(course,"title",1,120,out _)||!ReadString(course,"level",1,60,out _)||!ReadString(course,"summary",1,800,out _)||
                    !course.TryGetProperty("sections",out var sections)||sections.ValueKind!=JsonValueKind.Array||sections.GetArrayLength() is <1 or >12||
                    !ReadString(course,"q",1,500,out _)||!course.TryGetProperty("a",out var answers)||answers.ValueKind!=JsonValueKind.Array||answers.GetArrayLength() is <2 or >8||
                    !course.TryGetProperty("correct",out var correct)||!correct.TryGetInt32(out var answerIndex)||answerIndex<0||answerIndex>=answers.GetArrayLength())return false;
                foreach(var section in sections.EnumerateArray())
                {
                    if(section.ValueKind!=JsonValueKind.Array||section.GetArrayLength()!=2||section[0].ValueKind!=JsonValueKind.String||section[0].GetString() is not string sectionTitle||sectionTitle.Length is <1 or >120||sectionTitle.Any(char.IsControl)||section[1].ValueKind!=JsonValueKind.Array||section[1].GetArrayLength() is <1 or >20)return false;
                    foreach(var line in section[1].EnumerateArray())if(line.ValueKind!=JsonValueKind.String||line.GetString() is not string lineText||lineText.Length is <1 or >1200||lineText.Any(char.IsControl))return false;
                }
                foreach(var answer in answers.EnumerateArray())if(answer.ValueKind!=JsonValueKind.String||answer.GetString() is not string answerText||answerText.Length is <1 or >300||answerText.Any(char.IsControl))return false;
                if(!ReadString(course,"title",1,120,out var title)||title.Any(char.IsControl)||!ReadString(course,"level",1,60,out var level)||level.Any(char.IsControl)||!ReadString(course,"summary",1,800,out var summary)||summary.Any(char.IsControl)||!ReadString(course,"q",1,500,out var question)||question.Any(char.IsControl))return false;
                if(course.TryGetProperty("achievement",out var achievement)&&achievement.ValueKind!=JsonValueKind.Null&&(achievement.ValueKind!=JsonValueKind.String||!AchievementProgression.Catalog.ContainsKey(achievement.GetString()??"")))return false;
                count++;
            }
            return Courses.Keys.All(ids.Contains);
        }
        catch(JsonException){return false;}
        catch(InvalidOperationException){return false;}

        static bool ReadString(JsonElement value,string key,int min,int max,out string text)
        {
            text="";return value.TryGetProperty(key,out var field)&&field.ValueKind==JsonValueKind.String&&(text=field.GetString()??"").Length>=min&&text.Length<=max;
        }
    }
    private static bool SafeGitHub(string? value)=>string.IsNullOrWhiteSpace(value)||(Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme=="https"&&u.Host.Equals("github.com",StringComparison.OrdinalIgnoreCase)&&string.IsNullOrEmpty(u.UserInfo)&&string.IsNullOrEmpty(u.Query)&&string.IsNullOrEmpty(u.Fragment)&&u.AbsolutePath.Split('/',StringSplitOptions.RemoveEmptyEntries).Length>=2);
    private static bool SafePublicLink(string? value)=>string.IsNullOrWhiteSpace(value)||(value.Length<=300&&Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme==Uri.UriSchemeHttps&&!string.IsNullOrWhiteSpace(u.Host)&&string.IsNullOrEmpty(u.UserInfo));
    private static bool ValidProfile(ProfileUpdateRequest p)=>ValidProfileVisibility(p.Visibility)&&OptionalLength(p.DisplayName,60)&&OptionalLength(p.About,500)&&OptionalLength(p.Specialization,100)&&OptionalLength(p.Experience,80)&&OptionalLength(p.GitHubUrl,300)&&SafeGitHub(p.GitHubUrl)&&
        (p.CustomLinks is null||(p.CustomLinks.Length<=5&&p.CustomLinks.Distinct(StringComparer.OrdinalIgnoreCase).Count()==p.CustomLinks.Length&&p.CustomLinks.All(SafePublicLink)))&&
        (p.FeaturedAchievements is null||(p.FeaturedAchievements.Length<=3&&p.FeaturedAchievements.Distinct(StringComparer.Ordinal).Count()==p.FeaturedAchievements.Length&&p.FeaturedAchievements.All(code=>code is not null&&AchievementProgression.Catalog.ContainsKey(code))))&&
        (p.Skills??[]).Length<=30&&(p.Languages??[]).Length<=30&&(p.OperatingSystems??[]).Length<=20&&(p.Interests??[]).Length<=30&&(p.Skills??[]).Concat(p.Languages??[]).Concat(p.OperatingSystems??[]).Concat(p.Interests??[]).All(s=>s is not null&&s.Length<=60&&!s.Any(char.IsControl))&&
        ValidImageData(p.AvatarData,512_000)&&ValidImageData(p.BannerData,1_400_000);
    private static bool ValidProfileVisibility(Dictionary<string,bool>? visibility)=>visibility is null||
        (visibility.Count<=ProfileVisibilityKeys.Count&&visibility.Keys.All(ProfileVisibilityKeys.Contains));
    private static bool ValidImageData(string? value,int max)
    {
        if (value is null) return true;
        var comma=value.IndexOf(',');if(value.Length>max||comma<0)return false;
        var header=value[..comma];var encoded=value[(comma+1)..];var bytes=new byte[(encoded.Length*3)/4];
        if(!Convert.TryFromBase64String(encoded,bytes,out var written))return false;
        var data=bytes.AsSpan(0,written);
        (int Width,int Height)? dimensions=null;
        if(header=="data:image/png;base64"&&TryPngDimensions(data,out var pngWidth,out var pngHeight))dimensions=(pngWidth,pngHeight);
        else if(header=="data:image/jpeg;base64"&&TryJpegDimensions(data,out var jpegWidth,out var jpegHeight))dimensions=(jpegWidth,jpegHeight);
        else if(header=="data:image/webp;base64"&&TryWebpDimensions(data,out var webpWidth,out var webpHeight))dimensions=(webpWidth,webpHeight);
        if(dimensions is not { Width: >0 and <=4096, Height: >0 and <=4096 } imageSize||(long)imageSize.Width*imageSize.Height>MaximumProfileImagePixels)return false;
        try
        {
            using var bitmap=SKBitmap.Decode(data.ToArray());
            return bitmap is not null&&bitmap.Width==imageSize.Width&&bitmap.Height==imageSize.Height;
        }
        catch(Exception ex) when(ex is ArgumentException or InvalidOperationException){return false;}
    }
    private static bool TryPngDimensions(ReadOnlySpan<byte> data,out int width,out int height)
    {
        width=height=0;
        if(data.Length<24||!data[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})||!data[8..12].SequenceEqual(new byte[]{0,0,0,13})||!data[12..16].SequenceEqual("IHDR"u8))return false;
        var w=System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(data[16..20]);var h=System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(data[20..24]);
        if(w>int.MaxValue||h>int.MaxValue)return false;width=(int)w;height=(int)h;return true;
    }
    private static bool TryJpegDimensions(ReadOnlySpan<byte> data,out int width,out int height)
    {
        width=height=0;if(data.Length<4||data[0]!=0xff||data[1]!=0xd8)return false;var i=2;
        while(i<data.Length)
        {
            while(i<data.Length&&data[i]!=0xff)i++;while(i<data.Length&&data[i]==0xff)i++;if(i>=data.Length)return false;
            var marker=data[i++];if(marker is 0xd8 or 0xd9||marker is >=0xd0 and <=0xd7||marker==0x01)continue;
            if(i+2>data.Length)return false;var length=(data[i]<<8)|data[i+1];if(length<2||length>data.Length-i)return false;
            if(marker is 0xc0 or 0xc1 or 0xc2 or 0xc3 or 0xc5 or 0xc6 or 0xc7 or 0xc9 or 0xca or 0xcb or 0xcd or 0xce or 0xcf)
            {if(length<7)return false;height=(data[i+3]<<8)|data[i+4];width=(data[i+5]<<8)|data[i+6];return true;}
            if(marker==0xda)return false;i+=length;
        }
        return false;
    }
    private static bool TryWebpDimensions(ReadOnlySpan<byte> data,out int width,out int height)
    {
        width=height=0;if(data.Length<30||!data[..4].SequenceEqual("RIFF"u8)||!data[8..12].SequenceEqual("WEBP"u8))return false;
        var chunk=data[12..16];
        if(chunk.SequenceEqual("VP8X"u8))
        {width=1+data[24]+(data[25]<<8)+(data[26]<<16);height=1+data[27]+(data[28]<<8)+(data[29]<<16);return true;}
        if(chunk.SequenceEqual("VP8L"u8)&&data.Length>=25&&data[20]==0x2f)
        {width=1+data[21]+((data[22]&0x3f)<<8);height=1+(data[22]>>6)+(data[23]<<2)+((data[24]&0x0f)<<10);return true;}
        if(chunk.SequenceEqual("VP8 "u8)&&data.Length>=30&&data[23]==0x9d&&data[24]==0x01&&data[25]==0x2a)
        {width=(data[26]|(data[27]<<8))&0x3fff;height=(data[28]|(data[29]<<8))&0x3fff;return true;}
        return false;
    }
    private static bool OptionalLength(string? value,int max)=>value is null||value.Length<=max;
    private static bool ValidRoadmap(RoadmapWriteRequest r)=>r.Title?.Trim().Length is >=3 and <=140&&r.Description?.Trim().Length is >=1 and <=2000&&RoadmapDisplayText.IsValidCategory(r.Category?.Trim())&&new[]{"Planned","In Development","Testing","Released"}.Contains(r.Status,StringComparer.Ordinal)&&new[]{"Low","Normal","High"}.Contains(r.Priority,StringComparer.Ordinal);
    private static bool ValidRelease(ReleaseWriteRequest r)=>r.Version?.Trim().Length is >=1 and <=40&&new[]{"Stable","Beta","Alpha","Experimental"}.Contains(r.Channel,StringComparer.Ordinal)&&r.Title?.Trim().Length is >=3 and <=140&&r.Notes?.Trim().Length is >=1 and <=8000&&SafeReleaseUrl(r.DownloadUrl)&&r.Sha256 is not null&&System.Text.RegularExpressions.Regex.IsMatch(r.Sha256,"^[A-Fa-f0-9]{64}$")&&r.SizeBytes is >0 and <=4294967296&&r.MinOs?.Trim().Length is >=1 and <=80;
    private static bool ValidIncident(StatusIncidentRequest r)=>new[]{"Website","Authentication","API","Community","Database","Email Service","Downloads","Platform"}.Contains(r.Component,StringComparer.Ordinal)&&new[]{"Operational","Degraded","Maintenance","Outage"}.Contains(r.Status,StringComparer.Ordinal)&&r.Title?.Trim().Length is >=3 and <=140&&r.Message?.Trim().Length is >=1 and <=2000&&(r.StartsAt is null||r.EndsAt is null||r.EndsAt>r.StartsAt);
    private static bool SafeReleaseUrl(string? value)=>ReleaseDownloadUrlPolicy.IsSafe(value);
    private static async Task Audit(NpgsqlDataSource db,Guid actor,string target,string action,string reason,CancellationToken ct){await using var cmd=db.CreateCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,$2,$3)");cmd.Parameters.AddWithValue(actor);cmd.Parameters.AddWithValue(action);cmd.Parameters.AddWithValue($"{target} · {reason}");await cmd.ExecuteNonQueryAsync(ct);}
    private static string? Clean(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim();
    private static string Reason(string? reason)=>string.IsNullOrWhiteSpace(reason)?"Community policy enforcement":reason.Trim()[..Math.Min(500,reason.Trim().Length)];
    private static bool IsOwner(Guid accountId,string role,Guid? ownerAccountId)=>ownerAccountId==accountId&&role=="Owner";
    private static string EffectiveRole(Guid accountId,string role,Guid? ownerAccountId)=>role=="Owner"&&!IsOwner(accountId,role,ownerAccountId)?"Member":role;
    private static Task<bool> HasPermission(NpgsqlDataSource db,Guid accountId,string role,Guid? ownerAccountId,PlatformPermission permission,CancellationToken ct)=>
        RolePermissions.HasAsync(db,EffectiveRole(accountId,role,ownerAccountId),permission,IsOwner(accountId,role,ownerAccountId),ct);
    private static async Task AddSupportNotificationAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,Guid recipient,long ticket,string eventKey,string summary,CancellationToken ct)
    {
        await using var cmd=connection.CreateCommand();cmd.Transaction=transaction;cmd.CommandText="INSERT INTO astatradon.support_notifications(account,ticket,event_key,summary) VALUES($1,$2,$3,$4) ON CONFLICT(account,event_key) DO NOTHING";
        cmd.Parameters.AddWithValue(recipient);cmd.Parameters.AddWithValue(ticket);cmd.Parameters.AddWithValue(eventKey);cmd.Parameters.AddWithValue(summary);await cmd.ExecuteNonQueryAsync(ct);
    }
    private static async Task NotifySupportStaffAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,long ticket,Guid sender,string eventKey,string summary,CancellationToken ct)
    {
        await using var cmd=connection.CreateCommand();cmd.Transaction=transaction;cmd.CommandText="INSERT INTO astatradon.support_notifications(account,ticket,event_key,summary) SELECT a.id,$1,$2,$3 FROM astatradon.accounts a JOIN astatradon.platform_roles r ON r.role_key=a.role WHERE 'ManageSupport'=ANY(r.permissions) AND a.confirmed AND a.deleted_at IS NULL AND a.id<>$4 ON CONFLICT(account,event_key) DO NOTHING";
        cmd.Parameters.AddWithValue(ticket);cmd.Parameters.AddWithValue(eventKey);cmd.Parameters.AddWithValue(summary);cmd.Parameters.AddWithValue(sender);await cmd.ExecuteNonQueryAsync(ct);
    }
    private static byte[] Digest(string token)=>SHA256.HashData(Encoding.UTF8.GetBytes(token));
    private sealed record CommunityRoleFilter(string[] Roles, string[] ProfessionalStatuses);

    private static async Task<CommunityRoleFilter?> ResolveCommunityRoleFilterAsync(NpgsqlDataSource db, string? filter, CancellationToken ct)
    {
        if (filter is null or "all") return new([], []);
        var fixedFilter = filter switch
        {
            "Owner" => new CommunityRoleFilter(["Owner"], []),
            "Admin" => new CommunityRoleFilter(["Admin"], []),
            "Moderator" => new CommunityRoleFilter(["Moderator"], []),
            "AdminModerator" => new CommunityRoleFilter(["Admin", "Moderator"], []),
            "AdminGroup" => new CommunityRoleFilter(["Owner", "Admin", "Moderator"], []),
            "Analyst" => new CommunityRoleFilter([], ["Analyst"]),
            "Member" => new CommunityRoleFilter(["Member"], []),
            _ => null
        };
        if (fixedFilter is not null) return fixedFilter;
        if (filter.StartsWith("status:", StringComparison.Ordinal))
        {
            var statusKey = filter[7..];
            if (!System.Text.RegularExpressions.Regex.IsMatch(statusKey, "^[A-Za-z][A-Za-z0-9_]{1,39}$")) return null;
            await using var statusCommand = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.professional_statuses WHERE status_key=$1)");
            statusCommand.Parameters.AddWithValue(statusKey);
            return await statusCommand.ExecuteScalarAsync(ct) is true ? new([], [statusKey]) : null;
        }
        if (!filter.StartsWith("role:", StringComparison.Ordinal)) return null;
        var roleKey = filter[5..];
        if (!System.Text.RegularExpressions.Regex.IsMatch(roleKey, "^[A-Za-z][A-Za-z0-9_]{1,39}$")) return null;
        await using var command = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.platform_roles WHERE role_key=$1)");
        command.Parameters.AddWithValue(roleKey);
        return await command.ExecuteScalarAsync(ct) is true ? new([roleKey], []) : null;
    }

    private static async Task<(Guid Id,string Name,string Role)?> Actor(NpgsqlDataSource db,HttpContext ctx,CancellationToken ct)
    {
        var header=ctx.Request.Headers.Authorization.ToString();if(!header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||header.Length!=50)return null;
        await using var cmd=db.CreateCommand("SELECT a.id,a.name,a.role FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))");cmd.Parameters.AddWithValue(Digest(header[7..]));await using var rd=await cmd.ExecuteReaderAsync(ct);return await rd.ReadAsync(ct)?(rd.GetGuid(0),rd.GetString(1),rd.GetString(2)):null;
    }
    private static async Task<(Guid Id,string Name,string Role)?> LockedActor(NpgsqlConnection connection,NpgsqlTransaction transaction,HttpContext ctx,CancellationToken ct)
    {
        var header=ctx.Request.Headers.Authorization.ToString();if(!header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||header.Length!=50)return null;
        await using var cmd=new NpgsqlCommand("SELECT a.id,a.name,a.role FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now())) FOR UPDATE OF a",connection,transaction);
        cmd.Parameters.AddWithValue(Digest(header[7..]));await using var reader=await cmd.ExecuteReaderAsync(ct);return await reader.ReadAsync(ct)?(reader.GetGuid(0),reader.GetString(1),reader.GetString(2)):null;
    }
    private static async Task<bool> CanRead(NpgsqlDataSource db,string channel,Guid accountId,string role,CancellationToken ct)
    {
        var rank=await ChannelRankAsync(db,accountId,role,ct);
        await using var cmd=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_channels c WHERE c.slug=$1 AND array_position($2::text[],c.access_role) IS NOT NULL AND (NOT c.is_closed OR EXISTS(SELECT 1 FROM astatradon.chat_channel_members m WHERE m.channel=c.slug AND m.account=$3)))");
        cmd.Parameters.AddWithValue(channel);cmd.Parameters.AddWithValue(await ChannelAccessRolesAsync(db,rank,ct));cmd.Parameters.AddWithValue(accountId);
        return (bool)(await cmd.ExecuteScalarAsync(ct)??false);
    }
    private static async Task<bool> CanRead(NpgsqlConnection connection,NpgsqlTransaction transaction,string channel,Guid accountId,string[] readableRoles,CancellationToken ct)
    {
        await using var command=new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_channels c WHERE c.slug=$1 AND array_position($2::text[],c.access_role) IS NOT NULL AND (NOT c.is_closed OR EXISTS(SELECT 1 FROM astatradon.chat_channel_members m WHERE m.channel=c.slug AND m.account=$3)))",connection,transaction);
        command.Parameters.AddWithValue(channel);command.Parameters.AddWithValue(readableRoles);command.Parameters.AddWithValue(accountId);
        return await command.ExecuteScalarAsync(ct) is true;
    }
    private static async Task<int> ChannelRankAsync(NpgsqlDataSource db,Guid accountId,string role,CancellationToken ct)
    {
        var rank=await ChannelRolePriorityAsync(db,role,ct);
        await using var status=db.CreateCommand("SELECT professional_status FROM astatradon.accounts WHERE id=$1");
        status.Parameters.AddWithValue(accountId);
        if(await status.ExecuteScalarAsync(ct) is string professionalStatus && professionalStatus=="Analyst")
            rank=Math.Max(rank,300);
        return rank;
    }
    private static async Task<int> ChannelRolePriorityAsync(NpgsqlDataSource db,string role,CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(role))return 0;
        await using var command=db.CreateCommand("SELECT priority FROM astatradon.platform_roles WHERE role_key=$1");
        command.Parameters.AddWithValue(role);
        return await command.ExecuteScalarAsync(ct) is int priority?priority:0;
    }
    private static async Task<string[]> ChannelAccessRolesAsync(NpgsqlDataSource db,int rank,CancellationToken ct)
    {
        await using var command=db.CreateCommand("SELECT role_key FROM astatradon.platform_roles WHERE role_key<>'Analyst' AND priority<=$1 ORDER BY priority,role_key");
        command.Parameters.AddWithValue(rank);
        await using var reader=await command.ExecuteReaderAsync(ct);
        var roles=new List<string>();
        while(await reader.ReadAsync(ct))roles.Add(reader.GetString(0));
        await reader.CloseAsync();
        if(rank>=300)roles.Add("Analyst");
        return roles.ToArray();
    }
    private static async Task<bool> AreValidChannelPostRolesAsync(NpgsqlDataSource db,string[] roles,CancellationToken ct)
    {
        if(roles.Length>100||roles.Any(string.IsNullOrWhiteSpace)||roles.Contains("Owner",StringComparer.Ordinal))return false;
        var distinct=roles.Distinct(StringComparer.Ordinal).ToArray();
        if(distinct.Length!=roles.Length)return false;
        await using var command=db.CreateCommand("SELECT count(*) FROM (SELECT role_key AS key FROM astatradon.platform_roles UNION SELECT status_key AS key FROM astatradon.professional_statuses) AS entries WHERE key=ANY($1)");
        command.Parameters.AddWithValue(distinct);
        return await command.ExecuteScalarAsync(ct) is long count&&count==distinct.Length;
    }
    private static async Task<string> ReadProfessionalStatusAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,Guid accountId,CancellationToken ct)
    {
        await using var command=new NpgsqlCommand("SELECT professional_status FROM astatradon.accounts WHERE id=$1 FOR SHARE",connection,transaction);
        command.Parameters.AddWithValue(accountId);
        return await command.ExecuteScalarAsync(ct) as string??string.Empty;
    }
    private static async Task<bool> IsProfessionalStatusAsync(NpgsqlDataSource db,Guid accountId,string statusKey,CancellationToken ct)
    {
        await using var command=db.CreateCommand("SELECT professional_status=$2 FROM astatradon.accounts WHERE id=$1");
        command.Parameters.AddWithValue(accountId);command.Parameters.AddWithValue(statusKey);
        return await command.ExecuteScalarAsync(ct) is true;
    }
}
internal sealed record MessageRequest(string? Body,long? ReplyTo=null);
internal sealed record DirectDialogRequest(long RecipientAstatId);
internal sealed record DirectMessageRequest(string? Body);
internal sealed record PinRequest(bool Pinned);
internal sealed record MessageReactionRequest(string Emoji);
internal sealed record ReportRequest(string? Reason);
internal sealed record NewsRequest(string? Title,string? Summary,string? Body,string Category,string? ImageUrl,string? AppVersion,bool Pinned=false,string? ReauthPassword=null,string? ReauthTotpCode=null);
internal sealed record AdminReauthenticationRequest(string? ReauthPassword,string? ReauthTotpCode);
internal sealed record ChannelPolicyRequest(string? PostMode,string[]? AllowedRoles,bool? IsClosed=null);
internal sealed record ProfileUpdateRequest(string? DisplayName,string? About,string? Specialization,string[]? Skills,string[]? Languages,string[]? OperatingSystems,string[]? Interests,string? GitHubUrl,string? Experience,string? AvatarData,Dictionary<string,bool>? Visibility,string? BannerData=null,string[]? FeaturedAchievements=null,string[]? CustomLinks=null);
internal sealed record SupportTicketRequest(string Category,string? Subject,string? Body,string? Priority=null);
internal sealed record SupportRatingRequest(int Rating);
internal sealed record SupportMessageRequest(string? Body);
internal sealed record SupportAttachmentRequest(string? FileName,string? ContentBase64);
internal sealed record SupportTicketStatusRequest(string Status,string Priority,Guid? Assignee=null,bool ClearAssignee=false);
internal sealed record AcademyCompletionRequest(string? CourseId,int AnswerIndex);
internal sealed record AcademyCatalogWriteRequest(JsonElement Courses);
internal sealed record CtfSubmissionRequest(string? ChallengeId,string? Answer);
internal sealed record ManualAchievementRequest(string? Code,string? Reason);
internal sealed record ForumTopicRequest(string Category,string? Title,string? Body,string[]? Tags=null);
internal sealed record ForumVoteRequest(bool? Helpful);
internal sealed record ForumPostRequest(string? Body);
internal sealed record ForumSubscriptionRequest(bool Subscribed);
internal sealed record ForumBookmarkRequest(bool Bookmarked);
internal sealed record ForumReactionRequest(string Emoji);
internal sealed record ForumReportRequest(string? Reason);
internal sealed record ForumModerationRequest(bool Pinned,bool Locked,bool Deleted,string? Reason);
internal sealed record ForumResolveRequest(string? Reason);
internal sealed record ChatReportResolveRequest(string? Reason);
internal sealed record RoadmapWriteRequest(string? Title,string? Description,string? Category,string Status,string Priority);
internal sealed record ReleaseWriteRequest(string? Version,string Channel,string? Title,string? Notes,string? DownloadUrl,string? Sha256,long SizeBytes,string? MinOs);
internal sealed record StatusIncidentRequest(string Component,string Status,string? Title,string? Message,DateTimeOffset? StartsAt,DateTimeOffset? EndsAt);
internal sealed record StatusIncidentResolveRequest(string? Reason);
