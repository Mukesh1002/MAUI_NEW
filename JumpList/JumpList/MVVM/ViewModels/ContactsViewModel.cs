using CommunityToolkit.Mvvm.ComponentModel;
using JumpList.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JumpList.MVVM.ViewModels
{
    public partial class ContactsViewModel: ObservableObject
    {
        [ObservableProperty]

        public ObservableCollection<GroupContacts> dataCollection;
        public List<string> AlphabetList;

        public async Task InitialSetup()
        {
            AlphabetList = new();
            var data = await GetDataFromApi();
            var sorted = from item in data
                         orderby item.Contact_Name
                         group item by item.Contact_Name[0].ToString().ToUpperInvariant() into itemGroup
                         select itemGroup;

           

            List<char> alphabetList = new List<char>();

            for (char c = 'A'; c <= 'Z'; c++)
            {
                alphabetList.Add(c);
            }

            foreach(var item in sorted)
            {
                Debug.WriteLine(item.ToString());
            }
            

            var dataGroup = new List<CustomerContacts>();

            foreach (var item in sorted)
            {
                AlphabetList.Add(item.Key);

                dataGroup.Add(new CustomerContacts()
                {
                    Contact_Name = item.Key,
                  
                });

                dataGroup.AddRange(item.ToList());
            }

            var collection = new ObservableCollection<GroupContacts>()
        {
            new GroupContacts("Categories", dataGroup)
        };
            DataCollection = collection;
        }

        private async Task<IEnumerable<CustomerContacts>> GetDataFromApi()
        {
            // get your data here.
            await Task.Delay(1000);
            var data = new List<CustomerContacts>()
        {
        new CustomerContacts(){ Contact_Name = "Amit Kumar", Contact_No = "9876543210"},
        new CustomerContacts(){ Contact_Name = "Rajesh Sharma", Contact_No = "9876543211"},
        new CustomerContacts(){ Contact_Name = "Vijay Singh", Contact_No = "9876543212"},
        new CustomerContacts(){ Contact_Name = "Suresh Patel", Contact_No = "9876543213"},
        new CustomerContacts(){ Contact_Name = "Ravi Verma", Contact_No = "9876543214"},
        new CustomerContacts(){ Contact_Name = "Anil Mehta", Contact_No = "9876543215"},
        new CustomerContacts(){ Contact_Name = "Sunil Gupta", Contact_No = "9876543216"},
        new CustomerContacts(){ Contact_Name = "Pankaj Joshi", Contact_No = "9876543217"},
        new CustomerContacts(){ Contact_Name = "Vikas Reddy", Contact_No = "9876543218"},
        new CustomerContacts(){ Contact_Name = "Manoj Desai", Contact_No = "9876543219"},
        new CustomerContacts(){ Contact_Name = "Ashok Chawla", Contact_No = "9876543220"},
        new CustomerContacts(){ Contact_Name = "Sanjay Kapoor", Contact_No = "9876543221"},
        new CustomerContacts(){ Contact_Name = "Rakesh Malhotra", Contact_No = "9876543222"},
        new CustomerContacts(){ Contact_Name = "Ajay Bansal", Contact_No = "9876543223"},
        new CustomerContacts(){ Contact_Name = "Nitin Thakur", Contact_No = "9876543224"},
        new CustomerContacts(){ Contact_Name = "Prakash Yadav", Contact_No = "9876543225"},
        new CustomerContacts(){ Contact_Name = "Vivek Naidu", Contact_No = "9876543226"},
        new CustomerContacts(){ Contact_Name = "Arun Sinha", Contact_No = "9876543227"},
        new CustomerContacts(){ Contact_Name = "Dinesh Kumar", Contact_No = "9876543228"},
        new CustomerContacts(){ Contact_Name = "Harish Rao", Contact_No = "9876543229"},

        };

            return data;
        }


    }
}
