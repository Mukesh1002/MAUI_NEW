using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TodoList.ViewModel
{

   // [AddINotifyPropertyChangedInterface]
   //public class MainViewModel 
   // {
   //     public string Text { get; set; }

   //     public List<string> Items { get; set; }= new List<string>();


   //     public ICommand addList => new Command(() =>
   //     {
   //         if(string.IsNullOrWhiteSpace(Text)) return;

   //         Items.Add(Text);
   //         Text = "";
   //     });

   //     public ICommand deleteList => new Command<string>((s) =>
   //     {
            
   //         if (Items.Contains(s))
   //         {
   //             Items.Remove(s);
   //         }
   //     });

       
   // }

    
}
