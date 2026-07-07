using System;

namespace QuoteGenerator
{
    public partial class MainPage : ContentPage
    {
       

        public MainPage()
        {
            InitializeComponent();
        }

        private void genrateBtn_Clicked(object sender, EventArgs e)
        {
            Random random=new Random();

            var startcolor = System.Drawing.Color.FromArgb(
                random.Next(0,256), random.Next(0, 256), random.Next(0, 256)
                );


            var endcolor = System.Drawing.Color.FromArgb(
                random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)
                );


            var colors = ColorUtility.ColorControls.GetColorGradient(startcolor , endcolor , 6 );

            float offset =.0f;
            var stops = new GradientStopCollection();
            foreach (var c in colors)
            {
                stops.Add(new GradientStop(Color.FromArgb(c.Name), offset));
                offset += .2f;
            }

            var gradient = new LinearGradientBrush(stops, new Point(0, 0), new Point(1, 1));

            background.Background= gradient;
        }
    }

}
