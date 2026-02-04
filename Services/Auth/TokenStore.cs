using Microsoft.Maui.Storage;

namespace EbankApp.Services.Auth;

public class TokenStore
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";

    public async Task SaveAsync(string accessToken, string refreshToken)
    {
        await SecureStorage.SetAsync(AccessTokenKey, accessToken);
        await SecureStorage.SetAsync(RefreshTokenKey, refreshToken);
    }

    public Task ClearAsync()
    {
        SecureStorage.Remove(AccessTokenKey);
        SecureStorage.Remove(RefreshTokenKey);

        return Task.CompletedTask;
    }

    public async Task<bool> HasTokenAsync()
    {
        var token = await SecureStorage.GetAsync(AccessTokenKey);
        return !string.IsNullOrWhiteSpace(token);
    }
}