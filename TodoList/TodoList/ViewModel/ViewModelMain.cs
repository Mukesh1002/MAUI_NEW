using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoList.ViewModel
{
    
    public partial class ViewModelMain:ObservableObject
    {
        [ObservableProperty] string text;

        [ObservableProperty] List<string> items;

        public ViewModelMain()
        {
            items=new List<string>();
        }

        [RelayCommand]
        void addList()
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                App.Current.MainPage.DisplayAlert("Invalid Input", "Please enter task name", "Okay");
                return;
            }

            items.Add(text);
            Text=string.Empty;

        }

        [RelayCommand]
        void deleteList(string s)
        {
            if (items.Contains(s))
            {
                items.Remove(s);
            }
        }

       

       
    }
}
