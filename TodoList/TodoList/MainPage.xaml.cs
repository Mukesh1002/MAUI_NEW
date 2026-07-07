using TodoList.ViewModel;

namespace TodoList
{
    public partial class MainPage : ContentPage
    {
   

        public MainPage(ViewModelMain vm)
        {
            InitializeComponent( );

            BindingContext = vm;
        }

        private void SwipeItem_Clicked(object sender, EventArgs e)
        {
            var swipeItem = sender as SwipeItem;
            var swipeView = swipeItem?.Parent as SwipeView;
            var frame = swipeView?.Content as Frame;

            if (frame != null)
            {
                // Change the background color of the Frame to radium
                frame.BackgroundColor = Color.FromHex("#EDF7FA"); // Radium color hex code
            }
        }
    }

}
