using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace FlyoutMenuTest
{
    public partial class AppShellViwModel:ObservableObject
    {
        public AppShellViwModel()
        {
            LoadMenuItems();
            addDynamicflyouts();
        }

        #region Fields

        [ObservableProperty]
        private string username = "Hello,Dave";

        [ObservableProperty]
        private bool isSalesSubMenuVisible;

        [ObservableProperty]
        private bool isSalesDownArrowVisible = true;

        [ObservableProperty]
        private bool isSalesUpArrowVisible;

        [ObservableProperty]
        private bool isSalesBox;

        [ObservableProperty]
        private bool isPurchaseSubMenuVisible;

        [ObservableProperty]
        private bool isPurchaseDownArrowVisible = true;

        [ObservableProperty]
        private bool isPurchaseUpArrowVisible;

        [ObservableProperty]
        private bool isPurchaseBox;


        [ObservableProperty]
        private List<MenuItems> menuItems = new List<MenuItems>();

        #endregion
        private void LoadMenuItems()
        {
            MenuItems = new List<MenuItems>
            {
                new MenuItems
                {
                    Title = "Sales",
                    Icon = "sales",
                    Box="transparent",
                    IsDownArrowVisible = IsSalesDownArrowVisible,
                    IsUpArrowVisible = IsSalesUpArrowVisible,
                    IsSubMenuVisible = IsSalesSubMenuVisible,
                    SubMenuItems = new List<string> { "Customers", "Quotes", "Sales Invoice", "Quick Invoice", "IRIS Pay" },
                    ArrowImageSource = "downarrow",
                    IsArrowVisible = true
                },
                new MenuItems
                {
                    Title = "Purchases",
                    Icon = "purchases",
                     Box="transparent",
                    IsDownArrowVisible = IsSalesDownArrowVisible,
                    IsUpArrowVisible = IsSalesUpArrowVisible,
                    IsSubMenuVisible = IsSalesSubMenuVisible,
                    SubMenuItems = new List<string> { "Suppliers", "Purchase Orders", "Purchase Invoice", "Quick Invoice", "Quick Purchase Invoice" },
                    ArrowImageSource = "downarrow",
                    IsArrowVisible = true
                },
                new MenuItems
                {
                    Title = "Banking",
                    Icon = "banking",
                    Box="transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Mileage",
                    Icon = "mileage",
                   Box="transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Journals",
                    Icon = "journals",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Taxes",
                    Icon = "taxes",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Apps",
                    Icon = "apps",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Help and FAQs",
                    Icon = "help",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Settings",
                    Icon = "settings",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
                new MenuItems
                {
                    Title = "Logout",
                    Icon = "signout",
                    Box = "transparent",
                    IsDownArrowVisible = false,
                    IsUpArrowVisible = false,
                    IsSubMenuVisible = false,
                    SubMenuItems = null,
                    ArrowImageSource = null,
                    IsArrowVisible = false
                },
            };
        }


        [RelayCommand]
        public void addDynamicflyouts()
        {
            if (Shell.Current == null)
            {
                Console.WriteLine("Shell.Current is null.");
                return;
            }

            Shell.Current.Items.Clear();
            foreach (var item in MenuItems)
            {
                var shellItem = new ShellItem { Title = item.Title, Icon = item.Icon ,
                    ClassId=item.arrowImageSource  , 
                    StyleId = item.Box, };
                shellItem.Items.Add(new ShellContent
                {
                    Content = new ContentPage() 
                });

                Shell.Current.Items.Add(shellItem);
            }
        }

        private Dictionary<string, bool> _menuItemStates = new Dictionary<string, bool>();

        [RelayCommand]
        private void ToggleDynamicMenuItems(string title)
        {
            var shellItem = Shell.Current.Items.FirstOrDefault(item => item.Title == title);
            var menuItem = MenuItems.FirstOrDefault(item => item.Title == title);

            if (shellItem == null || menuItem == null || menuItem.subMenuItems == null || menuItem.subMenuItems.Count == 0)
                return;

            int index = Shell.Current.Items.IndexOf(shellItem);
            bool shouldExpand = !_menuItemStates.ContainsKey(title) || !_menuItemStates[title];

            Shell.Current.FlyoutIsPresented = true;

            if (shouldExpand)
            {
                
                AddShellContentItems(index, menuItem.subMenuItems,shellItem);
               

            }
            else
            {
                RemoveShellContentItems(menuItem.subMenuItems,shellItem);
             
            }

            _menuItemStates[title] = shouldExpand;
        }

        private void AddShellContentItems(int index, List<string> subMenuItems,ShellItem shellItem)
        {
            for (int i = 0; i < subMenuItems.Count; i++)
            {
                var flyoutMenuItem = subMenuItems[i];
                var shellContent = new MenuItem
                {
                    Text = flyoutMenuItem,
                    BindingContext = flyoutMenuItem
                };
                Shell.Current.Items.Insert(index + 1 + i, shellContent);
                
            }
            shellItem.StyleId = "#1b69b9";
            shellItem.ClassId = "uparrow";
        }

        private void RemoveShellContentItems(List<string> subMenuItems, ShellItem shellItem)
        {
            for (int i = subMenuItems.Count - 1; i >= 0; i--)
            {
                var flyoutMenuItem = subMenuItems[i];

                var shellContentToRemove = shellItem.Items.FirstOrDefault(item => item.Title == flyoutMenuItem);

                if (shellContentToRemove != null)
                {
                    shellItem.Items.Remove(shellContentToRemove);
                }
            }
            shellItem.StyleId = "transparent";
            shellItem.ClassId = "downarrow";
        }



        [RelayCommand]

        public void Tap()
        {
            
        }
    

}
}

