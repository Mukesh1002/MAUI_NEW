using Android.App;
using Android.Content.PM;
using Android.Content;
using Android.OS;
using Plugin.Firebase.CloudMessaging;
using AndroidX.Core.App;
using AndroidX.Core.Content;

namespace NotificationPOC
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        internal static readonly string Channel_ID = "TestChannel";
        internal static readonly int NotificationID = 101;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            if (ContextCompat.CheckSelfPermission(this, Android.Manifest.Permission.PostNotifications) == Permission.Denied)
            {
                ActivityCompat.RequestPermissions(this, new String[] { Android.Manifest.Permission.PostNotifications }, 1);
            }
            CreateNotificationChannel();
            ProcessNotificationIntent(Intent);
        }

        protected override void OnNewIntent(Intent intent)
        {
            base.OnNewIntent(intent);
            if (intent.Extras != null)
            {
                foreach (var key in intent.Extras.KeySet())
                {
                    if (key == "NavigationID")
                    {
                        string idValue = intent.Extras.GetString(key);
                        if (Preferences.ContainsKey("NavigationID"))
                            Preferences.Remove("NavigationID");

                        Preferences.Set("NavigationID", idValue);
                    }
                }
            }
            ProcessNotificationIntent(intent);
        }

        private void CreateNotificationChannel()
        {
            if (OperatingSystem.IsOSPlatformVersionAtLeast("android", 26))
            {
                var channel = new NotificationChannel(Channel_ID, "Test Notification Channel", NotificationImportance.High);
                channel.SetShowBadge(true);
                var notificationManager = (NotificationManager)GetSystemService(Android.Content.Context.NotificationService);
                notificationManager.CreateNotificationChannel(channel);
            }
        }

        private void ProcessNotificationIntent(Intent intent)
        {
            if (intent?.Extras == null) return;

            var targetPage = intent.GetStringExtra("targetPage"); // e.g., "InvoiceDetails"
            var invoiceId = intent.GetStringExtra("invoiceId");

            if (!string.IsNullOrEmpty(targetPage))
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    string route = targetPage;
                    await Shell.Current.GoToAsync(targetPage);
                });
            }
        }
    }
}
