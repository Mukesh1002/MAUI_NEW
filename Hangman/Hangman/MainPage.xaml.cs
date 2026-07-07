using System.ComponentModel;
using System.Diagnostics;

namespace Hangman
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        int count = 0;
        private List<char> charList1=new List<char>();

        public List<char> charList
        {
            get => charList1; set
            {
                charList1 = value;
                OnPropertyChanged();
            }
        }

        public MainPage()
        {
            InitializeComponent();
            charList.AddRange("abcdefghijklmnopqrstuvwxyz");
            BindingContext = this;
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
           var btn=sender as Button;

            Debug.WriteLine(btn.Text);
            
        }
    }

}
