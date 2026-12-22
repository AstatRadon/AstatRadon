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
