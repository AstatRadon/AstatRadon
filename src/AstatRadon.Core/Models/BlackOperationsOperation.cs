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

public sealed record BlackOperationsTaskCreateRequest(string Title, string Description, int Priority, Guid? AssignedTo = null);
