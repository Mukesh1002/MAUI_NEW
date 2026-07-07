using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FlyoutMenuTest
{
    public partial class MenuItems : ObservableObject
    {
        [ObservableProperty]
        public string? title;
        [ObservableProperty]
        public string? icon;        
        [ObservableProperty]
        public string? box;
        [ObservableProperty]
        public bool isDownArrowVisible;
        [ObservableProperty]
        public bool isUpArrowVisible;
        [ObservableProperty]
        public bool isSubMenuVisible;
        [ObservableProperty]
        public string? arrowImageSource;
        [ObservableProperty]
        public bool isArrowVisible;
        [ObservableProperty]
        public List<string>? subMenuItems;
    }

}
