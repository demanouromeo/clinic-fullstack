namespace CliniquesSainteSylvie.Desktop.Services.Auth;

/// <summary>
/// Published via WeakReferenceMessenger when an authenticated request comes back 401 mid-session.
/// ShellViewModel subscribes to clear the session and navigate back to LoginView.
/// </summary>
public sealed class SessionExpiredMessage;
