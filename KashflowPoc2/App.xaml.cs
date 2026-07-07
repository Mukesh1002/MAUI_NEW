//using KashFlowPoc2;

//namespace KashflowPoc2
//{
//    public partial class App : Application
//    {
//        public App()
//        {
//            InitializeComponent();

//            MainPage = new TabbedPage
//            {
//                Children =
//            {
//                new ContentPage { Title = "Home", IconImageSource = "home.png", Content = new Label { Text = "Home" } },
//                new ContentPage { Title = "Home", IconImageSource = "home.png", Content = new Label { Text = "Wallet" } },
//                new ContentPage { Title = "Home", IconImageSource = "home.png", Content = new Label { Text = "Analytics" } },
//                new ContentPage { Title = "Home", IconImageSource = "home.png", Content = new Label { Text = "Settings" } }
//            }
//            };
//        }
//    }
//}

using KashFlowPoc2;

namespace KashflowPoc2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}
