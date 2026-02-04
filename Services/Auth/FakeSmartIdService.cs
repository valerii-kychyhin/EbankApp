using EbankApp.Core.Models;

namespace EbankApp.Services.Auth;

public class FakeSmartIdService : IFakeSmartIdService
{
    private readonly Dictionary<string, int> _attempts = new();

    public Task<string> StartAsync(string personalCode)
    {
        var sessionId = Guid.NewGuid().ToString();

        _attempts[sessionId] = 0;

        return Task.FromResult(sessionId);
    }

    public Task<SmartIdState> PollAsync(string sessionId)
    {
        if (!_attempts.TryGetValue(sessionId, out var attempts))
        {
            return Task.FromResult(SmartIdState.Failed);
        }

        attempts++;
        _attempts[sessionId] = attempts;

        if (attempts >= 3)
        {
            return Task.FromResult(SmartIdState.Success);
        }

        return Task.FromResult(SmartIdState.Pending);
    }
}