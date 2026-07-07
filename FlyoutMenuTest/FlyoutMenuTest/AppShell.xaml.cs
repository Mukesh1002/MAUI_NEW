

using CommunityToolkit.Mvvm.ComponentModel;

namespace FlyoutMenuTest
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            BindingContext = new AppShellViwModel();


        }



        protected override void OnAppearing()
        {
            base.OnAppearing();

            var viewModel = BindingContext as AppShellViwModel;
            viewModel?.addDynamicflyoutsCommand.Execute(null);
        }

    }
}
