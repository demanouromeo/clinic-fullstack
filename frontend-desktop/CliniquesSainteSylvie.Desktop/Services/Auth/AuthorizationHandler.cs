using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using CommunityToolkit.Mvvm.Messaging;

namespace CliniquesSainteSylvie.Desktop.Services.Auth;

/// <summary>
/// Attaches "Authorization: Bearer &lt;token&gt;" to every outgoing request using whatever
/// ISessionService.CurrentToken is *at send time* (not cached at handler-construction time),
/// so a login/logout during the app's lifetime is picked up immediately.
///
/// Also watches for 401 responses on requests that carried a token — that's a mid-session
/// expiry/revocation, not an anonymous-endpoint rejection (e.g. a bad /desktop/login attempt
/// never had a token attached, so it's correctly left alone here).
/// </summary>
public sealed class AuthorizationHandler(ISessionService session) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = session.CurrentToken;
        var attachedToken = false;

        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            attachedToken = true;
        }

        var response = await base.SendAsync(request, cancellationToken);

        if (attachedToken && response.StatusCode == HttpStatusCode.Unauthorized)
        {
            WeakReferenceMessenger.Default.Send(new SessionExpiredMessage());
        }

        return response;
    }
}
