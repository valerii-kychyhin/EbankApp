using Plugin.Fingerprint;
using Plugin.Fingerprint.Abstractions;

namespace EbankApp.Services.Security;

public class BiometricService
{
    public async Task<bool> IsBiometricAvailableAsync()
    {
        try
        {
            return await CrossFingerprint.Current.IsAvailableAsync(
                allowAlternativeAuthentication: true
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!!!!BIOMETRIC!!!!: IsAvailable error: {ex}");
            return false;
        }
    }

    public async Task<bool> AuthenticateAsync(string reason = "Authenticate to continue")
    {
        var config = new AuthenticationRequestConfiguration(
            "EbankApp",
            reason
        )
        {
            CancelTitle = "Cancel",
            FallbackTitle = "Use device PIN",
            AllowAlternativeAuthentication = true
        };

        try
        {
            Console.WriteLine("!!!!BIOMETRIC!!!!: Starting AuthenticateAsync");

            var result = await CrossFingerprint.Current.AuthenticateAsync(config);

            Console.WriteLine($"!!!!BIOMETRIC!!!!: Authenticated = {result.Authenticated}");
            return result.Authenticated;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!!!!BIOMETRIC!!!!: Auth error: {ex}");
            return false;
        }
    }
}