using MVVM.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVM.MVVM.ViewModels
{
    public class PersonViewModel
    {
        public Person person { get; set; }
        public Employee employee { get; set; }

        public List<Person> allpeople { get; set; }= new List<Person>();
        public PersonViewModel()
        {
            person = new Person()
            {
                Name="Munna",
                Age=50
            };
            employee = new Employee()
            {
                EmpName = "Mukesh",
                EmpAge = 23
            };

            //allpeople.Add("aa");
            //allpeople.Add("aa");
            //allpeople.Add("aa");
            //allpeople.Add("aa"); 
            //allpeople.Add("aa");


            allpeople.Add(person);
            allpeople.Add(new Person { Name = "ABC", Age = 24 });
            allpeople.Add(new Person { Name = "def", Age = 24 });
            allpeople.Add(new Person { Name = "ABSC", Age = 24 });
            allpeople.Add(new Person { Name = "ABSC", Age = 24 });
            allpeople.Add(new Person { Name = "ABAC", Age = 24 });



        }
    }
}
