using Flyout_MainMenu.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyout_MainMenu.MVVM.ViewModels
{
    public class FlyoutViewModel
    {
      
            public ObservableCollection<FlyoutModel> MenuItems { get; set; }

            public FlyoutViewModel()
            {
                MenuItems = new ObservableCollection<FlyoutModel>(new[]
                {
                new FlyoutModel { Title = "Home", TargetType = typeof(MainPage) },
                new FlyoutModel
                {
                    Title = "Purchases",
                    SubMenuItems = new List<FlyoutModel>
                    {
                        new FlyoutModel { Title = "Suppliers", TargetType = typeof(MainPage) },
                        new FlyoutModel { Title = "Purchase Invoices", TargetType = typeof(MainPage) },
                        new FlyoutModel { Title = "Mileage", TargetType = typeof(MainPage) }
                    }
                },
                // Add other main menu items here
            });
            }
        }
    }
