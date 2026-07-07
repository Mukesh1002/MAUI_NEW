using Microsoft.Maui.Controls;
using System;
using The49.Maui.BottomSheet;

namespace KashFlowPoc2.Views
{
    public partial class BottomSheetContent :BottomSheet
    {
        public BottomSheetContent()
        {
            InitializeComponent();
            var tapGestureRecognizer = new TapGestureRecognizer();
            tapGestureRecognizer.Tapped += OnBackgroundTapped;
            this.GestureRecognizers.Add(tapGestureRecognizer);
        }

        private async void OnOptionSelected(object sender, EventArgs e)
        {
            var button = sender as Button;
            button.BackgroundColor = Colors.Gray; // Highlight selected option

            // Perform the necessary action based on the selected option
            // ...

            // Optionally, you can navigate to a specific page or handle any logic here
            // ...

            await Task.Delay(500); // Delay to show the highlight
            this.DismissAsync(); // Close the BottomSheet
        }


        private async void OnBackgroundTapped(object sender, EventArgs e)
        {
            this.DismissAsync();
        }

      


        private async void OnCloseButtonClicked(object sender, EventArgs e)
        {
            this.DismissAsync();// Close the BottomSheet
        }
    }
}

//using Microsoft.Maui.Controls;
//using The49.Maui.BottomSheet;

//namespace KashFlowPoc2.Views
//{
//    public partial class BottomSheetContent : BottomSheet
//    {
//        public BottomSheetContent()
//        {
//            InitializeComponent();
//        }

//        private void OnCloseButtonClicked(object sender, EventArgs e)
//        {

//            this.DismissAsync();


//        }
//    }
//}
