using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JumpList_ScrollBar.JumpList.Models
{
    public class Customers
    {
      
        public string CustomerName { get; set; }

        public string Contact_No { get; set; }

        public string FirstLetter => !string.IsNullOrEmpty(CustomerName) ? CustomerName[0].ToString() : string.Empty;


      
    }

    public class GroupMyModel : ObservableCollection<Customers>
    {
        public string GroupHeaderName { get; set; }

        public GroupMyModel(string groupHeaderName, IEnumerable<Customers> children) : base(children)
        {
            GroupHeaderName = groupHeaderName;
        }
    }

   
}
