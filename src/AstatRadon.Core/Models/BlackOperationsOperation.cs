namespace AstatRadon.Core.Models;

public sealed record BlackOperationsOperation(
    Guid Id,
    string Title,
    string Objective,
    string AuthorizedScope,
    string AuthorizationBasis,
    int Priority,
    string Status,
    Guid CreatedBy,
    string Creator,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    string MemberRole);

public sealed record BlackOperationsCreateRequest(
    string Title,
    string Objective,
    string AuthorizedScope,
    string AuthorizationBasis,
    int Priority);

public sealed record BlackOperationsTerminalAuthorizationRequest(string CommandKey, string ScopeFingerprint);

public sealed record BlackOperationsTaskCreateRequest(string Title, string Description, int Priority, Guid? AssignedTo = null, DateTimeOffset? DueAt = null);
public sealed record BlackOperationsMaterialCreateRequest(string Title, string SourceLabel, string SourceReference, string Summary, int Confidence, string Classification, string? Sha256 = null, Guid? SurfaceAssetId = null);
public sealed record BlackOperationsEntityCreateRequest(string Label, string Kind, string Summary, string Classification, int Confidence, string SourceReference = "");
public sealed record BlackOperationsEntityLinkCreateRequest(Guid FromEntity, Guid ToEntity, string Relation, string Explanation, string Classification, int Confidence);
public sealed record BlackOperationsSurfaceAssetCreateRequest(string AssetType, string Identifier, string Details, string ScopeReference, string Classification, int Confidence, string SourceReference = "");
public sealed record BlackOperationsSurfaceAssetRevisionRequest(string Details, string Classification, int Confidence, string SourceReference = "");
public sealed record BlackOperationsShadowDnsRequest(string Domain, string Type, bool ConfirmedExternalLookup);
public sealed record BlackOperationsShadowScheduleRequest(string Domain, string Type, int IntervalMinutes,
    DateTimeOffset ExpiresAt, bool ConfirmedExternalLookup);
public sealed record BlackOperationsShadowCertificateRequest(string Domain, bool ConfirmedExternalLookup);
