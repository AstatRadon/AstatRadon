namespace AstatRadon.Core.Models;

public sealed record RegisterRequest(string UserName, string Email, string Password, bool AcceptedTerms);
