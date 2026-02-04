namespace EbankApp.Services.Auth;

public class AuthService : IAuthService
{
    private readonly TokenStore _tokenStore;

    public AuthService(TokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    public async Task LoginAsync()
    {
        // Fake tokens (как будто пришли с backend)
        var fakeAccessToken = Guid.NewGuid().ToString();
        var fakeRefreshToken = Guid.NewGuid().ToString();

        await _tokenStore.SaveAsync(fakeAccessToken, fakeRefreshToken);
    }

    public async Task LogoutAsync()
    {
        await _tokenStore.ClearAsync();
    }

    public Task<bool> IsAuthenticatedAsync()
    {
        return _tokenStore.HasTokenAsync();
    }
}