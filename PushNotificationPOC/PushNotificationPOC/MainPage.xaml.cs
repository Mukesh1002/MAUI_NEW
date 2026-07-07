using Plugin.LocalNotification;
using Plugin.LocalNotification.EventArgs;

namespace PushNotificationPOC
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

            LocalNotificationCenter.Current.NotificationActionTapped += OnNotificationActionTapped;
        }

        private void OnNotificationActionTapped(NotificationActionEventArgs e)
        {
            if (e.IsTapped)
            {
                DisplayAlert("Notification Tapped", e.Request.Description, "OK");
            }
            if(e.IsDismissed)
            {
                DisplayAlert("Notification Dismissed", e.Request.Description, "OK");
            }
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            var request = new NotificationRequest
            {
                NotificationId = 100,
                Title = "Test for Push Notificartion",
                Subtitle = "On click it will open app", 
                Description = "On click It will open app with this data sent", // Returning data when tapped on notification.
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = DateTime.Now.AddSeconds(5),
                    NotifyRepeatInterval = TimeSpan.FromDays(1)
                }
            };

            LocalNotificationCenter.Current.Show(request);
        }
    }

}
