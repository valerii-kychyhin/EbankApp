using CommunityToolkit.Maui;
using EbankApp.Services.Auth;
using EbankApp.Services.Security;
using EbankApp.ViewModels;
using EbankApp.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;

namespace EbankApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Auth
        builder.Services.AddSingleton<TokenStore>();
        builder.Services.AddSingleton<IFakeSmartIdService, FakeSmartIdService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();

        // Security
        builder.Services.AddSingleton<BiometricService>();
        builder.Services.AddSingleton<IdleTimeoutService>();
        builder.Services.AddSingleton<LockScreenOverlay>();

        // Shell
        builder.Services.AddSingleton<AppShell>();

        // ViewModels
        builder.Services.AddTransient<SmartIdViewModel>();
        builder.Services.AddTransient<HomeViewModel>();

        // Pages
        builder.Services.AddTransient<SmartIdPage>();
        builder.Services.AddTransient<HomePage>();

        // Lifecycle
        builder.ConfigureLifecycleEvents(events =>
        {
#if ANDROID
            events.AddAndroid(android =>
            {
                android.OnPause(_ =>
                {
                    using var scope = builder.Services.BuildServiceProvider();
                    var idle = scope.GetRequiredService<IdleTimeoutService>();
                    idle.ForceLock();
                    Console.WriteLine("!!!!LIFECYCLE!!!!: Android paused, force lock triggered");
                });

                android.OnResume(_ =>
                {
                    Console.WriteLine("!!!!LIFECYCLE!!!!: Android resumed");
                    // Не делаем Reset(), таймер и блокировка остаются
                });
            });
#endif

#if IOS
            events.AddiOS(ios =>
            {
                ios.DidEnterBackground(_ =>
                {
                    using var scope = builder.Services.BuildServiceProvider();
                    var idle = scope.GetRequiredService<IdleTimeoutService>();
                    MainThread.BeginInvokeOnMainThread(() => idle.ForceLock());
                    Console.WriteLine("!!!!LIFECYCLE!!!!: iOS background, lock triggered");
                });

                ios.WillEnterForeground(_ =>
                {
                    Console.WriteLine("!!!!LIFECYCLE!!!!: iOS foreground");
                    // Таймер продолжает работать
                });
            });
#endif
        });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}