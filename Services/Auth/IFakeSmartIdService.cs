using EbankApp.Core.Models;

namespace EbankApp.Services.Auth;

public interface IFakeSmartIdService
{
    Task<string> StartAsync(string personalCode);
    Task<SmartIdState> PollAsync(string sessionId);
}