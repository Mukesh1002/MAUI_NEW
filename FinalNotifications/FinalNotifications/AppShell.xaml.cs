namespace FinalNotifications
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(NavigatedPage), typeof(NavigatedPage));
        }
    }
}
