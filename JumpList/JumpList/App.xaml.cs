using JumpList.MVVM.ViewModels;
using JumpList.MVVM.Views;

namespace JumpList
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ContactsView();
        }
    }
}
