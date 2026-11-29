using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AstatRadon.Server.Security;
using Microsoft.AspNetCore.WebUtilities;
using Npgsql;

namespace AstatRadon.Server;

internal static class CommunityEndpoints
{
    private static readonly string[] NewsCategories = ["Platform Update", "Security Advisory", "Announcement", "New Tools", "Maintenance", "Research"];
    private static readonly string[] Roles = ["Owner", "Admin", "Moderator", "Analyst", "Member", "Guest"];

    public static void Map(WebApplication app, NpgsqlDataSource? db, Guid? ownerAccountId)
    {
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
                ORDER BY m.pinned DESC,m.created_at DESC LIMIT 100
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
            await transaction.CommitAsync(ct); return Results.Created($"/community/messages/{id}",new {id,createdAt=created});
        });
        app.MapPut("/community/messages/{id:long}", async (HttpContext ctx,long id,MessageRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Body is null||request.Body.Trim().Length is <1 or >4000)return Results.BadRequest();
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_messages SET body=$1,edited_at=now() WHERE id=$2 AND author=$3 AND deleted_at IS NULL");
            cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);
            return await cmd.ExecuteNonQueryAsync(ct)==1?Results.NoContent():Results.StatusCode(StatusCodes.Status403Forbidden);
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
            await tx.CommitAsync(ct);return Results.NoContent();
        });
        app.MapPost("/community/messages/{id:long}/pin", async(HttpContext ctx,long id,PinRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId))<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_messages SET pinned=$1 WHERE id=$2 AND deleted_at IS NULL");cmd.Parameters.AddWithValue(request.Pinned);cmd.Parameters.AddWithValue(id);
            return await cmd.ExecuteNonQueryAsync(ct)==1?Results.NoContent():Results.NotFound();
        });
        app.MapPost("/community/messages/{id:long}/reports", async(HttpContext ctx,long id,ReportRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(request.Reason is null||request.Reason.Trim().Length is <3 or >500)return Results.BadRequest();
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.chat_reports(message,reporter,reason) SELECT $1,$2,$3 WHERE EXISTS(SELECT 1 FROM astatradon.chat_messages WHERE id=$1 AND deleted_at IS NULL) ON CONFLICT(message,reporter) DO NOTHING");
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Reason.Trim());
            return await cmd.ExecuteNonQueryAsync(ct)==1?Results.Accepted():Results.NotFound();
        });
        app.MapGet("/community/search",async(HttpContext ctx,string q,string? channel,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(q.Trim().Length is <2 or >100)return Results.BadRequest();
            await using var cmd=db.CreateCommand("SELECT m.id,m.channel,m.body,m.created_at,a.name,a.public_id,a.role FROM astatradon.chat_messages m JOIN astatradon.accounts a ON a.id=m.author JOIN astatradon.chat_channels c ON c.slug=m.channel WHERE m.deleted_at IS NULL AND m.body ILIKE '%'||$1||'%' AND ($2::text IS NULL OR m.channel=$2) AND array_position($3::text[],c.access_role) IS NOT NULL ORDER BY m.created_at DESC LIMIT 50");
            var actorRole=EffectiveRole(actor.Value.Id,actor.Value.Role,ownerAccountId);
            cmd.Parameters.AddWithValue(q.Trim());cmd.Parameters.AddWithValue((object?)channel??DBNull.Value);cmd.Parameters.AddWithValue(Roles.Where(r=>Rank(r)<=Rank(actorRole)).ToArray());
            await using var rd=await cmd.ExecuteReaderAsync(ct);var list=new List<object>();while(await rd.ReadAsync(ct))list.Add(new{id=rd.GetInt64(0),channel=rd.GetString(1),body=rd.GetString(2),createdAt=rd.GetDateTime(3),author=rd.GetString(4),astatId=rd.GetInt64(5),role=rd.GetString(6)});return Results.Ok(list);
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
        app.MapGet("/profiles/{username}",async(string username,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);
            await using var cmd=db.CreateCommand("""
                SELECT a.name,a.public_id,a.role,a.created_at,p.display_name,p.about,p.specialization,p.skills,p.languages,p.operating_systems,p.interests,p.github_url,p.experience,p.avatar_data,p.visibility,p.banner_data
                FROM astatradon.accounts a LEFT JOIN astatradon.profiles p ON p.account=a.id WHERE lower(a.name)=lower($1) AND a.confirmed AND a.deleted_at IS NULL
                """);cmd.Parameters.AddWithValue(username);await using var rd=await cmd.ExecuteReaderAsync(ct);if(!await rd.ReadAsync(ct))return Results.NotFound();
            using var visibility=JsonDocument.Parse(rd.IsDBNull(14)?"{}":rd.GetString(14));bool show(string key)=>visibility.RootElement.TryGetProperty(key,out var v)&&v.ValueKind==JsonValueKind.True;
            string? optional(int index,string key)=>show(key)&&!rd.IsDBNull(index)?rd.GetString(index):null;
            JsonElement? json(int index,string key)=>show(key)&&!rd.IsDBNull(index)?JsonDocument.Parse(rd.GetString(index)).RootElement.Clone():null;
            return Results.Ok(new {username=rd.GetString(0),astatId=rd.GetInt64(1),role=rd.GetString(2),createdAt=rd.GetDateTime(3),displayName=rd.IsDBNull(4)?null:rd.GetString(4),about=optional(5,"about"),specialization=optional(6,"specialization"),skills=json(7,"skills"),languages=json(8,"languages"),operatingSystems=json(9,"operatingSystems"),interests=json(10,"interests"),github=optional(11,"github"),experience=optional(12,"experience"),avatarData=show("avatar")&&!rd.IsDBNull(13)?rd.GetString(13):null,visibility=visibility.RootElement.Clone(),bannerData=show("banner")&&!rd.IsDBNull(15)?rd.GetString(15):null});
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
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);await using var cmd=db.CreateCommand("UPDATE astatradon.news SET deleted_at=now() WHERE id=$1 AND deleted_at IS NULL");cmd.Parameters.AddWithValue(id);return await cmd.ExecuteNonQueryAsync(ct)==1?Results.NoContent():Results.NotFound();});
        app.MapPut("/account/admin/community/channels/{slug}",async(HttpContext ctx,string slug,ChannelPolicyRequest request,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(actor.Value.Role)<Rank("Admin"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            var allowed=request.AllowedRoles??[];if(request.PostMode is not("Everyone" or "Admin" or "Moderator" or "Selected")||allowed.Any(r=>!Roles.Contains(r))||allowed.Contains("Owner"))return Results.BadRequest();
            await using var cmd=db.CreateCommand("UPDATE astatradon.chat_channels SET post_mode=$1,allowed_roles=$2 WHERE slug=$3");cmd.Parameters.AddWithValue(request.PostMode);cmd.Parameters.AddWithValue(allowed);cmd.Parameters.AddWithValue(slug);if(await cmd.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();
            await using var audit=db.CreateCommand("INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'chat_channel_policy_changed',$2)");audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"{slug}: {request.PostMode}");await audit.ExecuteNonQueryAsync(ct);return Results.NoContent();});
        app.MapGet("/account/admin/community/reports",async(HttpContext ctx,CancellationToken ct)=>
        {if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(Rank(actor.Value.Role)<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            await using var cmd=db.CreateCommand("SELECT r.id,r.message,r.reason,r.created_at,a.name,a.public_id,m.channel,m.body FROM astatradon.chat_reports r JOIN astatradon.accounts a ON a.id=r.reporter JOIN astatradon.chat_messages m ON m.id=r.message ORDER BY r.created_at DESC LIMIT 100");await using var rd=await cmd.ExecuteReaderAsync(ct);var rows=new List<object>();while(await rd.ReadAsync(ct))rows.Add(new{id=rd.GetInt64(0),messageId=rd.GetInt64(1),reason=rd.GetString(2),createdAt=rd.GetDateTime(3),reporter=rd.GetString(4),reporterAstatId=rd.GetInt64(5),channel=rd.GetString(6),body=rd.GetString(7)});return Results.Ok(rows);});

        app.MapGet("/support/tickets", async (HttpContext ctx, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            var staff = Rank(actor.Value.Role) >= Rank("Moderator");
            await using var cmd = db.CreateCommand("""
                SELECT t.id,t.category,t.subject,t.status,t.priority,t.created_at,t.updated_at,a.name,a.public_id,
                       (SELECT count(*) FROM astatradon.support_messages m WHERE m.ticket=t.id)
                FROM astatradon.support_tickets t JOIN astatradon.accounts a ON a.id=t.owner
                WHERE ($1 OR t.owner=$2) ORDER BY t.updated_at DESC LIMIT 200
                """);
            cmd.Parameters.AddWithValue(staff); cmd.Parameters.AddWithValue(actor.Value.Id);
            await using var rd = await cmd.ExecuteReaderAsync(ct); var rows = new List<object>();
            while (await rd.ReadAsync(ct)) rows.Add(new { id=rd.GetInt64(0), category=rd.GetString(1), subject=rd.GetString(2), status=rd.GetString(3), priority=rd.GetString(4), createdAt=rd.GetDateTime(5), updatedAt=rd.GetDateTime(6), owner=rd.GetString(7), ownerAstatId=rd.GetInt64(8), messages=rd.GetInt64(9) });
            return Results.Ok(rows);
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
            await tx.CommitAsync(ct); return Results.Created($"/support/tickets/{id}", new { id });
        });
        app.MapGet("/support/tickets/{id:long}/messages", async (HttpContext ctx, long id, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor = await Actor(db, ctx, ct); if (actor is null) return Results.Unauthorized();
            await using var check = db.CreateCommand("SELECT EXISTS(SELECT 1 FROM astatradon.support_tickets WHERE id=$1 AND (owner=$2 OR $3))");
            check.Parameters.AddWithValue(id); check.Parameters.AddWithValue(actor.Value.Id); check.Parameters.AddWithValue(Rank(actor.Value.Role) >= Rank("Moderator"));
            if (!(bool)(await check.ExecuteScalarAsync(ct) ?? false)) return Results.NotFound();
            await using var cmd=db.CreateCommand("SELECT m.id,m.body,m.created_at,a.name,a.public_id,a.role FROM astatradon.support_messages m JOIN astatradon.accounts a ON a.id=m.sender WHERE m.ticket=$1 ORDER BY m.created_at");
            cmd.Parameters.AddWithValue(id); await using var rd=await cmd.ExecuteReaderAsync(ct); var rows=new List<object>();
            while(await rd.ReadAsync(ct)) rows.Add(new{id=rd.GetInt64(0),body=rd.GetString(1),createdAt=rd.GetDateTime(2),sender=rd.GetString(3),senderAstatId=rd.GetInt64(4),role=rd.GetString(5)});
            return Results.Ok(rows);
        });
        app.MapPost("/support/tickets/{id:long}/messages", async (HttpContext ctx, long id, SupportMessageRequest request, CancellationToken ct) =>
        {
            if (db is null) return Results.StatusCode(503);
            var actor=await Actor(db,ctx,ct); if(actor is null)return Results.Unauthorized();
            if(request.Body is null||request.Body.Trim().Length is <1 or >8000)return Results.BadRequest();
            var staff=Rank(actor.Value.Role)>=Rank("Moderator");
            await using var cmd=db.CreateCommand("INSERT INTO astatradon.support_messages(ticket,sender,body) SELECT t.id,$2,$3 FROM astatradon.support_tickets t WHERE t.id=$1 AND (t.owner=$2 OR $4) AND t.status NOT IN ('Resolved','Closed') RETURNING id");
            cmd.Parameters.AddWithValue(id);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(staff);
            var inserted=await cmd.ExecuteScalarAsync(ct);if(inserted is null)return Results.NotFound();
            await using var update=db.CreateCommand("UPDATE astatradon.support_tickets SET updated_at=now(),status=CASE WHEN status='Waiting for User' AND $2 THEN 'In Progress' WHEN status='Waiting for User' THEN status ELSE status END WHERE id=$1");
            update.Parameters.AddWithValue(id);update.Parameters.AddWithValue(staff);await update.ExecuteNonQueryAsync(ct);
            return Results.Created($"/support/tickets/{id}/messages/{inserted}",new{id=(long)inserted});
        });
        app.MapPut("/account/admin/support/tickets/{id:long}", async (HttpContext ctx,long id,SupportTicketStatusRequest request,CancellationToken ct)=>
        {
            if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();
            if(Rank(actor.Value.Role)<Rank("Moderator"))return Results.StatusCode(StatusCodes.Status403Forbidden);
            string[] statuses=["Open","In Progress","Waiting for User","Resolved","Closed"];
            string[] priorities=["Low","Normal","High","Urgent"];
            if(!statuses.Contains(request.Status)||!priorities.Contains(request.Priority))return Results.BadRequest();
            if(request.Assignee is Guid assigneeId)
            {
                await using var assigneeCheck=db.CreateCommand("SELECT role FROM astatradon.accounts WHERE id=$1 AND confirmed AND deleted_at IS NULL");assigneeCheck.Parameters.AddWithValue(assigneeId);
                var assignedRole=(string?)await assigneeCheck.ExecuteScalarAsync(ct);
                if(assignedRole is null||Rank(assignedRole)<Rank("Moderator"))return Results.BadRequest();
            }
            await using var cmd=db.CreateCommand("UPDATE astatradon.support_tickets SET status=$1,priority=$2,assignee=COALESCE($3,assignee),updated_at=now() WHERE id=$4");
            cmd.Parameters.AddWithValue(request.Status);cmd.Parameters.AddWithValue(request.Priority);cmd.Parameters.AddWithValue((object?)request.Assignee??DBNull.Value);cmd.Parameters.AddWithValue(id);
            if(await cmd.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();
            await using var audit=db.CreateCommand("INSERT INTO astatradon.admin_audit(actor,action,reason) VALUES($1,'support_ticket_updated',$2)");audit.Parameters.AddWithValue(actor.Value.Id);audit.Parameters.AddWithValue($"Ticket {id}: {request.Status}/{request.Priority}");await audit.ExecuteNonQueryAsync(ct);
            return Results.NoContent();
        });
    }

    private static async Task<IResult> SaveNews(NpgsqlDataSource? db,Guid? ownerAccountId,HttpContext ctx,NewsRequest request,long? id,CancellationToken ct)
    {
        if(db is null)return Results.StatusCode(503);var actor=await Actor(db,ctx,ct);if(actor is null)return Results.Unauthorized();if(!IsOwner(actor.Value.Id,actor.Value.Role,ownerAccountId))return Results.StatusCode(StatusCodes.Status403Forbidden);
        if(request.Title is null||request.Title.Trim().Length is <1 or >180||request.Summary is null||request.Summary.Trim().Length is <1 or >500||request.Body is null||request.Body.Trim().Length is <1 or >20000||!NewsCategories.Contains(request.Category)||!SafeHttps(request.ImageUrl)||request.AppVersion?.Length>40)return Results.BadRequest();
        if(id is null){await using var cmd=db.CreateCommand("INSERT INTO astatradon.news(title,summary,body,category,image_url,app_version,author,pinned) VALUES($1,$2,$3,$4,$5,$6,$7,$8) RETURNING id");cmd.Parameters.AddWithValue(request.Title.Trim());cmd.Parameters.AddWithValue(request.Summary.Trim());cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(request.Category);cmd.Parameters.AddWithValue((object?)request.ImageUrl??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.AppVersion??DBNull.Value);cmd.Parameters.AddWithValue(actor.Value.Id);cmd.Parameters.AddWithValue(request.Pinned);var newId=(long)(await cmd.ExecuteScalarAsync(ct))!;return Results.Created($"/dispatch/{newId}",new{id=newId});}
        await using(var cmd=db.CreateCommand("UPDATE astatradon.news SET title=$1,summary=$2,body=$3,category=$4,image_url=$5,app_version=$6,pinned=$7,updated_at=now() WHERE id=$8 AND deleted_at IS NULL")){cmd.Parameters.AddWithValue(request.Title.Trim());cmd.Parameters.AddWithValue(request.Summary.Trim());cmd.Parameters.AddWithValue(request.Body.Trim());cmd.Parameters.AddWithValue(request.Category);cmd.Parameters.AddWithValue((object?)request.ImageUrl??DBNull.Value);cmd.Parameters.AddWithValue((object?)request.AppVersion??DBNull.Value);cmd.Parameters.AddWithValue(request.Pinned);cmd.Parameters.AddWithValue(id.Value);if(await cmd.ExecuteNonQueryAsync(ct)!=1)return Results.NotFound();}
        return Results.NoContent();
    }
    private static bool SafeHttps(string? value)=>string.IsNullOrWhiteSpace(value)||(Uri.TryCreate(value,UriKind.Absolute,out var u)&&u.Scheme=="https"&&string.IsNullOrEmpty(u.UserInfo));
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
        return header switch
        {
            "data:image/png;base64"=>data.Length>=8&&data[..8].SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),
            "data:image/jpeg;base64"=>data.Length>=3&&data[0]==255&&data[1]==216&&data[2]==255,
            "data:image/webp;base64"=>data.Length>=12&&data[..4].SequenceEqual("RIFF"u8)&&data[8..12].SequenceEqual("WEBP"u8),
            _=>false
        };
    }
    private static bool OptionalLength(string? value,int max)=>value is null||value.Length<=max;
    private static string? Clean(string? value)=>string.IsNullOrWhiteSpace(value)?null:value.Trim();
    private static string Reason(string? reason)=>string.IsNullOrWhiteSpace(reason)?"Community policy enforcement":reason.Trim()[..Math.Min(500,reason.Trim().Length)];
    private static int Rank(string role)=>RoleHierarchy.Rank(role);
    private static bool IsOwner(Guid accountId,string role,Guid? ownerAccountId)=>ownerAccountId==accountId&&role=="Owner";
    private static string EffectiveRole(Guid accountId,string role,Guid? ownerAccountId)=>role=="Owner"&&!IsOwner(accountId,role,ownerAccountId)?"Member":role;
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
internal sealed record SupportTicketStatusRequest(string Status,string Priority,Guid? Assignee=null);
