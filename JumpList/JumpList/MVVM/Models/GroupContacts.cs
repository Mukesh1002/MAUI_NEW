using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JumpList.MVVM.Models
{
    public class GroupContacts:ObservableCollection<CustomerContacts>
    {
        public string GroupHeaderName { get; set; }

        public GroupContacts(string groupHeaderName, IEnumerable<CustomerContacts> children) : base(children)
        {
            GroupHeaderName = groupHeaderName;
        }
    }
}
