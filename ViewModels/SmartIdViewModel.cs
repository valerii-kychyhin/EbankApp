using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EbankApp.Core.Models;
using EbankApp.Services.Auth;
using Microsoft.Maui.Controls;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace EbankApp.ViewModels;

public partial class SmartIdViewModel : ObservableObject
{
    private readonly IFakeSmartIdService _smartId;
    private readonly IAuthService _auth;
    private readonly ILogger<SmartIdViewModel> _logger;

    private string _sessionId = string.Empty;
    private CancellationTokenSource? _cts;

    [ObservableProperty] private string status = "Waiting...";
    [ObservableProperty] private bool isBusy;

    public SmartIdViewModel(
        IFakeSmartIdService smartId,
        IAuthService auth,
        ILogger<SmartIdViewModel> logger)
    {
        _smartId = smartId;
        _auth = auth;
        _logger = logger;
    }

    [RelayCommand(CanExecute = nameof(CanStart))]
    public async Task StartAsync()
    {
        IsBusy = true;
        Status = "Starting SmartID...";
        _logger.LogInformation("SmartID start requested");

        _cts = new CancellationTokenSource();

        try
        {
            // Старт SmartID
            _sessionId = await _smartId.StartAsync("123456789");
            _logger.LogInformation("SmartID session started: {SessionId}", _sessionId);

            await PollAsync(_cts.Token);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool CanStart() => !IsBusy;

    private async Task PollAsync(CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                await Task.Delay(1500, ct);

                var state = await _smartId.PollAsync(_sessionId);
                _logger.LogInformation("SmartID poll result: {State}", state);

                switch (state)
                {
                    case SmartIdState.Pending:
                        Status = "Waiting confirmation...";
                        break;

                    case SmartIdState.Success:
                        Status = "Login successful";
                        _logger.LogInformation("SmartID login success");

                        await _auth.LoginAsync();

                        // Навигация на HomePage через Shell
                        await SafeNavigateAsync("//home");
                        return;

                    case SmartIdState.Failed:
                        Status = "Login failed";
                        _logger.LogWarning("SmartID login failed");
                        return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("SmartID polling canceled");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "SmartID polling error");
        }
    }

    public void Cancel()
    {
        _cts?.Cancel();
    }

    [RelayCommand]
    public async Task LogoutAsync()
    {
        _logger.LogInformation("Logout requested");
        await _auth.LogoutAsync();

        // Навигация на SmartIdPage безопасно
        await SafeNavigateAsync("smartid");
    }

    // Безопасная навигация с проверкой Shell
    private async Task SafeNavigateAsync(string route)
    {
        try
        {
            if (Shell.Current != null)
            {
                _logger.LogInformation("Navigating to {Route}", route);
                await Shell.Current.GoToAsync(route);
            }
            else
            {
                _logger.LogWarning("Shell.Current is null, cannot navigate to {Route}", route);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Navigation error to {Route}", route);
        }
    }
}