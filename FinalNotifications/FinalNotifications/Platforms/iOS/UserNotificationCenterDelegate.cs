using Foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserNotifications;

namespace FinalNotifications.Platforms.iOS
{
    public class UserNotificationCenterDelegate: UNUserNotificationCenterDelegate
    {
        public UserNotificationCenterDelegate()
        {
        }

        public override void WillPresentNotification(UNUserNotificationCenter center, UNNotification notification, Action<UNNotificationPresentationOptions> completionHandler)
        {
            // Present the notification as alert and play sound while app is in foreground
            completionHandler(UNNotificationPresentationOptions.Alert | UNNotificationPresentationOptions.Sound);
        }

        public override async void DidReceiveNotificationResponse(UNUserNotificationCenter center, UNNotificationResponse response, Action completionHandler)
        {
            var userInfo = response.Notification.Request.Content.UserInfo;

            if (userInfo.ContainsKey(new NSString("targetPage")))
            {
                var targetPage = userInfo["targetPage"]?.ToString();
               
                if (!string.IsNullOrEmpty(targetPage))
                {
                    string route = targetPage;
                    await Shell.Current.GoToAsync(route);
                }
            }

            completionHandler();
        }

    }
}
