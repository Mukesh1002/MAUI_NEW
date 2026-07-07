namespace KashFlowPoc2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

           
            Routing.RegisterRoute("cashbook", typeof(KashFlowPoc2.Views.CashbookPage));
            Routing.RegisterRoute("accounts", typeof(KashFlowPoc2.Views.AccountsPage));
            Routing.RegisterRoute("settings", typeof(KashFlowPoc2.Views.TrendsPage));
        }

        private async void OnFlyoutContentTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///cashbook");
        }

        //private async void OnFlyoutContentTapped(object sender, EventArgs e)
        //{
        //    await Shell.Current.GoToAsync("cashbook");
        //}
    }
}
