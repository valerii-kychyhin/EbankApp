using System;
using Microsoft.Maui.Dispatching;

namespace EbankApp.Services.Security;

public class IdleTimeoutService
{
    private readonly BiometricService _biometricService;
    private readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);
    private DateTime _lastActivity;
    private bool _isRunning;
    private bool _stopRequested;

    public bool IsLocked { get; private set; } = false;

    public event EventHandler? LockTriggered;

    public IdleTimeoutService(BiometricService biometricService)
    {
        _biometricService = biometricService;
        _lastActivity = DateTime.UtcNow;
    }

    public void Start()
    {
        if (_isRunning) return;
        _isRunning = true;
        _stopRequested = false;

        Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Timer started");

        Device.StartTimer(TimeSpan.FromSeconds(1), TimerTick);
    }

    public void Stop()
    {
        _stopRequested = true;
        _isRunning = false;
        Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Timer stopped");
    }

    public void Reset()
    {
        _lastActivity = DateTime.UtcNow;
        Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Timer reset");
    }

    public void ForceLock()
    {
        if (IsLocked) return;

        Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: ForceLock triggered");
        TriggerLock();
    }

    private bool TimerTick()
    {
        if (!_isRunning || _stopRequested) return false;

        var idleTime = DateTime.UtcNow - _lastActivity;

        if (idleTime >= _timeout && !IsLocked)
        {
            Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Idle timeout reached");
            TriggerLock();
        }

        return true;
    }

    private void TriggerLock()
    {
        IsLocked = true;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            LockTriggered?.Invoke(this, EventArgs.Empty);

            if (!await _biometricService.IsBiometricAvailableAsync())
            {
                Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Biometric not available");
                return;
            }

            Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Starting biometric auth");
            var ok = await _biometricService.AuthenticateAsync("Authenticate to unlock");

            if (ok)
            {
                Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Biometric auth successful");
                Unlock();
            }
            else
            {
                Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Biometric auth failed");
                // оставляем блокировку активной, пока не пройдёт биометрия
                TriggerLock(); // рекурсивно ждём успешную аутентификацию
            }
        });
    }

    private void Unlock()
    {
        IsLocked = false;
        Reset();
        Console.WriteLine("!!!!IDLETIMEOUTSERVICE!!!!: Unlocked, timer restarted");
    }
}