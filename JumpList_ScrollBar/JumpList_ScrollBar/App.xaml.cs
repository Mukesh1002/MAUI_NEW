using JumpList_ScrollBar.JumpList;


namespace JumpList_ScrollBar
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new JumpListView();
        }
    }
}
