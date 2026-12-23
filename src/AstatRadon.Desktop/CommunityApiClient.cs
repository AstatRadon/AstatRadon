using System.Net.Http.Json;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using AstatRadon.Core.Models;
using AstatRadon.Infrastructure.Networking;

namespace AstatRadon.Desktop;

public sealed class CommunityApiClient(AccountClient account)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    public Task<IReadOnlyList<JsonElement>> GetPublicReleasesAsync(CancellationToken ct = default) => account.GetPublicReleasesAsync(ct);

    public Task<JsonElement> GetRoadmapAsync(CancellationToken ct = default) =>
        account.GetPublicAsync<JsonElement>("roadmap/items", ct);

    public Task<JsonElement> GetPublicSystemHealthAsync(CancellationToken ct = default) =>
        account.GetPublicAsync<JsonElement>("status/health", ct);

    public Task<JsonElement> GetPublicSystemHealthHistoryAsync(int days = 7, CancellationToken ct = default) =>
        account.GetPublicAsync<JsonElement>($"status/health/history?days={Math.Clamp(days, 1, 30)}", ct);

    public Task<JsonElement> GetIntelligenceProvidersAsync(CancellationToken ct = default) => account.GetPublicAsync<JsonElement>("intel/providers", ct);
    public Task<JsonElement> GetCveFeedAsync(string query = "", CancellationToken ct = default) => account.GetPublicAsync<JsonElement>("intel/cve?q=" + Uri.EscapeDataString(query.Trim()), ct);
    public Task<JsonElement> GetKevFeedAsync(string query = "", CancellationToken ct = default) => account.GetPublicAsync<JsonElement>("intel/kev?q=" + Uri.EscapeDataString(query.Trim()), ct);
    public Task<JsonElement> LookupThreatFoxAsync(string ioc, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/threatfox", new { ioc }, ct);
    public Task<JsonElement> LookupUrlhausAsync(string ioc, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/urlhaus", new { ioc }, ct);
    public Task<JsonElement> LookupBlackOperationsThreatFoxAsync(Guid operationId, string ioc, CancellationToken ct = default) => account.LookupBlackOperationsThreatFoxAsync(operationId, ioc, ct);
    public Task<JsonElement> LookupBlackOperationsUrlhausAsync(Guid operationId, string ioc, CancellationToken ct = default) => account.LookupBlackOperationsUrlhausAsync(operationId, ioc, ct);
    public Task<JsonElement> LookupBlackOperationsVirusTotalAsync(Guid operationId, string sha256, CancellationToken ct = default) => account.LookupBlackOperationsVirusTotalAsync(operationId, sha256, ct);
    public Task<JsonElement> LookupRegistrationCountryAsync(string address, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/registration-country", new { address }, ct);
    public Task<JsonElement> LookupDnsAsync(string domain, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/dns", new { domain = domain.Trim(), types = "A,AAAA,CNAME,MX,NS,TXT" }, ct);
    public Task<JsonElement> LookupRipeIpAsync(string address, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/ripe/ip", new { address = address.Trim() }, ct);
    public Task<JsonElement> LookupRipeAsnAsync(string asn, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/ripe/asn", new { asn = asn.Trim() }, ct);
    public Task<JsonElement> LookupRdapDomainAsync(string domain, CancellationToken ct = default) => account.PostPublicAsync<JsonElement>("intel/rdap/domain", new { domain = domain.Trim() }, ct);

    public Task<IReadOnlyList<ChannelDto>> GetChannelsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ChannelDto>>("community/channels", ct);

    public Task<IReadOnlyList<ChannelPolicyDto>> GetAdminChannelPoliciesAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ChannelPolicyDto>>("account/admin/community/channels", ct);

    public Task UpdateChannelPolicyAsync(string slug, string postMode, IReadOnlyList<string> allowedRoles, bool isClosed, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"account/admin/community/channels/{Uri.EscapeDataString(slug)}", new { postMode, allowedRoles, isClosed }, ct);

    public Task<IReadOnlyList<CommunityRoleOptionDto>> GetCommunityRoleCatalogAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<CommunityRoleOptionDto>>("community/role-catalog", ct);

    public Task<IReadOnlyList<ProfessionalStatusOptionDto>> GetProfessionalStatusCatalogAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ProfessionalStatusOptionDto>>("community/professional-status-catalog", ct);

    public Task<IReadOnlyList<DirectDialogDto>> GetDirectDialogsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<DirectDialogDto>>("community/dialogs", ct);

    public Task<DirectDialogOpenedDto> OpenDirectDialogAsync(long recipientAstatId, CancellationToken ct = default) =>
        PostAsync<DirectDialogOpenedDto>("community/dialogs", new { recipientAstatId }, ct);

    public Task<IReadOnlyList<DirectMessageDto>> GetDirectMessagesAsync(long dialogId, long? before = null, CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<DirectMessageDto>>($"community/dialogs/{dialogId}/messages" + (before is null ? "" : $"?before={before.Value}"), ct);

    public Task SendDirectMessageAsync(long dialogId, string body, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"community/dialogs/{dialogId}/messages", new { body }, ct);

    public Task<IReadOnlyList<MessageDto>> GetMessagesAsync(string channel, string roleFilter, long? before = null, CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<MessageDto>>($"community/channels/{Uri.EscapeDataString(channel)}/messages?roleFilter={Uri.EscapeDataString(roleFilter)}" +
            (before is null ? "" : $"&before={before.Value}"), ct);

    public async Task ListenForMessageEventsAsync(string channel, Action<long> onMessage, CancellationToken ct = default)
    {
        var failures = 0;
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var path = $"community/channels/{Uri.EscapeDataString(channel)}/events";
                using var response = await account.SendAuthorizedStreamingAsync(HttpMethod.Get, path, ct);
                using var stream = await response.Content.ReadAsStreamAsync(ct);
                using var reader = new StreamReader(stream);
                failures = 0;
                string? line;
                while ((line = await reader.ReadLineAsync(ct)) is not null)
                {
                    if (line.StartsWith("data:", StringComparison.Ordinal) &&
                        long.TryParse(line.AsSpan(5).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var messageId))
                        onMessage(messageId);
                }
                if (!ct.IsCancellationRequested) throw new EndOfStreamException("Nexus realtime connection closed.");
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            catch
            {
                failures = Math.Min(failures + 1, 5);
                var delaySeconds = Math.Min(30, 2 * (1 << (failures - 1)));
                try { await Task.Delay(TimeSpan.FromSeconds(delaySeconds), ct); }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { break; }
            }
        }
    }

    public Task<IReadOnlyList<MessageDto>> SearchMessagesAsync(string query, string? channel = null, string roleFilter = "all", CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<MessageDto>>($"community/search?q={Uri.EscapeDataString(query)}" +
            (string.IsNullOrWhiteSpace(channel) ? "" : $"&channel={Uri.EscapeDataString(channel)}") +
            $"&roleFilter={Uri.EscapeDataString(roleFilter)}", ct);

    public Task SendMessageAsync(string channel, string body, long? replyTo = null, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"community/channels/{Uri.EscapeDataString(channel)}/messages", new MessageWriteRequest(body, replyTo), ct);

    public Task EditMessageAsync(long id, string body, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"community/messages/{id}", new MessageWriteRequest(body), ct);

    public Task DeleteMessageAsync(long id, string reason, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Delete, $"community/messages/{id}?reason={Uri.EscapeDataString(reason)}", null, ct);

    public Task PinMessageAsync(long id, bool pinned, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"community/messages/{id}/pin", new { pinned }, ct);

    public Task ToggleMessageReactionAsync(long id, string emoji, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"community/messages/{id}/reactions", new { emoji }, ct);

    public Task ReportMessageAsync(long id, string reason, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"community/messages/{id}/reports", new { reason }, ct);

    public Task<PublicProfileDto> GetProfileAsync(string username, CancellationToken ct = default) =>
        GetAsync<PublicProfileDto>($"profiles/{Uri.EscapeDataString(username)}", ct);

    public Task UpdateProfileAsync(ProfileWriteRequest request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, "account/profile", request, ct);

    public Task<IReadOnlyList<NewsDto>> GetNewsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<NewsDto>>("dispatch", ct);

    public Task<IReadOnlyList<PublicNewsDto>> GetPublicNewsAsync(CancellationToken ct = default) =>
        account.GetPublicAsync<IReadOnlyList<PublicNewsDto>>("dispatch/public", ct);

    public Task MarkNewsReadAsync(long id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"dispatch/{id}/read", new { }, ct);

    public Task CreateNewsAsync(NewsWriteRequest request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, "account/admin/news", request, ct);

    public Task UpdateNewsAsync(long id, NewsWriteRequest request, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"account/admin/news/{id}", request, ct);

    public Task DeleteNewsAsync(long id, AdminReauthenticationRequest reauthentication, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"account/admin/news/{id}/delete", reauthentication, ct);

    public Task<IReadOnlyList<ModerationReportDto>> GetReportsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ModerationReportDto>>("account/admin/community/reports", ct);

    public Task<IReadOnlyList<ModerationQueueItemDto>> GetModerationQueueAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ModerationQueueItemDto>>("account/admin/moderation/queue", ct);

    public Task<IReadOnlyList<JsonElement>> GetModerationAppealsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<JsonElement>>("account/admin/moderation/appeals", ct);

    public Task ReviewModerationAppealAsync(long id,string decision,string response,AdminReauthenticationRequest reauthentication,CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post,$"account/admin/moderation/appeals/{id}/review",new{decision,response,reauthPassword=reauthentication.ReauthPassword,reauthTotpCode=reauthentication.ReauthTotpCode},ct);

    public Task ResolveChatReportAsync(long id, string reason, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"account/admin/community/reports/{id}", new { reason }, ct);

    public Task<IReadOnlyList<SupportTicketDto>> GetTicketsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<SupportTicketDto>>("support/tickets", ct);

    public Task<IReadOnlyList<SupportAssigneeDto>> GetSupportAssigneesAsync(CancellationToken ct=default) =>
        GetAsync<IReadOnlyList<SupportAssigneeDto>>("account/admin/support/assignees",ct);

    public Task<IReadOnlyList<SupportNotificationDto>> GetSupportNotificationsAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<SupportNotificationDto>>("account/notifications", ct);

    public Task MarkSupportNotificationReadAsync(long id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"account/notifications/{id}/read", new { }, ct);

    public Task<CreatedSupportTicketDto> CreateTicketAsync(string category, string subject, string body, CancellationToken ct = default, string priority = "Normal") =>
        PostAsync<CreatedSupportTicketDto>("support/tickets", new { category, subject, body, priority }, ct);

    public Task<IReadOnlyList<SupportMessageDto>> GetTicketMessagesAsync(long id, CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<SupportMessageDto>>($"support/tickets/{id}/messages", ct);

    public Task PostTicketMessageAsync(long id, string body, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"support/tickets/{id}/messages", new { body }, ct);

    public Task ReopenTicketAsync(long id, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Post, $"support/tickets/{id}/reopen", new { }, ct);

    public Task RateSupportTicketAsync(long id, int rating, CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"support/tickets/{id}/rating", new { rating }, ct);

    public Task<CreatedSupportAttachmentDto> UploadTicketAttachmentAsync(long id,string fileName,byte[] content,CancellationToken ct=default) =>
        PostAsync<CreatedSupportAttachmentDto>($"support/tickets/{id}/attachments",new{fileName,contentBase64=Convert.ToBase64String(content)},ct);

    public async Task<byte[]> DownloadTicketAttachmentAsync(long id,long attachmentId,CancellationToken ct=default)
    {
        using var response=await account.SendAuthorizedAsync(HttpMethod.Get,$"support/tickets/{id}/attachments/{attachmentId}",ct:ct);
        response.EnsureSuccessStatusCode();
        const int maximumBytes=131072;
        if(response.Content.Headers.ContentLength is long length&&length is <=0 or >maximumBytes)
            throw new InvalidDataException("Размер вложения превышает допустимый предел.");
        if(!response.Headers.TryGetValues("X-Content-SHA256",out var hashValues))
            throw new InvalidDataException("Сервер не предоставил контрольную сумму вложения.");
        var hashes=hashValues.ToArray();
        var hashText=hashes.Length==1?hashes[0]:null;
        byte[] expectedHash;
        try
        {
            if(hashText is null||hashText.Length!=64)throw new FormatException();
            expectedHash=Convert.FromHexString(hashText);
        }
        catch(FormatException ex){throw new InvalidDataException("Контрольная сумма вложения некорректна.",ex);}

        await using var input=await response.Content.ReadAsStreamAsync(ct);
        using var buffer=new MemoryStream((int)Math.Clamp(response.Content.Headers.ContentLength??0,0,maximumBytes));
        var chunk=new byte[16*1024];
        byte[]? content=null;
        try
        {
            while(true)
            {
                var count=await input.ReadAsync(chunk,ct);
                if(count==0)break;
                if(buffer.Length+count>maximumBytes)
                    throw new InvalidDataException("Размер вложения превышает допустимый предел.");
                await buffer.WriteAsync(chunk.AsMemory(0,count),ct);
            }
            if(buffer.Length==0)throw new InvalidDataException("Сервер вернул пустое вложение.");
            content=buffer.ToArray();
            var actualHash=SHA256.HashData(content);
            if(!CryptographicOperations.FixedTimeEquals(actualHash,expectedHash))
                throw new InvalidDataException("Контрольная сумма вложения не совпадает.");
            return content;
        }
        catch
        {
            if(content is not null)CryptographicOperations.ZeroMemory(content);
            throw;
        }
        finally
        {
            CryptographicOperations.ZeroMemory(chunk);
            if(buffer.TryGetBuffer(out var segment))CryptographicOperations.ZeroMemory(segment.AsSpan());
        }
    }

    public Task UpdateTicketAsync(long id, string status, string priority, Guid? assignee=null,bool clearAssignee=false,CancellationToken ct = default) =>
        SendAsync(HttpMethod.Put, $"account/admin/support/tickets/{id}", new { status, priority, assignee, clearAssignee }, ct);

    public Task<ProgressionDto> GetProgressionAsync(CancellationToken ct = default) =>
        GetAsync<ProgressionDto>("account/progression", ct);

    public Task<JsonElement> GetAcademyCatalogAsync(CancellationToken ct = default) =>
        GetAsync<JsonElement>("academy/catalog", ct);

    public Task<AcademyQuizCheckDto> CheckAcademyAnswerAsync(string courseId,int answerIndex,CancellationToken ct=default) =>
        PostAsync<AcademyQuizCheckDto>("academy/quiz/check",new{courseId,answerIndex},ct);

    public Task<IReadOnlyList<ProgressionEventDto>> GetProgressionHistoryAsync(CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ProgressionEventDto>>("account/progression/history", ct);

    public Task<IReadOnlyList<RankEntryDto>> GetRankLeaderboardAsync(string period = "overall", string direction = "overall", CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<RankEntryDto>>($"rank/leaderboard?period={Uri.EscapeDataString(period)}&direction={Uri.EscapeDataString(direction)}", ct);

    public Task<CourseCompletionResultDto> CompleteCourseAsync(string courseId, int answerIndex, CancellationToken ct = default) =>
        PostAsync<CourseCompletionResultDto>("academy/complete", new { courseId, answerIndex }, ct);

    public Task<CtfSubmissionResultDto> SubmitCtfAsync(string challengeId,string answer,CancellationToken ct=default) =>
        PostAsync<CtfSubmissionResultDto>("academy/ctf/submit",new{challengeId,answer},ct);

    public Task<IReadOnlyList<ForumTopicDto>> GetForumTopicsAsync(string? query=null,string? category=null,bool bookmarkedOnly=false,CancellationToken ct=default) =>
        GetAsync<IReadOnlyList<ForumTopicDto>>("forum/topics?limit=50"+(string.IsNullOrWhiteSpace(query)?"":"&q="+Uri.EscapeDataString(query))+ (string.IsNullOrWhiteSpace(category)?"":"&category="+Uri.EscapeDataString(category))+(bookmarkedOnly?"&bookmarked=true":""),ct);
    public Task<IReadOnlyList<ForumPostDto>> GetForumPostsAsync(long id,CancellationToken ct=default) => GetAsync<IReadOnlyList<ForumPostDto>>($"forum/topics/{id}/posts",ct);
    public Task<CreatedForumTopicDto> CreateForumTopicAsync(string category,string title,string body,string[]? tags=null,CancellationToken ct=default) => PostAsync<CreatedForumTopicDto>("forum/topics",new{category,title,body,tags},ct);
    public Task UpdateForumTopicAsync(long id,string category,string title,string body,string[]? tags=null,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"forum/topics/{id}",new{category,title,body,tags},ct);
    public Task PostForumReplyAsync(long id,string body,CancellationToken ct=default) => SendAsync(HttpMethod.Post,$"forum/topics/{id}/posts",new{body},ct);
    public Task UpdateForumReplyAsync(long id,long postId,string body,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"forum/topics/{id}/posts/{postId}",new{body},ct);
    public Task SubscribeForumTopicAsync(long id,bool subscribed,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"forum/topics/{id}/subscription",new{subscribed},ct);
    public Task BookmarkForumTopicAsync(long id,bool bookmarked,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"forum/topics/{id}/bookmark",new{bookmarked},ct);
    public Task ReactForumTopicAsync(long id,string emoji,CancellationToken ct=default) => SendAsync(HttpMethod.Post,$"forum/topics/{id}/reactions",new{emoji},ct);
    public Task<ForumTopicViewsDto> RecordForumTopicViewAsync(long id,CancellationToken ct=default) => PostAsync<ForumTopicViewsDto>($"forum/topics/{id}/views",new{},ct);
    public Task VoteForumTopicAsync(long id,bool? helpful,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"forum/topics/{id}/vote",new{helpful},ct);
    public Task ReportForumTopicAsync(long id,string reason,CancellationToken ct=default) => SendAsync(HttpMethod.Post,$"forum/topics/{id}/reports",new{reason},ct);
    public Task ModerateForumTopicAsync(long id,bool pinned,bool locked,bool deleted,string reason,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"account/admin/forum/topics/{id}",new{pinned,locked,deleted,reason},ct);
    public Task<IReadOnlyList<ForumReportDto>> GetForumReportsAsync(CancellationToken ct=default) => GetAsync<IReadOnlyList<ForumReportDto>>("account/admin/forum/reports",ct);
    public Task ResolveForumReportAsync(long id,string reason,CancellationToken ct=default) => SendAsync(HttpMethod.Put,$"account/admin/forum/reports/{id}",new{reason},ct);

    private async Task<T> GetAsync<T>(string path, CancellationToken ct)
    {
        using var response = await account.SendAuthorizedAsync(HttpMethod.Get, path, ct: ct);
        return await response.Content.ReadFromJsonAsync<T>(Json, ct) ?? throw new InvalidDataException("Пустой ответ сервера.");
    }

    private async Task<T> PostAsync<T>(string path, object data, CancellationToken ct)
    {
        using var response = await account.SendAuthorizedAsync(HttpMethod.Post, path, JsonContent.Create(data, options: Json), ct);
        return await response.Content.ReadFromJsonAsync<T>(Json, ct) ?? throw new InvalidDataException("Пустой ответ сервера.");
    }

    private async Task SendAsync(HttpMethod method, string path, object? data, CancellationToken ct)
    {
        using var response = await account.SendAuthorizedAsync(method, path, data is null ? null : JsonContent.Create(data, options: Json), ct);
    }
}

public sealed record ChannelDto(string Slug, string Title, string PostMode, bool IsClosed = false);
public sealed record ChannelPolicyDto(string Slug, string Title, string PostMode, string[] AllowedRoles, bool IsClosed);
public sealed record DirectDialogDto(long Id, string Username, long AstatId, string Role, long? LastMessageId, string? LastMessage, DateTimeOffset? LastMessageAt);
public sealed record CommunityRoleOptionDto(string Key, string Title, string Color, string Icon, int Priority, bool Assignable = true);
public sealed record ProfessionalStatusOptionDto(string Key, string Title, string Color, string Icon, int DisplayPriority);
public sealed record DirectDialogOpenedDto(long Id);
public sealed record DirectMessageDto(long Id, string Body, DateTimeOffset CreatedAt, bool Own, string Author, long AstatId, string Role);
public sealed record MessageDto(long Id, long? ReplyTo, string Body, DateTimeOffset CreatedAt, DateTimeOffset? EditedAt, bool Pinned, string Author, long AstatId, string Role, bool Own, string? Avatar, string? Channel = null, IReadOnlyList<MessageReactionDto>? Reactions = null);
public sealed record MessageReactionDto(string Emoji, long Count, bool Reacted);
public sealed record NewsDto(long Id, string Title, string Summary, string Body, string Category, string? ImageUrl, string? AppVersion, DateTimeOffset CreatedAt, string Author, long AstatId, bool Pinned, bool Read);
public sealed record PublicNewsDto(long Id, string Title, string Summary, string Category, string? ImageUrl, DateTimeOffset CreatedAt, string Author, bool Pinned);
public sealed record PublicProfileDto(string Username, long AstatId, string Role, DateTimeOffset CreatedAt, string? DisplayName, string? About, string? Specialization, string[]? Skills, string[]? Languages, string[]? OperatingSystems, string[]? Interests, string? Github, string? Experience, string? AvatarData, Dictionary<string, bool>? Visibility, string? BannerData,long? Xp=null,int? Level=null,AchievementDto[]? Achievements=null,string? Rank=null,ProfileActivityDto[]? Activity=null,string[]? FeaturedAchievements=null,string[]? CustomLinks=null,int? CourseCount=null,int? CtfCount=null,string[]? CompletedCourses=null,string[]? CtfCompletions=null);
public sealed record ProfileActivityDto(string Kind,string Title,string Category,DateTimeOffset CreatedAt,long TopicId);
public sealed record ModerationReportDto(long Id, long MessageId, string Reason, DateTimeOffset CreatedAt, string Reporter, long ReporterAstatId, string Channel, string Body);
public sealed record ModerationQueueItemDto(string Name,long AstatId,string Role,bool Blocked,DateTimeOffset? SuspendedUntil,DateTimeOffset? MutedUntil,bool ReviewRequired,string? ReviewReason,int WarningCount,string? LatestWarning);
public sealed record SupportTicketDto(long Id,string Category,string Subject,string Status,string Priority,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,string Owner,long OwnerAstatId,long Messages,Guid? AssigneeId=null,string? Assignee=null,int? Rating=null);
public sealed record SupportAssigneeDto(Guid Id,string Username,long AstatId,string Role);
public sealed record SupportNotificationDto(long Id,long TicketId,string Summary,DateTimeOffset CreatedAt,string Subject,string Type="support",Guid? OperationId=null);
public sealed record CreatedSupportTicketDto(long Id);
public sealed record SupportMessageDto(long Id,string Body,DateTimeOffset CreatedAt,string Sender,long SenderAstatId,string Role,long? AttachmentId=null,string? AttachmentName=null);
public sealed record CreatedSupportAttachmentDto(long Id,string FileName,int Size,string Sha256);
public sealed record ProgressionDto(long Xp,int Level,IReadOnlyList<AchievementDto> Achievements,IReadOnlyList<CourseCompletionDto> Completions,string Rank="Recruit",long XpToNextLevel=100,IReadOnlyList<string>? CtfCompletions=null,IReadOnlyList<AchievementProgressDto>? AchievementProgress=null);
public sealed record AchievementDto(string Code,string Title,string Description,string Rarity,DateTimeOffset EarnedAt,string? Category=null,string? Icon=null);
public sealed record AchievementProgressDto(string? Code,string Title,string Description,string Category,string Rarity,string Condition,string Icon,int XpReward,int Progress,int Target,DateTimeOffset? EarnedAt,bool Hidden,bool Seasonal=false,bool Limited=false,string? AvailableUntil=null);
public sealed record CourseCompletionDto(string CourseId,int Score,DateTimeOffset CompletedAt);
public sealed record CourseCompletionResultDto(bool AlreadyCompleted,int XpAdded,long? Xp,int? Level,string[]? NewAchievements,string? Rank=null,long? XpToNextLevel=null);
public sealed record AcademyQuizCheckDto(bool Correct);
public sealed record CtfSubmissionResultDto(bool AlreadyCompleted,int XpAdded,string Difficulty,long? Xp,int? Level,string? Rank=null,int? XpToNextLevel=null);
public sealed record ProgressionEventDto(string Source,int Xp,DateTimeOffset CreatedAt);
public sealed record RankEntryDto(int Place,string Username,long AstatId,long Xp,int Level,string Rank);
public sealed record ForumTopicDto(long Id,string Category,string Title,string Body,bool Pinned,bool Locked,DateTimeOffset CreatedAt,DateTimeOffset UpdatedAt,string Author,long AstatId,string Role,long Replies,bool Subscribed,bool Own,string[]? Tags=null,int Helpful=0,int NotHelpful=0,bool? MyVote=null,int Views=0,bool Bookmarked=false,IReadOnlyList<ForumReactionDto>? Reactions=null);
public sealed record ForumReactionDto(string Emoji,int Count,bool Reacted);
public sealed record ForumTopicViewsDto(int Views);
public sealed record ForumPostDto(long Id,string Body,DateTimeOffset CreatedAt,DateTimeOffset? EditedAt,string Author,long AstatId,string Role,bool Own);
public sealed record CreatedForumTopicDto(long Id);
public sealed record ForumReportDto(long Id,long TopicId,string Title,string Reason,DateTimeOffset CreatedAt,string Reporter,long ReporterAstatId);
public sealed record MessageWriteRequest(string Body, long? ReplyTo = null);
public sealed record NewsWriteRequest(string Title, string Summary, string Body, string Category, string? ImageUrl = null, string? AppVersion = null, bool Pinned = false, string? ReauthPassword = null, string? ReauthTotpCode = null);
public sealed record ProfileWriteRequest(string? DisplayName, string? About, string? Specialization, string[]? Skills, string[]? Languages, string[]? OperatingSystems, string[]? Interests, string? GitHubUrl, string? Experience, string? AvatarData, Dictionary<string, bool> Visibility, string? BannerData, string[]? FeaturedAchievements = null, string[]? CustomLinks = null);
