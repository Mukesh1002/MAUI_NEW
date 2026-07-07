using FinalNotifications.Platforms.iOS;
using Firebase.CloudMessaging;
using Firebase.Core;
using Foundation;
using UIKit;
using UserNotifications;

namespace FinalNotifications
{
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate, IUNUserNotificationCenterDelegate, IMessagingDelegate
    {
        public object completionhandler { get; private set; }
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
        {
            Firebase.Core.App.Configure(new Options("1:265671806240:ios:e9cb0f2dd9e42284169b45", "265671806240")
            {
                ApiKey = "AIzaSyBuuX10QnXA_fHa_6CRI3o90brMxPZmFMg",
                ProjectId = "notifications-b8629",
                BundleId = "com.companyname.FinalNotifications",
                StorageBucket = "notifications-b8629.appspot.com",
                DatabaseUrl = "https://notifications-b8629.firebaseio.com/",
                ClientId = "265671806240-0b8j5q2v1c3f4g7k6h4j5q2v1c3f4g7k.apps.googleusercontent.com",
            });

            if (UIDevice.CurrentDevice.CheckSystemVersion(10, 0))
            {
                var authOptions = UNAuthorizationOptions.Alert | UNAuthorizationOptions.Badge | UNAuthorizationOptions.Sound;
                UNUserNotificationCenter.Current.RequestAuthorization(authOptions, (granted, error) =>
                {
                    Console.WriteLine(granted);
                });

                UNUserNotificationCenter.Current.Delegate = new UserNotificationCenterDelegate();

                Messaging.SharedInstance.AutoInitEnabled = true;
                Messaging.SharedInstance.Delegate = this;
            }
            UIApplication.SharedApplication.RegisterForRemoteNotifications();

            return base.FinishedLaunching(application, launchOptions);
        }

        //[Export("userNotificationCenter:didReceiveNotificationResponse:withCompletionHandler:")]
        //public void DidReceiveRemoteNotification(UIApplication application, NSDictionary userInfo, Action<UIBackgroundFetchResult> completionHandler)
        //{
        //    // Handle notification when received
        //}

        [Export("messaging:didReceiveRegistrationToken:")]
        public void DidReceiveRegistrationToken(Messaging messaging, string fcmToken)
        {
            if (Preferences.ContainsKey("DeviceToken"))
            {
                Preferences.Remove("DeviceToken");
            }
            Preferences.Set("DeviceToken", fcmToken);

            App.Current.MainPage.DisplayAlert("Device Token", fcmToken, "OK");
        }
    }
}
