using System;

namespace AstatRadon.Core.Models;

public sealed record Note(
    string Id,
    string Title,
    string Content,
    bool Pinned,
    bool Favorite,
    DateTimeOffset UpdatedAt,
    string Kind = "Note",
    string Status = "Open",
    string Priority = "Normal",
    string Tags = "");
