#if ANDROID
using Plugin.Firebase.CloudMessaging;
#endif
using System;
using System.Threading.Tasks;

namespace EbankApp.Services.Push
{
    public static class PushNotificationService
    {
#if ANDROID
        public static async Task InitAsync()
        {
            try
            {
                var token = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();
                Console.WriteLine($"✅ FCM Token: {token}");
                // TODO: отправь токен на сервер или сохрани для теста
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ FCM ERROR: {ex.Message}");
            }
        }
#endif
    }
}