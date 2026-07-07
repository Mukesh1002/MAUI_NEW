using JumpList.MVVM.Models;
using JumpList.MVVM.ViewModels;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace JumpList.MVVM.Views
{
    public partial class ContactsView : ContentPage
    {

        ContactsViewModel _vm = new ContactsViewModel();
        public ContactsView()
        {
            InitializeComponent();

            BindingContext = _vm;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _vm.InitialSetup();
            CreateAlphabetList();
        }

        private void CreateAlphabetList()
        {
            var collectionSeries = CollectionSeries.ItemsSource as ObservableCollection<GroupContacts>;
            //    GridAlphabetList.RowDefinitions = Rows.Define(_vm.AlphabetList.Select(x => GridLength.Auto).ToArray());
            for (int i = 0; i < _vm.AlphabetList.Count; i++)
            {
                var label = new Label()
                {
                    Text = _vm.AlphabetList[i],
                    TextColor = Color.FromArgb("#09BFEF"),
                    HorizontalTextAlignment = TextAlignment.Center,
                    FontSize = 12,
                    FontFamily = "OpenSansSemibold",
                    Padding = new Thickness(0, 3)
                };

                var labelTapped = new TapGestureRecognizer() { Command = new Command<string>(AlphabetTapped), CommandParameter = _vm.AlphabetList[i].ToUpper() };

                label.GestureRecognizers.Add(labelTapped);

                GridAlphabetList.Children.Add(label);
            }
        }

        private void AlphabetTapped(string text)
        {
            try
            {
                var collectionSeries = CollectionSeries.ItemsSource as ObservableCollection<GroupContacts>;
                foreach (var group in collectionSeries)
                {
                    var item = group.FirstOrDefault(x => x.Contact_Name.Equals(text));
                    if (item is not null)
                    {
                        CollectionSeries.ScrollTo(item, null, ScrollToPosition.Start, true);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
