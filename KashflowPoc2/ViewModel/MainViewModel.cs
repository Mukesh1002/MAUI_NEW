using System.Windows.Input;
using Microsoft.Maui.Controls;
using KashFlowPoc2.Views;
//using Windows.UI.Text.Core;

namespace KashFlowPoc2.ViewModel
{
    public class MainViewModel : BindableObject
    {
        public ICommand CenterViewCommand { get; }

        public MainViewModel()
        {
          //  CenterViewCommand = new Command(ShowBottomSheet);
        }

        //private void ShowBottomSheet()
        //{
        //    var bottomSheetContents = new BottomSheetContent();
        //    bottomSheetContents.HasHandle = true; 
        //    bottomSheetContents.ShowAsync();
        //    bottomSheetContents.HandleColor = Colors.Black;
        //   // bottomSheetContents.IsCancelable = true;
        //}
    }
}
