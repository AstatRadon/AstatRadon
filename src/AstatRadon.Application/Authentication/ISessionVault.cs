using System.Threading.Tasks;
using AstatRadon.Core.Models;

namespace AstatRadon.Application.Authentication;

/// <summary>Secure, platform-specific persistence for an optional remembered session.</summary>
public interface ISessionVault
{
    Task<SessionResponse?> LoadAsync();
    Task SaveAsync(SessionResponse? session);
}
