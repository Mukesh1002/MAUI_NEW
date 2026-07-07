using System.Windows.Input;
using WorkoutTimers.App.Views;

namespace WorkOutApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("MYSettings", typeof(Settings));
            Routing.RegisterRoute("Taskpage", typeof(MyTask));
            Routing.RegisterRoute("NewRegularInterval", typeof(NewRegularInterval));
            Routing.RegisterRoute("NewStaggeredInterval", typeof(NewStaggeredInterval));

            BindingContext = this;

        }


        public ICommand NavigateToSettingsCommand => new Command(async () =>
        {
            await Shell.Current.DisplayAlert("MenuItem", "Settings clicked", "OK");

            await GoToAsync("MYSettings",
                new Dictionary<string, object>()
                {
                    { "Mymsg","Data Navigation done succesfully" } }
                );
             this.FlyoutIsPresented = this.FlyoutBehavior != FlyoutBehavior.Flyout;
        });


        public ICommand MyTaskPageNavigationCommand => new Command(async () =>
        { 
            await GoToAsync("Taskpage");
      
        });
    }
}
