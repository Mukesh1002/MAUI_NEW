using Flyout_MainMenu.MVVM.Models;

namespace Flyout_MainMenu
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }


        private async void OnItemTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item is FlyoutModel item && item.TargetType != null)
            {
                await Shell.Current.GoToAsync($"//{item.TargetType.Name}");
            }
        }
    }

}
