using CommunityToolkit.Maui.Alerts;
using System.Diagnostics;

namespace ColorGenerator
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        string hexcolor;
        public void SetColor(Color color)
        {
            Debug.WriteLine(color.ToString());
            rndmbtn.BackgroundColor = color;
            container.BackgroundColor = color;
            hexcolor = color.ToHex();
            hexvalue.Text = hexcolor;
        }

        private void greenslider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            var red = redslider.Value;
            var blue = blueslider.Value;
            var green = greenslider.Value;

            Color color = Color.FromRgb(red, green, blue);

            SetColor(color);
        }

        private void blueslider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            var red = redslider.Value;
            var blue = blueslider.Value;
            var green = greenslider.Value;


            Color color = Color.FromRgb(red, green, blue);

            SetColor(color);
        }

        private void redslider_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            var red = redslider.Value;
            var blue = blueslider.Value;
            var green = greenslider.Value;


            Color color = Color.FromRgb(red, green, blue);

            SetColor(color);
        }

        private void rndmbtn_Clicked(object sender, EventArgs e)
        {
            Random r=new Random();

            Color color = Color.FromRgb(r.Next(0, 265), r.Next(0, 265), r.Next(0, 265));
            SetColor(color);
        }

        private async void copybtn_Clicked(object sender, EventArgs e)
        {
            await Clipboard.SetTextAsync(hexcolor);

            var toast = Toast.Make("Copied!", CommunityToolkit.Maui.Core.ToastDuration.Short, 12);

            await toast.Show();
        }
    }

}
