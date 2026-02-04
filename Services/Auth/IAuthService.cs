namespace EbankApp.Services.Auth;

public interface IAuthService
{
    Task LoginAsync();
    Task LogoutAsync();
    Task<bool> IsAuthenticatedAsync();
}