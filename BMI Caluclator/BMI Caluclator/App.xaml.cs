using BMI_Caluclator.MVVM.Views;

namespace BMI_Caluclator
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new BMI_View();
        }
    }
}
