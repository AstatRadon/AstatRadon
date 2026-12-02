using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using SkiaSharp;
using System.Text.Json.Nodes;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace AstatRadon.Server;

internal static class CommunityEndpoints
{
    private static readonly string[] NewsCategories = ["Platform Update", "Security Advisory", "Announcement", "New Tools", "Maintenance", "Research"];
    private static readonly string[] Roles = ["Owner", "Admin", "Moderator", "SupportAgent", "Analyst", "Member", "Guest"];
    private static readonly string[] ForumCategories = ["General", "OSINT Research", "Red Team", "Blue Team", "Digital Forensics", "Programming", "Tool Requests", "Bug Reports", "Showcase"];
    private static readonly string[] LegacyForumCategories = ["Research", "Questions", "Tools", "Security", "Community"];
    private static readonly IReadOnlyDictionary<string,(int Answer,string? Achievement)> Courses = new Dictionary<string,(int,string?)>(StringComparer.Ordinal)
    {
        ["osint-fundamentals"]=(1,"investigator"), ["ethical-hacking"]=(1,"ethical_hacker"), ["digital-forensics"]=(1,"forensics_analyst"),
        ["network-security"]=(0,"network_hunter"), ["web-security"]=(1,"cyber_defender"),
        ["linux-fundamentals"]=(1,"linux_operator"), ["programming"]=(1,"code_master"), ["ctf-challenges"]=(1,"ctf_student"),
        ["digital-privacy"]=(1,"digital_ghost")
    };
    private static readonly IReadOnlyDictionary<string,(string Answer,string Difficulty,int Xp)> CtfChallenges = new Dictionary<string,(string,string,int)>(StringComparer.Ordinal)
    {
        ["lab-auth-source"]=("198.51.100.23","Easy",100),
        ["lab-evidence-sha256"]=("7C14DC8C50F0ECD91F49F037DFBF50101FAB322866029A3D4E49E3A655E6BA3B","Medium",250),
        ["lab-auth-pattern"]=("password-spray","Hard",500)
    };
    private static readonly DateTimeOffset CurrentSeasonStart = new(2026, 12, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset CurrentSeasonEnd = new(2027, 2, 1, 0, 0, 0, TimeSpan.Zero);

    private static async Task<Dictionary<(AchievementMetric Metric, string? Filter), long>?> ReadAchievementMetricsAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, Guid account, CancellationToken ct)
    {
        var metrics = new Dictionary<(AchievementMetric, string?), long>();
        await using (var command = new NpgsqlCommand("SELECT floor(EXTRACT(EPOCH FROM (now()-created_at))/86400)::bigint,xp FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            await using var reader = await command.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return null;
            metrics[(AchievementMetric.AccountAgeDays, null)] = reader.GetInt64(0);
            metrics[(AchievementMetric.TotalXp, null)] = reader.GetInt64(1);
        }
        await using (var command = new NpgsqlCommand("SELECT count(*) FROM astatradon.academy_completions WHERE account=$1", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            metrics[(AchievementMetric.AcademyCourseCount, null)] = (long)(await command.ExecuteScalarAsync(ct) ?? 0L);
        }
        await using (var command = new NpgsqlCommand("SELECT course FROM astatradon.academy_completions WHERE account=$1", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct)) metrics[(AchievementMetric.AcademyCourse, reader.GetString(0))] = 1;
        }
        await using (var command = new NpgsqlCommand("SELECT challenge,difficulty FROM astatradon.academy_ctf_completions WHERE account=$1", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            await using var reader = await command.ExecuteReaderAsync(ct);
            var total = 0L;
            var difficultyCounts = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            while (await reader.ReadAsync(ct))
            {
                total++;
                metrics[(AchievementMetric.CtfChallenge, reader.GetString(0))] = 1;
                var difficulty = reader.GetString(1);
                difficultyCounts[difficulty] = difficultyCounts.GetValueOrDefault(difficulty) + 1;
            }
            metrics[(AchievementMetric.CtfCount, null)] = total;
            foreach (var item in difficultyCounts) metrics[(AchievementMetric.CtfDifficulty, item.Key)] = item.Value;
        }
        await using (var command = new NpgsqlCommand("SELECT t.category,count(v.account) FILTER (WHERE v.helpful AND v.account<>$1),count(DISTINCT t.id) FILTER (WHERE v.helpful AND v.account<>$1) FROM astatradon.forum_topics t LEFT JOIN astatradon.forum_votes v ON v.topic=t.id WHERE t.author=$1 AND t.deleted_at IS NULL GROUP BY t.category", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            await using var reader = await command.ExecuteReaderAsync(ct);
            var total = 0L;
            var categories = 0L;
            while (await reader.ReadAsync(ct))
            {
                var votes = reader.GetInt64(1);
                var topics = reader.GetInt64(2);
                total += votes;
                if (topics > 0) categories++;
                metrics[(AchievementMetric.HelpfulTopicsByCategory, reader.GetString(0))] = topics;
            }
            metrics[(AchievementMetric.HelpfulVotesReceived, null)] = total;
            metrics[(AchievementMetric.MultiTopicHelper, null)] = categories;
        }
        await using (var command = new NpgsqlCommand("SELECT CASE WHEN display_name IS NOT NULL AND btrim(display_name)<>'' THEN 1 ELSE 0 END + CASE WHEN about IS NOT NULL AND btrim(about)<>'' THEN 1 ELSE 0 END + CASE WHEN specialization IS NOT NULL AND btrim(specialization)<>'' THEN 1 ELSE 0 END + CASE WHEN skills<>'[]'::jsonb THEN 1 ELSE 0 END + CASE WHEN languages<>'[]'::jsonb THEN 1 ELSE 0 END + CASE WHEN operating_systems<>'[]'::jsonb THEN 1 ELSE 0 END + CASE WHEN interests<>'[]'::jsonb THEN 1 ELSE 0 END + CASE WHEN github_url IS NOT NULL AND btrim(github_url)<>'' THEN 1 ELSE 0 END + CASE WHEN experience IS NOT NULL AND btrim(experience)<>'' THEN 1 ELSE 0 END + CASE WHEN avatar_data IS NOT NULL THEN 1 ELSE 0 END + CASE WHEN banner_data IS NOT NULL THEN 1 ELSE 0 END FROM astatradon.profiles WHERE account=$1", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            metrics[(AchievementMetric.ProfileFields, null)] = Convert.ToInt64(await command.ExecuteScalarAsync(ct) ?? 0);
        }
        await using (var command = new NpgsqlCommand("SELECT COALESCE(sum(amount),0) FROM astatradon.xp_events WHERE account=$1 AND created_at >= $2 AND created_at < $3", connection, transaction))
        {
            command.Parameters.AddWithValue(account);
            command.Parameters.AddWithValue(CurrentSeasonStart);
            command.Parameters.AddWithValue(CurrentSeasonEnd);
            metrics[(AchievementMetric.SeasonalXp, null)] = (long)(await command.ExecuteScalarAsync(ct) ?? 0L);
        }
        metrics[(AchievementMetric.FieldReady, null)] =
            metrics.GetValueOrDefault((AchievementMetric.AcademyCourseCount, null)) >= 9 &&
            metrics.GetValueOrDefault((AchievementMetric.CtfCount, null)) >= 3 ? 1 : 0;
        return metrics;
    }
    public static void Map(WebApplication app, NpgsqlDataSource? db, Guid? ownerAccountId)
    {
        app.MapGet("/achievements/catalog", () => Results.Ok(AchievementDefinitions.All.Select((item,index) => new
        {
            code = item.Hidden ? $"hidden_{index + 1}" : item.Code,
            title = item.Hidden ? "Скрытое достижение" : item.Title,
            description = item.Hidden ? "Условие пока не раскрывается." : item.Description,
            category = item.Category,
            rarity = item.Rarity,
            icon = item.Hidden ? "hidden" : item.Icon,
            criteria = item.Hidden ? null : item.Criteria,
            hidden = item.Hidden,
            limited = item.Limited,
            scope = "ServerVerified",
            availableFrom = item.AvailableFrom,
            availableUntil = item.AvailableUntil
        }).ToArray()));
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
            if (!IsOwner(actor.Value.Id, EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId), ownerAccountId)) return Results.StatusCode(403);
            ctx.Response.Headers.CacheControl="no-store";
            ctx.Response.Headers["X-Content-Type-Options"]="nosniff";
            return Results.Content(await GetAcademyCatalogJsonAsync(db, ct), "application/json; charset=utf-8");
        });
        app.MapPut("/account/admin/academy/catalog", async (HttpContext ctx, AcademyCatalogWriteRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct);
            if (actor is null) return Results.Unauthorized();
            if (!IsOwner(actor.Value.Id, EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId), ownerAccountId)) return Results.StatusCode(403);
            var content = request.Courses.ValueKind == JsonValueKind.Array ? request.Courses.GetRawText() : "";
            if (!ValidAcademyCatalog(content, out var count)) return Results.BadRequest(new { message = "Каталог не прошёл проверку структуры, размеров или тестовых ответов." });
            await using var connection = await db.OpenConnectionAsync(ct);
            await using var tx = await connection.BeginTransactionAsync(ct);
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
        app.MapGet("/forum/topics", async (HttpContext ctx,string? q,string? category,int? limit,CancellationToken ct) =>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(category is not null&&!ForumCategories.Concat(LegacyForumCategories).Contains(category,StringComparer.Ordinal))return Results.BadRequest();
            var query=string.IsNullOrWhiteSpace(q)?null:q.Trim();if(query?.Length>100)return Results.BadRequest();var take=Math.Clamp(limit??30,1,50);
            await using var cmd=db.CreateCommand("""
                SELECT t.id,t.category,t.title,t.body,t.pinned,t.locked,t.created_at,t.updated_at,a.name,a.public_id,a.role,
                (SELECT count(*) FROM astatradon.forum_posts p WHERE p.topic=t.id AND p.deleted_at IS NULL),
                EXISTS(SELECT 1 FROM astatradon.forum_subscriptions fs WHERE fs.topic=t.id AND fs.account=$1),t.author=$1,t.tags,
                (SELECT count(*)::int FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.helpful),
                (SELECT count(*)::int FROM astatradon.forum_votes v WHERE v.topic=t.id AND NOT v.helpful),
                (SELECT v.helpful FROM astatradon.forum_votes v WHERE v.topic=t.id AND v.account=$1 LIMIT 1)
                FROM astatradon.forum_topics t JOIN astatradon.accounts a ON a.id=t.author
                WHERE t.deleted_at IS NULL AND ($2::text IS NULL OR t.category=$2) AND ($3::text IS NULL OR t.title ILIKE '%'||$3||'%' OR t.body ILIKE '%'||$3||'%')
                ORDER BY t.pinned DESC,t.updated_at DESC LIMIT $4
                """);
            cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue((object?)category??DBNull.Value);cmd.Parameters.AddWithValue((object?)query??DBNull.Value);cmd.Parameters.AddWithValue(take);
            await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),category=rd.GetString(1),title=rd.GetString(2),body=rd.GetString(3),pinned=rd.GetBoolean(4),locked=rd.GetBoolean(5),createdAt=rd.GetDateTime(6),updatedAt=rd.GetDateTime(7),author=rd.GetString(8),astatId=rd.GetInt64(9),role=rd.GetString(10),replies=rd.GetInt64(11),subscribed=rd.GetBoolean(12),own=rd.GetBoolean(13),tags=rd.GetFieldValue<string[]>(14),helpful=rd.GetInt32(15),notHelpful=rd.GetInt32(16),myVote=rd.IsDBNull(17)?(bool?)null:rd.GetBoolean(17)});return Results.Ok(rows);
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
        app.MapPost("/forum/topics/{id:long}/reports",async(HttpContext ctx,long id,ForumReportRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();await using var cmd=db.CreateCommand("INSERT INTO astatradon.forum_reports(reporter,topic,reason) SELECT $1,id,$3 FROM astatradon.forum_topics WHERE id=$2 AND deleted_at IS NULL RETURNING id");cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Reason!.Trim());var report=await cmd.ExecuteScalarAsync(ct);return report is null?Results.NotFound():Results.Accepted(value:new{id=Convert.ToInt64(report)});
        });
        app.MapGet("/account/admin/forum/reports",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(403);
            await using var cmd=db.CreateCommand("SELECT r.id,r.topic,t.title,r.reason,r.created_at,a.name,a.public_id FROM astatradon.forum_reports r JOIN astatradon.forum_topics t ON t.id=r.topic JOIN astatradon.accounts a ON a.id=r.reporter WHERE r.resolved_at IS NULL ORDER BY r.created_at LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),topicId=rd.GetInt64(1),title=rd.GetString(2),reason=rd.GetString(3),createdAt=rd.GetDateTime(4),reporter=rd.GetString(5),reporterAstatId=rd.GetInt64(6)});return Results.Ok(rows);
        });
        app.MapPut("/account/admin/forum/reports/{id:long}",async(HttpContext ctx,long id,ForumResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(403);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);await using var cmd=connection.CreateCommand();cmd.CommandText="UPDATE astatradon.forum_reports SET resolved_by=$2,resolved_at=now() WHERE id=$1 AND resolved_at IS NULL";cmd.Transaction=tx;cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();await using var audit=connection.CreateCommand();audit.CommandText="INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'forum.report_resolved',$2)";audit.Transaction=tx;audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"report:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPut("/account/admin/forum/topics/{id:long}",async(HttpContext ctx,long id,ForumModerationRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(403);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);await using var cmd=connection.CreateCommand();cmd.CommandText="UPDATE astatradon.forum_topics SET pinned=$2,locked=$3,deleted_at=CASE WHEN $4 THEN now() ELSE deleted_at END,updated_at=now() WHERE id=$1 AND deleted_at IS NULL";cmd.Transaction=tx;cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Pinned);cmd.Parameters.AddWithValue(request.Locked);cmd.Parameters.AddWithValue(request.Deleted);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();await using var audit=connection.CreateCommand();audit.CommandText="INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,'forum.moderate',$2)";audit.Transaction=tx;audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"topic:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.NoContent();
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
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);if(!ValidRoadmap(request))return Results.BadRequest();await using var cmd=db.CreateCommand("INSERT INTO astatradon.roadmap_items(title,description,category,status,priority,updated_by) VALUES($1,$2,$3,$4,$5,$6) RETURNING id");cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Description!.Trim());cmd.Parameters.AddWithValue(request.Category!.Trim());cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue(actor.Value.Id);var id=(long)(await cmd.ExecuteScalarAsync(ct))!;await Audit(db,actor.Value.Id,$"roadmap:{id}","roadmap.created",request.Title.Trim(),ct);return Results.Created($"/roadmap/items/{id}",new{id});
        });
        app.MapPut("/account/admin/roadmap/{id:long}",async(HttpContext ctx,long id,RoadmapWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);if(!ValidRoadmap(request))return Results.BadRequest();await using var cmd=db.CreateCommand("UPDATE astatradon.roadmap_items SET title=$2,description=$3,category=$4,status=$5,priority=$6,updated_by=$7,updated_at=now() WHERE id=$1 AND deleted_at IS NULL");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Description!.Trim());cmd.Parameters.AddWithValue(request.Category!.Trim());cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();await Audit(db,actor.Value.Id,$"roadmap:{id}","roadmap.updated",request.Title.Trim(),ct);return Results.NoContent();
        });
        app.MapDelete("/account/admin/roadmap/{id:long}",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);await using var cmd=db.CreateCommand("UPDATE astatradon.roadmap_items SET deleted_at=now(),updated_by=$2 WHERE id=$1 AND deleted_at IS NULL RETURNING title");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);var title=(string?)await cmd.ExecuteScalarAsync(ct);if(title is null)return Results.NotFound();await Audit(db,actor.Value.Id,$"roadmap:{id}","roadmap.deleted",title,ct);return Results.NoContent();
        });
        app.MapPost("/account/admin/releases",async(HttpContext ctx,ReleaseWriteRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);if(!ValidRelease(request))return Results.BadRequest();await using var cmd=db.CreateCommand("INSERT INTO astatradon.releases(version,channel,title,notes,download_url,sha256,size_bytes,min_os,published_at,created_by) VALUES($1,$2,$3,$4,$5,$6,$7,$8,now(),$9) RETURNING id");cmd.Parameters.AddWithValue(request.Version!.Trim());cmd.Parameters.AddWithValue(request.Channel);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Notes!.Trim());cmd.Parameters.AddWithValue(request.DownloadUrl!.Trim());cmd.Parameters.AddWithValue(request.Sha256!.ToUpperInvariant());cmd.Parameters.AddWithValue(request.SizeBytes);cmd.Parameters.AddWithValue(request.MinOs!.Trim());cmd.Parameters.AddWithValue(actor.Value.Id);var id=(long)(await cmd.ExecuteScalarAsync(ct))!;await Audit(db,actor.Value.Id,$"release:{id}","release.published",request.Version.Trim(),ct);return Results.Created($"/releases/{id}",new{id});
        });
        app.MapDelete("/account/admin/releases/{id:long}",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);await using var cmd=db.CreateCommand("UPDATE astatradon.releases SET withdrawn_at=now() WHERE id=$1 AND withdrawn_at IS NULL RETURNING version");cmd.Parameters.AddWithValue(id);var version=(string?)await cmd.ExecuteScalarAsync(ct);if(version is null)return Results.NotFound();await Audit(db,actor.Value.Id,$"release:{id}","release.withdrawn",version,ct);return Results.NoContent();
        });
        app.MapGet("/status/incidents",async(CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);await using var cmd=db.CreateCommand("SELECT id,component,status,title,message,starts_at,ends_at,created_at,resolved_at FROM astatradon.status_incidents ORDER BY starts_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),component=rd.GetString(1),status=rd.GetString(2),title=rd.GetString(3),message=rd.GetString(4),startsAt=rd.GetDateTime(5),endsAt=rd.IsDBNull(6)?(DateTime?)null:rd.GetDateTime(6),createdAt=rd.GetDateTime(7),resolvedAt=rd.IsDBNull(8)?(DateTime?)null:rd.GetDateTime(8)});return Results.Ok(rows);
        });
        app.MapPost("/account/admin/status/incidents",async(HttpContext ctx,StatusIncidentRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);if(!ValidIncident(request))return Results.BadRequest();var starts=request.StartsAt??DateTimeOffset.UtcNow;
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.status_incidents(component,status,title,message,starts_at,ends_at,created_by) VALUES($1,$2,$3,$4,$5,$6,$7) RETURNING id");cmd.Parameters.AddWithValue(request.Component);cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Title!.Trim());cmd.Parameters.AddWithValue(request.Message!.Trim());cmd.Parameters.AddWithValue(starts);cmd.Parameters.AddWithValue((object?)request.EndsAt??DBNull.Value);cmd.Parameters.AddWithValue(actor.Value.Id);var id=(long)(await cmd.ExecuteScalarAsync(ct))!;await Audit(db,actor.Value.Id,$"incident:{id}","status.incident_created",request.Title.Trim(),ct);return Results.Created($"/status/incidents/{id}",new{id});
        });
        app.MapPut("/account/admin/status/incidents/{id:long}/resolve",async(HttpContext ctx,long id,StatusIncidentResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId))return Results.StatusCode(403);if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();await using var cmd=db.CreateCommand("UPDATE astatradon.status_incidents SET resolved_by=$2,resolved_at=now() WHERE id=$1 AND resolved_at IS NULL");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);if(await cmd.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();await Audit(db,actor.Value.Id,$"incident:{id}","status.incident_resolved",request.Reason!.Trim(),ct);return Results.NoContent();
        });
        app.MapGet("/community/channels", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            await using var cmd = db.CreateCommand("SELECT slug,title,post_mode FROM astatradon.chat_channels WHERE " +
                "array_position($1::text[],access_role) IS NOT NULL OR $2='Owner' ORDER BY created_at");
            cmd.Parameters.AddWithValue(Roles.Where(r => Rank(r) <= Rank(actorRole)).ToArray());
            cmd.Parameters.AddWithValue(actorRole);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { slug=rd.GetString(0), title=rd.GetString(1), postMode=rd.GetString(2) });
            return Results.Ok(rows);
        });
        app.MapGet("/community/channels/{channel}/messages", async (HttpContext ctx, string channel, long? before, string? roleFilter, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            if (!await CanRead(db, channel, actorRole, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd = db.CreateCommand("""
                SELECT m.id,m.reply_to,m.body,m.created_at,m.edited_at,m.pinned,a.name,a.public_id,a.role,
                       (m.author=$3) AS own,CASE WHEN p.visibility->>'avatar'='true' THEN p.avatar_data ELSE NULL END
                FROM astatradon.chat_messages m JOIN astatradon.accounts a ON a.id=m.author
                LEFT JOIN astatradon.profiles p ON p.account=a.id
                WHERE m.channel=$1 AND m.deleted_at IS NULL AND ($2::bigint IS NULL OR m.id<$2)
                  AND (cardinality($4::text[])=0 OR a.role=ANY($4::text[]))
                ORDER BY m.created_at DESC,m.id DESC LIMIT 100
                """);
            var roleFilterRoles=roleFilter switch { null or "all"=>Array.Empty<string>(),"Owner"=>new[]{"Owner"},"Admin"=>new[]{"Admin"},"Moderator"=>new[]{"Moderator"},"AdminModerator"=>new[]{"Admin","Moderator"},"AdminGroup"=>new[]{"Owner","Admin","Moderator"},"Analyst"=>new[]{"Analyst"},"Member"=>new[]{"Member"},_=>null };
            if(roleFilterRoles is null)return Results.BadRequest();
            cmd.Parameters.AddWithValue(channel); cmd.Parameters.AddWithValue((object?)before ?? DBNull.Value); cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(roleFilterRoles);
            await using var rd=await cmd.ExecuteReaderAsync(ct); var rows=new List<object>();
            while(await rd.ReadAsync(ct)) rows.Add(new { id=rd.GetInt64(0), replyTo=rd.IsDBNull(1)?(long?)null:rd.GetInt64(1), body=rd.GetString(2),
                createdAt=rd.GetDateTime(3), editedAt=rd.IsDBNull(4)?(DateTime?)null:rd.GetDateTime(4), pinned=rd.GetBoolean(5), author=rd.GetString(6),
                astatId=rd.GetInt64(7), role=rd.GetString(8), own=rd.GetBoolean(9),avatar=rd.IsDBNull(10)?null:rd.GetString(10) });
            return Results.Ok(rows);
        });
        app.MapGet("/community/channels/{channel}/events", async (HttpContext ctx, string channel, CommunityEventBroker events, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var actorRole = EffectiveRole(actor.Value.Id, actor.Value.Role, ownerAccountId);
            if (!await CanRead(db, channel, actorRole, ct)) return Results.StatusCode(StatusCodes.Status403Forbidden);

            ctx.Response.StatusCode = StatusCodes.Status200OK;
            ctx.Response.ContentType = "text/event-stream; charset=utf-8";
            ctx.Response.Headers.CacheControl = "no-store";
            ctx.Response.Headers.XContentTypeOptions = "nosniff";
            ctx.Response.Headers["X-Accel-Buffering"] = "no";
            using var subscription = events.Subscribe(channel);
            async Task<bool> SessionCanStillReadAsync()
            {
                var currentActor = await Actor(db, ctx, ct);
                return currentActor is not null && await CanRead(db, channel, EffectiveRole(currentActor.Value.Id, currentActor.Value.Role, ownerAccountId), ct);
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
                    if (!await SessionCanStillReadAsync()) break;
                    await ctx.Response.WriteAsync($"event: message\ndata: {messageId}\n\n", ct);
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                {
                    if (!await SessionCanStillReadAsync()) break;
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
            if(!await CanRead(db,channel,actorRole,ct))return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.Body is null || request.Body.Trim().Length is <1 or >4000 || request.Body.Any(c=>char.IsControl(c)&&c is not '\n' and not '\r' and not '\t')) return Results.BadRequest();
            await using (var mute=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.moderation_state WHERE account=$1 AND muted_until>now())"))
            { mute.Parameters.AddWithValue(actor.Value.Id); if((bool)(await mute.ExecuteScalarAsync(ct)??false))return Results.StatusCode(423); }
            await using var connection=await db.OpenConnectionAsync(ct);
            await using var transaction=await connection.BeginTransactionAsync(ct);
            string mode; string[] allowed;
            await using(var access=new NpgsqlCommand("SELECT post_mode,allowed_roles FROM astatradon.chat_channels WHERE slug=$1 FOR UPDATE",connection,transaction))
            { access.Parameters.AddWithValue(channel); await using var rd=await access.ExecuteReaderAsync(ct); if(!await rd.ReadAsync(ct))return Results.NotFound(); mode=rd.GetString(0);allowed=rd.GetFieldValue<string[]>(1); }
            var canPost=actorRole=="Owner" || mode switch { "Everyone"=>Rank(actorRole)>=Rank("Member"), "Admin"=>Rank(actorRole)>=Rank("Admin"),
                "Moderator"=>Rank(actorRole)>=Rank("Moderator"), "Selected"=>allowed.Contains(actorRole,StringComparer.Ordinal), _=>false };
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
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_messages SET body=$1,edited_at=now() WHERE id=$2 AND author=$3 AND deleted_at IS NULL RETURNING channel");
            cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);
            var channel=(string?)await cmd.ExecuteScalarAsync(ct);if(channel is null)return Results.StatusCode(StatusCodes.Status403Forbidden);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapDelete("/community/messages/{id:long}", async (HttpContext ctx,long id,string? reason,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            Guid author;string channel;
            await using(var read=new NpgsqlCommand("SELECT author,channel FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL FOR UPDATE",connection,tx))
            {read.Parameters.AddWithValue(id);await using var rd=await read.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();author=rd.GetGuid(0);channel=rd.GetString(1);}
            if(author!=actor.Value.Id&&Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using(var del=new NpgsqlCommand("UPDATE astatradon.chat_messages SET deleted_at=now(),body='[удалено]' WHERE id=$1",connection,tx)){del.Parameters.AddWithValue(id);await del.ExecuteNonQueryAsync(ct);}
            if(author!=actor.Value.Id){await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'chat_message_deleted',$3)",connection,tx);audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(author);audit.Parameters.AddWithValue(Reason(reason));await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapPost("/community/messages/{id:long}/pin", async(HttpContext ctx,long id,PinRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_messages SET pinned=$1 WHERE id=$2 AND deleted_at IS NULL RETURNING channel");cmd.Parameters.AddWithValue(request.Pinned);cmd.Parameters.AddWithValue(id);
            var channel=(string?)await cmd.ExecuteScalarAsync(ct);if(channel is null)return Results.NotFound();app.Services.GetRequiredService<CommunityEventBroker>().Publish(channel,id);return Results.NoContent();
        });
        app.MapPost("/community/messages/{id:long}/reports", async(HttpContext ctx,long id,ReportRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Reason is null||request.Reason.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.chat_reports(message,reporter,reason) SELECT $1,$2,$3 WHERE EXISTS(SELECT 1 FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL) ON CONFLICT(message,reporter) DO NOTHING");
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Reason.Trim());
            return await cmd.ExecuteNonQueryAsync(ct)==1?Results.Accepted():Results.NotFound();
        });
        app.MapGet("/community/search",async(HttpContext ctx,string q,string? channel,string? roleFilter,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(q.Trim().Length is <2 or >100)return Results.BadRequest();
            var authorRoles=roleFilter switch { null or "all"=>Array.Empty<string>(),"Owner"=>new[]{"Owner"},"Admin"=>new[]{"Admin"},"Moderator"=>new[]{"Moderator"},"AdminModerator"=>new[]{"Admin","Moderator"},"AdminGroup"=>new[]{"Owner","Admin","Moderator"},"Analyst"=>new[]{"Analyst"},"Member"=>new[]{"Member"},_=>null };
            if(authorRoles is null)return Results.BadRequest();
            await using var cmd=db.CreateCommand("SELECT m.id,m.reply_to,m.body,m.created_at,m.edited_at,m.pinned,a.name,a.public_id,a.role,(m.author=$5) AS own,CASE WHEN p.visibility->>'avatar'='true' THEN p.avatar_data ELSE NULL END FROM astatradon.chat_messages m JOIN astatradon.accounts a ON a.id=m.author JOIN astatradon.chat_channels c ON c.slug=m.channel LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE m.deleted_at IS NULL AND m.body ILIKE '%'||$1||'%' AND ($2::text IS NULL OR m.channel=$2) AND array_position($3::text[],c.access_role) IS NOT NULL AND (cardinality($4::text[])=0 OR a.role=ANY($4::text[])) ORDER BY m.pinned DESC,m.created_at DESC LIMIT 50");
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);
            cmd.Parameters.AddWithValue(q.Trim());cmd.Parameters.AddWithValue((object?)channel??DBNull.Value);cmd.Parameters.AddWithValue(Roles.Where(r=>Rank(r)<=Rank(actorRole)).ToArray());cmd.Parameters.AddWithValue(authorRoles);cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd=await cmd.ExecuteReaderAsync(ct);var list=new List<object>();while(await rd.ReadAsync(ct))list.Add(new{id=rd.GetInt64(0),replyTo=rd.IsDBNull(1)?(long?)null:rd.GetInt64(1),body=rd.GetString(2),createdAt=rd.GetDateTime(3),editedAt=rd.IsDBNull(4)?(DateTime?)null:rd.GetDateTime(4),pinned=rd.GetBoolean(5),author=rd.GetString(6),astatId=rd.GetInt64(7),role=rd.GetString(8),own=rd.GetBoolean(9),avatar=rd.IsDBNull(10)?null:rd.GetString(10)});return Results.Ok(list);
        });
        app.MapPut("/account/profile",async(HttpContext ctx,ProfileUpdateRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(!ValidProfile(request))return Results.BadRequest(new{message="Некорректные поля профиля."});
            await using var cmd=db.CreateCommand("""
                INSERT INTO astatradon.profiles(account,display_name,about,specialization,skills,languages,operating_systems,interests,github_url,experience,avatar_data,banner_data,visibility,updated_at)
                VALUES($1,$2,$3,$4,$5::jsonb,$6::jsonb,$7::jsonb,$8::jsonb,$9,$10,$11,$12,$13::jsonb,now())
                ON CONFLICT(account) DO UPDATE SET display_name=excluded.display_name,about=excluded.about,specialization=excluded.specialization,
                skills=excluded.skills,languages=excluded.languages,operating_systems=excluded.operating_systems,interests=excluded.interests,
                github_url=excluded.github_url,experience=excluded.experience,avatar_data=excluded.avatar_data,banner_data=excluded.banner_data,visibility=excluded.visibility,updated_at=now()
                """);
            cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue((object?)Clean(request.DisplayName)??DBNull.Value);cmd.Parameters.AddWithValue((object?)Clean(request.About)??DBNull.Value);
            cmd.Parameters.AddWithValue((object?)Clean(request.Specialization)??DBNull.Value);cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Skills??[]));cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Languages??[]));
            cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.OperatingSystems??[]));cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Interests??[]));cmd.Parameters.AddWithValue((object?)request.GitHubUrl??DBNull.Value);
            cmd.Parameters.AddWithValue((object?)Clean(request.Experience)??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.AvatarData??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.BannerData??DBNull.Value);cmd.Parameters.AddWithValue(JsonSerializer.Serialize(request.Visibility??new Dictionary<string,bool>()));
            await cmd.ExecuteNonQueryAsync(ct);return Results.NoContent();
        });
        app.MapGet("/profiles/{username}",async(string username,HttpContext ctx,CancellationToken ct)=>
        {
            ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers.XContentTypeOptions="nosniff";
            if(db is null)return Results.StatusCode(503);
            await using var cmd=db.CreateCommand("""
                SELECT a.name,a.public_id,a.role,a.created_at,p.display_name,p.about,p.specialization,p.skills,p.languages,p.operating_systems,p.interests,p.github_url,p.experience,p.avatar_data,p.visibility,p.banner_data,a.xp,
                       COALESCE((SELECT jsonb_agg(jsonb_build_object('code',b.code,'earnedAt',b.earned_at) ORDER BY b.earned_at) FROM astatradon.achievements b WHERE b.account=a.id),'[]'::jsonb),a.id
                FROM astatradon.accounts a LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE lower(a.name)=lower($1) AND a.confirmed AND a.deleted_at IS NULL
                """);cmd.Parameters.AddWithValue(username);await using var rd=await cmd.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();
            using var visibility=JsonDocument.Parse(rd.IsDBNull(14)?"{}":rd.GetString(14));bool show(string key)=>visibility.RootElement.TryGetProperty(key,out var v)&&v.ValueKind==JsonValueKind.True;
            string? optional(int index,string key)=>show(key)&&!rd.IsDBNull(index)?rd.GetString(index):null;
            JsonElement? json(int index,string key)=>show(key)&&!rd.IsDBNull(index)?JsonDocument.Parse(rd.GetString(index)).RootElement.Clone():null;
            var createdAt=rd.GetDateTime(3);var profileId=rd.GetGuid(18);var achievements=new List<(string Code,DateTimeOffset EarnedAt)>();
            if(show("achievements")&&!rd.IsDBNull(17))
            {
                using var badges=JsonDocument.Parse(rd.GetString(17));
                foreach(var badge in badges.RootElement.EnumerateArray())if(badge.TryGetProperty("code",out var code)&&code.GetString() is string key&&badge.TryGetProperty("earnedAt",out var earned))achievements.Add((key,earned.GetDateTimeOffset()));
                if(ownerAccountId==profileId&&rd.GetString(2)=="Owner")achievements.Add(("founder",new DateTimeOffset(createdAt.ToUniversalTime())));
                if(createdAt<=DateTime.UtcNow.AddDays(-365))achievements.Add(("astat_veteran",new DateTimeOffset(createdAt.ToUniversalTime()).AddDays(365)));
            }
            var publicAchievements=achievements.Where(b=>AchievementDefinitions.ByCode.ContainsKey(b.Code)).GroupBy(b=>b.Code,StringComparer.Ordinal).Select(g=>g.First()).OrderBy(b=>b.EarnedAt).Select(g=>{var definition=AchievementDefinitions.ByCode[g.Code];return new{code=g.Code,title=definition.Title,description=definition.Description,category=definition.Category,icon=definition.Icon,rarity=definition.Rarity,earnedAt=g.EarnedAt};}).ToArray();
            var publicXp=show("achievements")?rd.GetInt64(16):(long?)null;var publicLevel=publicXp is long value?1+(int)(value/100):(int?)null;
            var publicName=rd.GetString(0);var astatId=rd.GetInt64(1);var role=rd.GetString(2);var displayName=rd.IsDBNull(4)?null:rd.GetString(4);
            var about=optional(5,"about");var specialization=optional(6,"specialization");var skills=json(7,"skills");var languages=json(8,"languages");var systems=json(9,"operatingSystems");var interests=json(10,"interests");var github=optional(11,"github");var experience=optional(12,"experience");var avatar=show("avatar")&&!rd.IsDBNull(13)?rd.GetString(13):null;var banner=show("banner")&&!rd.IsDBNull(15)?rd.GetString(15):null;
            var publicVisibility=visibility.RootElement.Clone();await rd.DisposeAsync();
            object? activity=null;
            if(show("activity"))
            {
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
            return Results.Ok(new {username=publicName,astatId,role,createdAt,displayName,about,specialization,skills,languages,operatingSystems=systems,interests,github,experience,avatarData=avatar,visibility=publicVisibility,bannerData=banner,xp=publicXp,level=publicLevel,rank=publicLevel is int level?RankForLevel(level):null,achievements=show("achievements")?publicAchievements:null,activity});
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
        app.MapPost("/account/admin/news",async(HttpContext ctx,NewsRequest request,CancellationToken ct)=>await SaveNews(db,ownerAccountId,ctx,request,null,ct));
        app.MapPut("/account/admin/news/{id:long}",async(HttpContext ctx,long id,NewsRequest request,CancellationToken ct)=>await SaveNews(db,ownerAccountId,ctx,request,id,ct));
        app.MapDelete("/account/admin/news/{id:long}",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var remove=connection.CreateCommand()){remove.Transaction=tx;remove.CommandText="UPDATE astatradon.news SET deleted_at=now(),updated_at=now() WHERE id=$1 AND deleted_at IS NULL";remove.Parameters.AddWithValue(id);if(await remove.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();}
            await using(var audit=connection.CreateCommand()){audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'dispatch.deleted',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"news:{id}");await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPut("/account/admin/community/channels/{slug}",async(HttpContext ctx,string slug,ChannelPolicyRequest request,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(actor.Value.Role)<Rank("Admin"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            var allowed=request.AllowedRoles??[];if(request.PostMode is not("Everyone" or "Admin" or "Moderator" or "Selected")||allowed.Any(r=>!Roles.Contains(r))||allowed.Contains("Owner"))return Results.BadRequest();
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_channels SET post_mode=$1,allowed_roles=$2 WHERE slug=$3");cmd.Parameters.AddWithValue(request.PostMode);cmd.Parameters.AddWithValue(allowed);cmd.Parameters.AddWithValue(slug);if(await cmd.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();
            await using var audit=db.CreateCommand("INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_channel_policy_changed',$2)");audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"{slug}: {request.PostMode}");await audit.ExecuteNonQueryAsync(ct);return Results.NoContent();});
        app.MapGet("/account/admin/community/reports",async(HttpContext ctx,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd=db.CreateCommand("SELECT r.id,r.message,r.reason,r.created_at,a.name,a.public_id,m.channel,m.body FROM astatradon.chat_reports r JOIN astatradon.accounts a ON a.id=r.reporter JOIN astatradon.chat_messages m ON m.id=r.message WHERE r.resolved_at IS NULL ORDER BY r.created_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),messageId=rd.GetInt64(1),reason=rd.GetString(2),createdAt=rd.GetDateTime(3),reporter=rd.GetString(4),reporterAstatId=rd.GetInt64(5),channel=rd.GetString(6),body=rd.GetString(7)});return Results.Ok(rows);});
        app.MapPut("/account/admin/community/reports/{id:long}",async(HttpContext ctx,long id,ChatReportResolveRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.Reason?.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using(var resolve=connection.CreateCommand())
            {resolve.Transaction=tx;resolve.CommandText="UPDATE astatradon.chat_reports SET resolved_by=$2,resolved_at=now(),resolution=$3 WHERE id=$1 AND resolved_at IS NULL";resolve.Parameters.AddWithValue(id);resolve.Parameters.AddWithValue(actor.Value.Id);resolve.Parameters.AddWithValue(request.Reason!.Trim());if(await resolve.ExecuteNonQueryAsync(ct)==0)return Results.NotFound();}
            await using(var audit=connection.CreateCommand())
            {audit.Transaction=tx;audit.CommandText="INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_report.resolved',$2)";audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"report:{id} · {request.Reason!.Trim()}");await audit.ExecuteNonQueryAsync(ct);}
            await tx.CommitAsync(ct);return Results.NoContent();
        });

        app.MapGet("/account/notifications",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var cmd=db.CreateCommand("SELECT n.id,n.ticket,n.summary,n.created_at,t.subject FROM astatradon.support_notifications n JOIN astatradon.support_tickets t ON t.id=n.ticket WHERE n.account=$1 AND n.read_at IS NULL ORDER BY n.created_at DESC LIMIT 50");cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),ticketId=rd.GetInt64(1),summary=rd.GetString(2),createdAt=rd.GetDateTime(3),subject=rd.GetString(4)});return Results.Ok(rows);
        });
        app.MapPut("/account/notifications/{id:long}/read",async(HttpContext ctx,long id,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();await using var cmd=db.CreateCommand("UPDATE astatradon.support_notifications SET read_at=now() WHERE id=$1 AND account=$2 AND read_at IS NULL");cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);return await cmd.ExecuteNonQueryAsync(ct)>0?Results.NoContent():Results.NotFound();
        });
        app.MapGet("/support/tickets", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var staff = actor.Value.Role == "SupportAgent" || Rank(actor.Value.Role) >= Rank("Moderator");
            await using var cmd = db.CreateCommand("""
                SELECT t.id,t.category,t.subject,t.status,t.priority,t.created_at,t.updated_at,a.name,a.public_id,t.assignee,assignee.name,
                       (SELECT count(*) FROM astatradon.support_messages m WHERE m.ticket=t.id)
                FROM astatradon.support_tickets t JOIN astatradon.accounts a ON a.id=t.owner LEFT JOIN astatradon.accounts assignee ON assignee.id=t.assignee
                WHERE ($1 OR t.owner=$2) ORDER BY t.updated_at DESC LIMIT 200
                """);
            cmd.Parameters.AddWithValue(staff); cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { id=rd.GetInt64(0), category=rd.GetString(1), subject=rd.GetString(2), status=rd.GetString(3), priority=rd.GetString(4), createdAt=rd.GetDateTime(5), updatedAt=rd.GetDateTime(6), owner=rd.GetString(7), ownerAstatId=rd.GetInt64(8), assigneeId=staff&&!rd.IsDBNull(9)?rd.GetGuid(9):(Guid?)null, assignee=staff&&!rd.IsDBNull(10)?rd.GetString(10):null, messages=rd.GetInt64(11) });
            return Results.Ok(rows);
        });
        app.MapGet("/account/admin/support/assignees",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(403);
            await using var command=db.CreateCommand("SELECT id,name,public_id,role FROM astatradon.accounts WHERE confirmed AND deleted_at IS NULL AND role IN ('Owner','Admin','Moderator') ORDER BY CASE role WHEN 'Owner' THEN 0 WHEN 'Admin' THEN 1 ELSE 2 END,name LIMIT 100");
            await using var reader=await command.ExecuteReaderAsync(ct);var users=new List<object>();while(await reader.ReadAsync(ct))users.Add(new{id=reader.GetGuid(0),username=reader.GetString(1),astatId=reader.GetInt64(2),role=reader.GetString(3)});return Results.Ok(users);
        });
        app.MapPost("/support/tickets", async (HttpContext ctx, SupportTicketRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            string[] categories = ["Technical","Account","Security","Suggestion","Report","Appeal"];
            if (request.Subject is null || request.Subject.Trim().Length is <3 or >140 || request.Body is null || request.Body.Trim().Length is <1 or >8000 || !categories.Contains(request.Category)) return Results.BadRequest();
            await using var connection = await db.OpenConnectionAsync(ct); await using var tx = await connection.BeginTransactionAsync(ct);
            long id;
            await using (var create = new NpgsqlCommand("INSERT INTO astatradon.support_tickets(owner,category,subject) VALUES($1,$2,$3) RETURNING id", connection, tx))
            { create.Parameters.AddWithValue(actor.Value.Id); create.Parameters.AddWithValue(request.Category); create.Parameters.AddWithValue(request.Subject.Trim()); id = (long)(await create.ExecuteScalarAsync(ct))!; }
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
            check.Parameters.AddWithValue(id); check.Parameters.AddWithValue(actor.Value.Id); check.Parameters.AddWithValue(Rank(actor.Value.Role) >= Rank("Moderator"));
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
            var effectiveRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var staff=effectiveRole=="SupportAgent"||Rank(effectiveRole)>=Rank("Moderator");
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
            var digest=SHA256.HashData(content);var effectiveRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);var staff=effectiveRole=="SupportAgent"||Rank(effectiveRole)>=Rank("Moderator");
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
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();var staff=actor.Value.Role=="SupportAgent"||Rank(actor.Value.Role)>=Rank("Moderator");
            await using var cmd=db.CreateCommand("SELECT x.file_name,x.sha256,x.content FROM astatradon.support_attachments x JOIN astatradon.support_messages m ON m.id=x.message JOIN astatradon.support_tickets t ON t.id=m.ticket WHERE t.id=$1 AND x.id=$2 AND (t.owner=$3 OR $4)");
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(attachmentId);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(staff);
            await using var rd=await cmd.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();var fileName=rd.GetString(0);var hash=Convert.ToHexString((byte[])rd[1]);var content=(byte[])rd[2];
            ctx.Response.Headers.XContentTypeOptions="nosniff";ctx.Response.Headers.CacheControl="no-store";ctx.Response.Headers["X-Content-SHA256"]=hash;
            return Results.File(content,"application/octet-stream",fileName,enableRangeProcessing:false);
        });
        app.MapPut("/account/admin/support/tickets/{id:long}", async (HttpContext ctx,long id,SupportTicketStatusRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            string[] statuses=["Open","In Progress","Waiting for User","Resolved","Closed"];
            string[] priorities=["Low","Normal","High","Urgent"];
            if(!statuses.Contains(request.Status)||!priorities.Contains(request.Priority)||(request.ClearAssignee&&request.Assignee is not null))return Results.BadRequest();
            if(request.Assignee is Guid assigneeId)
            {
                await using var assigneeCheck=db.CreateCommand("SELECT role FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL");assigneeCheck.Parameters.AddWithValue(assigneeId);
                var assignedRole=(string?)await assigneeCheck.ExecuteScalarAsync(ct);
                if(assignedRole is null||Rank(assignedRole)<Rank("Moderator"))return Results.BadRequest();
            }
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);Guid ownerId;Guid? previousAssignee;string previousStatus;string subject;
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
            await using var account=db.CreateCommand("SELECT name,public_id,created_at,xp FROM astatradon.accounts WHERE id=$1 AND deleted_at IS NULL");account.Parameters.AddWithValue(target);await using var rd=await account.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();var name=rd.GetString(0);var astatId=rd.GetInt64(1);var created=rd.GetDateTime(2);var xp=rd.GetInt64(3);await rd.CloseAsync();var completions=new List<object>();await using(var courses=db.CreateCommand("SELECT course,score,completed_at FROM astatradon.academy_completions WHERE account=$1 ORDER BY completed_at DESC")){courses.Parameters.AddWithValue(target);await using var cr=await courses.ExecuteReaderAsync(ct);while(await cr.ReadAsync(ct))completions.Add(new{courseId=cr.GetString(0),score=cr.GetInt32(1),completedAt=cr.GetDateTime(2)});}var badges=new List<object>();await using(var awards=db.CreateCommand("SELECT code,reason,earned_at FROM astatradon.achievements WHERE account=$1 ORDER BY earned_at DESC")){awards.Parameters.AddWithValue(target);await using var ar=await awards.ExecuteReaderAsync(ct);while(await ar.ReadAsync(ct))badges.Add(new{code=ar.GetString(0),reason=ar.GetString(1),earnedAt=ar.GetDateTime(2)});}var level=LevelForXp(xp);return Results.Ok(new{userName=name,astatId,createdAt=created,xp,level,rank=RankForLevel(level),completions,achievements=badges});
        });
        app.MapGet("/account/progression", async (HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            long xp;DateTimeOffset joined;
            await using(var account=db.CreateCommand("SELECT xp,created_at FROM astatradon.accounts WHERE id=$1"))
            {account.Parameters.AddWithValue(actor.Value.Id);await using var rd=await account.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.Unauthorized();xp=rd.GetInt64(0);joined=rd.GetFieldValue<DateTimeOffset>(1);}
            var awards=new Dictionary<string,DateTimeOffset>(StringComparer.Ordinal);
            await using(var cmd=db.CreateCommand("SELECT code,earned_at FROM astatradon.achievements WHERE account=$1"))
            {cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))awards[rd.GetString(0)]=rd.GetFieldValue<DateTimeOffset>(1);}
            if(ownerAccountId==actor.Value.Id&&actor.Value.Role=="Owner")awards.TryAdd("founder",joined);
            if(joined<=DateTimeOffset.UtcNow.AddDays(-365))awards.TryAdd("astat_veteran",joined.AddDays(365));
            var badges=awards.Where(x=>AchievementDefinitions.ByCode.ContainsKey(x.Key)).Select(x=>{var definition=AchievementDefinitions.ByCode[x.Key];return new{code=x.Key,title=definition.Title,description=definition.Description,category=definition.Category,icon=definition.Icon,rarity=definition.Rarity,earnedAt=x.Value};}).OrderBy(x=>x.earnedAt).ToArray();
            var completions=new List<object>();
            await using(var cmd=db.CreateCommand("SELECT course,score,completed_at FROM astatradon.academy_completions WHERE account=$1 ORDER BY completed_at"))
            {cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))completions.Add(new{courseId=rd.GetString(0),score=rd.GetInt32(1),completedAt=rd.GetFieldValue<DateTimeOffset>(2)});}
            var ctfCompletions=new List<string>();await using(var cmd=db.CreateCommand("SELECT challenge FROM astatradon.academy_ctf_completions WHERE account=$1 ORDER BY completed_at")){cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))ctfCompletions.Add(rd.GetString(0));}
            var level=LevelForXp(xp);return Results.Ok(new{xp,level,rank=RankForLevel(level),xpToNextLevel=100-(xp%100),achievements=badges,completions,ctfCompletions});
        });
        app.MapGet("/account/achievements/progress", async (HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var metrics=await ReadAchievementMetricsAsync(connection,tx,actor.Value.Id,ct);if(metrics is null)return Results.NotFound();
            var earned=new Dictionary<string,DateTimeOffset>(StringComparer.Ordinal);
            await using(var cmd=new NpgsqlCommand("SELECT code,earned_at FROM astatradon.achievements WHERE account=$1",connection,tx))
            {cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))earned[rd.GetString(0)]=rd.GetFieldValue<DateTimeOffset>(1);}
            var isOwner=IsOwner(actor.Value.Id,EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId),ownerAccountId);
            DateTimeOffset? founderEarnedAt=null;
            if(isOwner){await using var joined=new NpgsqlCommand("SELECT created_at FROM astatradon.accounts WHERE id=$1",connection,tx);joined.Parameters.AddWithValue(actor.Value.Id);await using var joinedReader=await joined.ExecuteReaderAsync(ct);if(await joinedReader.ReadAsync(ct))founderEarnedAt=joinedReader.GetFieldValue<DateTimeOffset>(0);}
            var now=DateTimeOffset.UtcNow;
            var rows=AchievementDefinitions.All.Select((definition,index)=>
            {
                var founderAward=definition.Code=="founder"&&isOwner;
                var hasEarned=founderAward||earned.TryGetValue(definition.Code,out _);
                var hidden=definition.Hidden&&!hasEarned;
                var value=definition.Metric is AchievementMetric metric?metrics.GetValueOrDefault((metric,definition.Filter)):0;
                DateTimeOffset? earnedAt=earned.TryGetValue(definition.Code,out var earnedDate)?earnedDate:founderAward?founderEarnedAt:null;
                var available=(definition.AvailableFrom is null||now>=definition.AvailableFrom)&&(definition.AvailableUntil is null||now<definition.AvailableUntil);
                return new{code=definition.Hidden?$"hidden_{index+1}":definition.Code,title=hidden?"Скрытое достижение":definition.Title,description=hidden?"Условие пока не раскрывается.":definition.Description,category=definition.Category,rarity=definition.Rarity,icon=hidden?"hidden":definition.Icon,criteria=hidden?null:definition.Criteria,scope="ServerVerified",manual=definition.Manual,hidden=definition.Hidden,limited=definition.Limited,available,earned=hasEarned,earnedAt,progress=hidden||definition.Manual?null:(long?)Math.Min(value,definition.Target),target=hidden||definition.Manual?null:(long?)definition.Target,percent=hidden||definition.Manual||definition.Target<=0?null:(int?)Math.Clamp(value*100/definition.Target,0,100)};
            }).ToArray();
            await tx.CommitAsync(ct);return Results.Ok(rows);
        });
        app.MapPost("/account/achievements/evaluate", async (HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            var metrics=await ReadAchievementMetricsAsync(connection,tx,actor.Value.Id,ct);if(metrics is null)return Results.NotFound();
            var now=DateTimeOffset.UtcNow;var awarded=new List<string>();
            foreach(var definition in AchievementDefinitions.All.Where(x=>!x.Manual&&x.Metric is not null&&x.Target>0))
            {
                if(definition.AvailableFrom is not null&&now<definition.AvailableFrom||definition.AvailableUntil is not null&&now>=definition.AvailableUntil)continue;
                if(metrics.GetValueOrDefault((definition.Metric!.Value,definition.Filter))<definition.Target)continue;
                await using var cmd=new NpgsqlCommand("INSERT INTO astatradon.achievements(account,code,reason) VALUES($1,$2,$3) ON CONFLICT(account,code) DO NOTHING RETURNING code",connection,tx);
                cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(definition.Code);cmd.Parameters.AddWithValue("Verified criteria: "+definition.Code);
                if(await cmd.ExecuteScalarAsync(ct) is string code)awarded.Add(code);
            }
            await tx.CommitAsync(ct);return Results.Ok(new{awarded,checkedAt=now});
        });
        app.MapGet("/account/progression/history",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();var events=new List<object>();
            await using var cmd=db.CreateCommand("SELECT source,amount,created_at FROM astatradon.xp_events WHERE account=$1 ORDER BY created_at DESC,id DESC LIMIT 100");cmd.Parameters.AddWithValue(actor.Value.Id);await using var rd=await cmd.ExecuteReaderAsync(ct);while(await rd.ReadAsync(ct))events.Add(new{source=rd.GetString(0),xp=rd.GetInt32(1),createdAt=rd.GetFieldValue<DateTimeOffset>(2)});return Results.Ok(events);
        });
        app.MapGet("/rank/leaderboard",async(HttpContext ctx,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();var rows=new List<object>();
            await using var cmd=db.CreateCommand("SELECT a.name,a.public_id,a.xp FROM astatradon.accounts a LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE a.confirmed AND a.deleted_at IS NULL AND COALESCE((p.visibility->>'achievements')::boolean,true) ORDER BY a.xp DESC,a.created_at ASC LIMIT 25");await using var rd=await cmd.ExecuteReaderAsync(ct);var place=0;while(await rd.ReadAsync(ct)){var xp=rd.GetInt64(2);var level=LevelForXp(xp);rows.Add(new{place=++place,username=rd.GetString(0),astatId=rd.GetInt64(1),xp,level,rank=RankForLevel(level)});}return Results.Ok(rows);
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
            var level=LevelForXp(xp);await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=false,xpAdded=challenge.Xp,difficulty=challenge.Difficulty,xp,level,rank=RankForLevel(level),xpToNextLevel=100-(xp%100)});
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
            var level=LevelForXp(xp);await tx.CommitAsync(ct);return Results.Ok(new{alreadyCompleted=false,xpAdded=75,lessonXp=25,quizXp=50,xp,level,rank=RankForLevel(level),xpToNextLevel=100-(xp%100),newAchievements=awardCodes});
        });
        app.MapPost("/account/admin/achievements/{target:guid}",async(HttpContext ctx,Guid target,ManualAchievementRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);
            if(request.Code is null||!AchievementDefinitions.ByCode.TryGetValue(request.Code,out var manualAchievement)||!manualAchievement.Manual||request.Code=="founder"||request.Reason is null||request.Reason.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);
            await using var award=new NpgsqlCommand("INSERT INTO astatradon.achievements(account,code,actor,reason) SELECT $1,$2,$3,$4 WHERE EXISTS(SELECT 1 FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL) ON CONFLICT DO NOTHING RETURNING code",connection,tx);
            award.Parameters.AddWithValue(target);award.Parameters.AddWithValue(request.Code);award.Parameters.AddWithValue(actor.Value.Id);award.Parameters.AddWithValue(request.Reason.Trim());
            if(await award.ExecuteScalarAsync(ct) is null)return Results.NotFound();
            await using var audit=new NpgsqlCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,$2,'achievement_awarded',$3)",connection,tx);
            audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue(target);audit.Parameters.AddWithValue(request.Code+": "+request.Reason.Trim());await audit.ExecuteNonQueryAsync(ct);await tx.CommitAsync(ct);return Results.Created($"/account/progression",new{target,code=request.Code});
        });
    }

    private static async Task<IResult> SaveNews(NpgsqlDataSource? db,Guid? ownerAccountId,HttpContext ctx,NewsRequest request,long? id,CancellationToken ct)
    {
        if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);
        if(request.Title is null||request.Title.Trim().Length is <1 or >180||request.Summary is null||request.Summary.Trim().Length is <1 or >500||request.Body is null||request.Body.Trim().Length is <1 or >20000||!NewsCategories.Contains(request.Category)||!SafeHttps(request.ImageUrl)||request.AppVersion?.Length>40)return Results.BadRequest();
        await using var connection=await db.OpenConnectionAsync(ct);await using var tx=await connection.BeginTransactionAsync(ct);long newsId;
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
                if(course.TryGetProperty("achievement",out var achievement)&&achievement.ValueKind!=JsonValueKind.Null&&(achievement.ValueKind!=JsonValueKind.String||!AchievementDefinitions.ByCode.ContainsKey(achievement.GetString()??"")))return false;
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
    private static bool ValidProfile(ProfileUpdateRequest p)=>OptionalLength(p.DisplayName,60)&&OptionalLength(p.About,500)&&OptionalLength(p.Specialization,100)&&OptionalLength(p.Experience,80)&&OptionalLength(p.GitHubUrl,300)&&SafeGitHub(p.GitHubUrl)&&
        (p.Skills??[]).Length<=30&&(p.Languages??[]).Length<=30&&(p.OperatingSystems??[]).Length<=20&&(p.Interests??[]).Length<=30&&(p.Skills??[]).Concat(p.Languages??[]).Concat(p.OperatingSystems??[]).Concat(p.Interests??[]).All(s=>s is not null&&s.Length<=60&&!s.Any(char.IsControl))&&
        ValidImageData(p.AvatarData,512_000)&&ValidImageData(p.BannerData,1_400_000);
    private static bool ValidImageData(string? value,int max)
    {
        if (value is null) return true;
        var comma=value.IndexOf(',');if(value.Length>max||comma<0)return false;
        var header=value[..comma];var encoded=value[(comma+1)..];var bytes=new byte[(encoded.Length*3)/4];
        if(!Convert.TryFromBase64String(encoded,bytes,out var written))return false;
        var data=bytes.AsSpan(0,written);
        var matchesMime=header switch
        {
            "data:image/png;base64"=>data.Length>=8&&data[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),
            "data:image/jpeg;base64"=>data.Length>=3&&data[0]==255&&data[1]==216&&data[2]==255,
            "data:image/webp;base64"=>data.Length>=12&&data[..4].SequenceEqual("RIFF"u8)&&data[8..12].SequenceEqual("WEBP"u8),
            _=>false
        };
        if(!matchesMime)return false;

        try
        {
            var info=SKBitmap.DecodeBounds(data);
            if(info.Width is <1 or >4096||info.Height is <1 or >4096||(long)info.Width*info.Height>16_777_216)return false;
            using var bitmap=SKBitmap.Decode(data);
            return bitmap is not null&&bitmap.Width==info.Width&&bitmap.Height==info.Height;
        }
        catch(ArgumentException){return false;}
        catch(InvalidOperationException){return false;}
    }
    private static bool OptionalLength(string? value,int max)=>value is null||value.Length<=max;
    private static bool ValidRoadmap(RoadmapWriteRequest r)=>r.Title?.Trim().Length is >=3 and <=140&&r.Description?.Trim().Length is >=1 and <=2000&&r.Category?.Trim().Length is >=2 and <=50&&new[]{"Planned","In Development","Testing","Released"}.Contains(r.Status,StringComparer.Ordinal)&&new[]{"Low","Normal","High"}.Contains(r.Priority,StringComparer.Ordinal);
    private static bool ValidRelease(ReleaseWriteRequest r)=>r.Version?.Trim().Length is >=1 and <=40&&new[]{"Stable","Beta","Experimental"}.Contains(r.Channel,StringComparer.Ordinal)&&r.Title?.Trim().Length is >=3 and <=140&&r.Notes?.Trim().Length is >=1 and <=8000&&SafeReleaseUrl(r.DownloadUrl)&&r.Sha256 is not null&&System.Text.RegularExpressions.Regex.IsMatch(r.Sha256,"^[A-Fa-f0-9]{64}$")&&r.SizeBytes is >0 and <=4294967296&&r.MinOs?.Trim().Length is >=1 and <=80;
    private static bool ValidIncident(StatusIncidentRequest r)=>new[]{"Website","Authentication","API","Community","Database","Email Service","Downloads","Platform"}.Contains(r.Component,StringComparer.Ordinal)&&new[]{"Operational","Degraded","Maintenance","Outage"}.Contains(r.Status,StringComparer.Ordinal)&&r.Title?.Trim().Length is >=3 and <=140&&r.Message?.Trim().Length is >=1 and <=2000&&(r.StartsAt is null||r.EndsAt is null||r.EndsAt>r.StartsAt);
    private static bool SafeReleaseUrl(string? value)=>value is not null&&((Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme=="https"&&string.IsNullOrEmpty(u.UserInfo))||(value.StartsWith("/download/",StringComparison.Ordinal)&&!value.Contains("..")&&!value.Contains('\\')));
    private static async Task Audit(NpgsqlDataSource db,Guid actor,string target,string action,string reason,CancellationToken ct){await using var cmd=db.CreateCommand("INSERT INTO astatradon.admin_audit(actor,target,action,reason) VALUES($1,NULL,$2,$3)");cmd.Parameters.AddWithValue(actor);cmd.Parameters.AddWithValue(action);cmd.Parameters.AddWithValue($"{target} · {reason}");await cmd.ExecuteNonQueryAsync(ct);}
    private static string? Clean(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim();
    private static string Reason(string? reason)=>string.IsNullOrWhiteSpace(reason)?"Community policy enforcement":reason.Trim()[..Math.Min(500,reason.Trim().Length)];
    private static int LevelForXp(long xp)=>1+(int)(Math.Max(0,xp)/100);
    private static string RankForLevel(int level)=>level switch{<=9=>"Recruit",<=19=>"Operator",<=29=>"Analyst",<=39=>"Specialist",<=49=>"Ghost",<=74=>"Elite",<=99=>"Phantom",_=>"Legend"};
    private static int Rank(string role)=>RoleHierarchy.Rank(role);
    private static bool IsOwner(Guid accountId,string role,Guid? ownerAccountId)=>ownerAccountId==accountId&&role=="Owner";
    private static string EffectiveRole(Guid accountId,string role,Guid? ownerAccountId)=>role=="Owner"&&!IsOwner(accountId,role,ownerAccountId)?"Member":role;
    private static async Task AddSupportNotificationAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,Guid recipient,long ticket,string eventKey,string summary,CancellationToken ct)
    {
        await using var cmd=connection.CreateCommand();cmd.Transaction=transaction;cmd.CommandText="INSERT INTO astatradon.support_notifications(account,ticket,event_key,summary) VALUES($1,$2,$3,$4) ON CONFLICT(account,event_key) DO NOTHING";
        cmd.Parameters.AddWithValue(recipient);cmd.Parameters.AddWithValue(ticket);cmd.Parameters.AddWithValue(eventKey);cmd.Parameters.AddWithValue(summary);await cmd.ExecuteNonQueryAsync(ct);
    }
    private static async Task NotifySupportStaffAsync(NpgsqlConnection connection,NpgsqlTransaction transaction,long ticket,Guid sender,string eventKey,string summary,CancellationToken ct)
    {
        await using var cmd=connection.CreateCommand();cmd.Transaction=transaction;cmd.CommandText="INSERT INTO astatradon.support_notifications(account,ticket,event_key,summary) SELECT id,$1,$2,$3 FROM astatradon.accounts WHERE role IN ('Owner','Admin','Moderator') AND confirmed AND deleted_at IS NULL AND id<>$4 ON CONFLICT(account,event_key) DO NOTHING";
        cmd.Parameters.AddWithValue(ticket);cmd.Parameters.AddWithValue(eventKey);cmd.Parameters.AddWithValue(summary);cmd.Parameters.AddWithValue(sender);await cmd.ExecuteNonQueryAsync(ct);
    }
    private static byte[] Digest(string token)=>SHA256.HashData(Encoding.UTF8.GetBytes(token));
    private static async Task<(Guid Id,string Name,string Role)?> Actor(NpgsqlDataSource db,HttpContext ctx,CancellationToken ct)
    {
        var header=ctx.Request.Headers.Authorization.ToString();if(!header.StartsWith("Bearer ",StringComparison.OrdinalIgnoreCase)||header.Length!=50)return null;
        await using var cmd=db.CreateCommand("SELECT a.id,a.name,a.role FROM astatradon.accounts a JOIN astatradon.sessions s ON s.account=a.id WHERE s.access=$1 AND s.expires>now() AND a.confirmed AND a.deleted_at IS NULL AND NOT EXISTS(SELECT 1 FROM astatradon.moderation_state m WHERE m.account=a.id AND (m.blocked OR m.suspended_until>now()))");cmd.Parameters.AddWithValue(Digest(header[7..]));await using var rd=await cmd.ExecuteReaderAsync(ct);return await rd.ReadAsync(ct)?(rd.GetGuid(0),rd.GetString(1),rd.GetString(2)):null;
    }
    private static async Task<bool> CanRead(NpgsqlDataSource db,string channel,string role,CancellationToken ct)
    {await using var cmd=db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.chat_channels WHERE slug=$1 AND array_position($2::text[],access_role) IS NOT NULL)");cmd.Parameters.AddWithValue(channel);cmd.Parameters.AddWithValue(Roles.Where(r=>Rank(r)<=Rank(role)).ToArray());return (bool)(await cmd.ExecuteScalarAsync(ct)??false);}
}
internal sealed record MessageRequest(string? Body,long? ReplyTo=null);
internal sealed record PinRequest(bool Pinned);
internal sealed record ReportRequest(string? Reason);
internal sealed record NewsRequest(string? Title,string? Summary,string? Body,string Category,string? ImageUrl,string? AppVersion,bool Pinned=false);
internal sealed record ChannelPolicyRequest(string? PostMode,string[]? AllowedRoles);
internal sealed record ProfileUpdateRequest(string? DisplayName,string? About,string? Specialization,string[]? Skills,string[]? Languages,string[]? OperatingSystems,string[]? Interests,string? GitHubUrl,string? Experience,string? AvatarData,Dictionary<string,bool>? Visibility,string? BannerData=null);
internal sealed record SupportTicketRequest(string Category,string? Subject,string? Body);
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
internal sealed record ForumReportRequest(string? Reason);
internal sealed record ForumModerationRequest(bool Pinned,bool Locked,bool Deleted,string? Reason);
internal sealed record ForumResolveRequest(string? Reason);
internal sealed record ChatReportResolveRequest(string? Reason);
internal sealed record RoadmapWriteRequest(string? Title,string? Description,string? Category,string Status,string Priority);
internal sealed record ReleaseWriteRequest(string? Version,string Channel,string? Title,string? Notes,string? DownloadUrl,string? Sha256,long SizeBytes,string? MinOs);
internal sealed record StatusIncidentRequest(string Component,string Status,string? Title,string? Message,DateTimeOffset? StartsAt,DateTimeOffset? EndsAt);
internal sealed record StatusIncidentResolveRequest(string? Reason);
