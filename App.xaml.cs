using EbankApp.Services.Push;
using EbankApp.Services.Security;
#if ANDROID
using Plugin.Firebase.CloudMessaging;
using EbankApp.Platforms.Android;
#endif
namespace EbankApp;

public partial class App : Application
{
    // Статические свойства для глобального доступа
    public static BiometricService BiometricService { get; private set; } = null!;
    public static IdleTimeoutService IdleTimeoutService { get; private set; } = null!;

    public App()
    {
        InitializeComponent();

        // Создаем сервисы один раз
        BiometricService = new BiometricService();
        IdleTimeoutService = new IdleTimeoutService(BiometricService);

#if ANDROID
Task.Run(() => PushNotificationService.InitAsync());
#endif


        MainPage = new AppShell();        // Устанавливаем стартовую страницу
        MainPage = new AppShell();
    }

    protected override void OnSleep()
    {
        base.OnSleep();
        Console.WriteLine("!!!!APP!!!!: App is going to background");

        // Принудительно вызываем блокировку
        IdleTimeoutService.ForceLock();
    }

    protected override void OnResume()
    {
        base.OnResume();
        Console.WriteLine("!!!!APP!!!!: App resumed");

        // Сбрасываем таймер при возврате в приложение
        IdleTimeoutService.Reset();
    }
}