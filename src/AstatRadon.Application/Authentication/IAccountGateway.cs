using System.Threading;
using System.Threading.Tasks;
using AstatRadon.Core.Models;

namespace AstatRadon.Application.Authentication;

/// <summary>Authentication operations required by the desktop Gateway.</summary>
public interface IAccountGateway
{
    SessionResponse? Session { get; }
    void Restore(SessionResponse? session);
    Task RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task LogoutAsync(CancellationToken ct = default);
    Task RequestResetAsync(string email, CancellationToken ct = default);
    Task ResendAsync(string email, CancellationToken ct = default);
    Task<ProfileResponse> ProfileAsync(CancellationToken ct = default);
}
