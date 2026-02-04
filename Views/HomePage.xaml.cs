using EbankApp.Services.Security;
using Microsoft.Maui.Controls;

namespace EbankApp.Views;

public partial class HomePage : ContentPage
{
    private readonly IdleTimeoutService _idle;

    public HomePage(IdleTimeoutService idle, BiometricService biometric)
    {
        InitializeComponent();
        _idle = idle;
        _idle.LockTriggered += OnLockTriggered;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine("!!!!HOMEPAGE!!!!: Appearing");
        _idle.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        Console.WriteLine("!!!!HOMEPAGE!!!!: Disappearing");
        _idle.Stop();
    }

    private void OnLockTriggered(object? sender, EventArgs e)
    {
        Console.WriteLine("!!!!HOMEPAGE!!!!: Lock triggered, showing overlay");
        LockOverlay.Show();
        LogoutButton.IsEnabled = false;

        // Подписка на Unlock
        Device.StartTimer(TimeSpan.FromMilliseconds(100), () =>
        {
            if (!_idle.IsLocked)
            {
                LockOverlay.Hide();
                LogoutButton.IsEnabled = true;
                return false;
            }
            return true;
        });
    }

    private async void Logout_Clicked(object sender, EventArgs e)
    {
        _idle.Stop();
        _idle.LockTriggered -= OnLockTriggered;
        await Shell.Current.GoToAsync("//login");
    }
}