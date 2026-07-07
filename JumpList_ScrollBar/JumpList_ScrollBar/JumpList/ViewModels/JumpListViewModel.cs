using JumpList_ScrollBar.JumpList.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JumpList_ScrollBar.JumpList.ViewModels
{
    public class JumpListViewModel
    {

        public List<Customers> data {  get; set; }

        public List<Customers> Customers { get;}

      

      
        public JumpListViewModel()
        {

            data = new List<Customers>()
    {
        new Customers() { CustomerName = "Amit Kumar", Contact_No = "9876543210" },
        new Customers() { CustomerName = "Anil Mehta", Contact_No = "9876543215" },
        new Customers() { CustomerName = "Arun Sinha", Contact_No = "9876543227" },
        new Customers() { CustomerName = "Ashok Chawla", Contact_No = "9876543220" },
        new Customers() { CustomerName = "Bharat Singh", Contact_No = "9876543230" },
        new Customers() { CustomerName = "Bhavesh Patel", Contact_No = "9876543231" },
        new Customers() { CustomerName = "Bijay Thakur", Contact_No = "9876543232" },
        new Customers() { CustomerName = "Binod Verma", Contact_No = "9876543233" },
        new Customers() { CustomerName = "Chetan Bhagat", Contact_No = "9876543240" },
        new Customers() { CustomerName = "Chirag Kumar", Contact_No = "9876543241" },
        new Customers() { CustomerName = "Chandran Iyer", Contact_No = "9876543242" },
        new Customers() { CustomerName = "Chinmay Joshi", Contact_No = "9876543243" },
        new Customers() { CustomerName = "Deepak Sharma", Contact_No = "9876543250" },
        new Customers() { CustomerName = "Dinesh Kumar", Contact_No = "9876543251" },
        new Customers() { CustomerName = "Dilip Mehta", Contact_No = "9876543252" },
        new Customers() { CustomerName = "Dhananjay Rao", Contact_No = "9876543253" },
        new Customers() { CustomerName = "Eknath Deshmukh", Contact_No = "9876543260" },
        new Customers() { CustomerName = "Eshan Gupta", Contact_No = "9876543261" },
        new Customers() { CustomerName = "Eldrin Pereira", Contact_No = "9876543262" },
        new Customers() { CustomerName = "Edwin Samuel", Contact_No = "9876543263" },
        new Customers() { CustomerName = "Farhan Akhtar", Contact_No = "9876543270" },
        new Customers() { CustomerName = "Firoz Khan", Contact_No = "9876543271" },
        new Customers() { CustomerName = "Fahad Sheikh", Contact_No = "9876543272" },
        new Customers() { CustomerName = "Faizal Patel", Contact_No = "9876543273" },
        new Customers() { CustomerName = "Gautam Adani", Contact_No = "9876543280" },
        new Customers() { CustomerName = "Ganesh Bhat", Contact_No = "9876543281" },
        new Customers() { CustomerName = "Girish Kulkarni", Contact_No = "9876543282" },
        new Customers() { CustomerName = "Gopal Nair", Contact_No = "9876543283" },
        new Customers() { CustomerName = "Harish Rao", Contact_No = "9876543290" },
        new Customers() { CustomerName = "Hemant Patel", Contact_No = "9876543291" },
        new Customers() { CustomerName = "Hitesh Verma", Contact_No = "9876543292" },
        new Customers() { CustomerName = "Hrithik Roshan", Contact_No = "9876543293" },
        new Customers() { CustomerName = "Indrajit Singh", Contact_No = "9876543300" },
        new Customers() { CustomerName = "Ishan Kishan", Contact_No = "9876543301" },
        new Customers() { CustomerName = "Irfan Pathan", Contact_No = "9876543302" },
        new Customers() { CustomerName = "Ishwar Deshmukh", Contact_No = "9876543303" },
        new Customers() { CustomerName = "Jagdish Prasad", Contact_No = "9876543310" },
        new Customers() { CustomerName = "Jaspreet Singh", Contact_No = "9876543311" },
        new Customers() { CustomerName = "Jitendra Kumar", Contact_No = "9876543312" },
        new Customers() { CustomerName = "Jai Prakash", Contact_No = "9876543313" },
        new Customers() { CustomerName = "Kamal Hassan", Contact_No = "9876543320" },
        new Customers() { CustomerName = "Kapil Dev", Contact_No = "9876543321" },
        new Customers() { CustomerName = "Karan Johar", Contact_No = "9876543322" },
        new Customers() { CustomerName = "Krishna Murthy", Contact_No = "9876543323" },
        new Customers() { CustomerName = "Lalit Modi", Contact_No = "9876543330" },
        new Customers() { CustomerName = "Laxman Singh", Contact_No = "9876543331" },
        new Customers() { CustomerName = "Lokesh Jain", Contact_No = "9876543332" },
        new Customers() { CustomerName = "Lalit Kumar", Contact_No = "9876543333" },
        new Customers() { CustomerName = "Manish Pandey", Contact_No = "9876543340" },
        new Customers() { CustomerName = "Mohan Rao", Contact_No = "9876543341" },
        new Customers() { CustomerName = "Mithun Chakraborty", Contact_No = "9876543342" },
        new Customers() { CustomerName = "Murali Vijay", Contact_No = "9876543343" },
        new Customers() { CustomerName = "Nitin Thakur", Contact_No = "9876543350" },
        new Customers() { CustomerName = "Naveen Joshi", Contact_No = "9876543351" },
        new Customers() { CustomerName = "Nilesh Shah", Contact_No = "9876543352" },
        new Customers() { CustomerName = "Narendra Modi", Contact_No = "9876543353" },
        new Customers() { CustomerName = "Om Prakash", Contact_No = "9876543360" },
        new Customers() { CustomerName = "Omkara Shinde", Contact_No = "9876543361" },
        new Customers() { CustomerName = "Ojas Mehta", Contact_No = "9876543362" },
        new Customers() { CustomerName = "Omkar Patil", Contact_No = "9876543363" },
        new Customers() { CustomerName = "Prakash Yadav", Contact_No = "9876543370" },
        new Customers() { CustomerName = "Pankaj Joshi", Contact_No = "9876543371" },
        new Customers() { CustomerName = "Parthiv Patel", Contact_No = "9876543372" },
        new Customers() { CustomerName = "Pavan Kumar", Contact_No = "9876543373" },
        new Customers() { CustomerName = "Qasim Khan", Contact_No = "9876543380" },
        new Customers() { CustomerName = "Qadir Sheikh", Contact_No = "9876543381" },
        new Customers() { CustomerName = "Qaisar Ansari", Contact_No = "9876543382" },
        new Customers() { CustomerName = "Qamar Zaman", Contact_No = "9876543383" },
        new Customers() { CustomerName = "Ravi Verma", Contact_No = "9876543390" },
        new Customers() { CustomerName = "Rajesh Sharma", Contact_No = "9876543391" },
        new Customers() { CustomerName = "Rakesh Malhotra", Contact_No = "9876543392" },
        new Customers() { CustomerName = "Ranjit Singh", Contact_No = "9876543393" },
        new Customers() { CustomerName = "Suresh Patel", Contact_No = "9876543400" },
        new Customers() { CustomerName = "Sunil Gupta", Contact_No = "9876543401" },
        new Customers() { CustomerName = "Sanjay Kapoor", Contact_No = "9876543402" },
        new Customers() { CustomerName = "Suresh Raina", Contact_No = "9876543403" },
        new Customers() { CustomerName = "Tarun Sethi", Contact_No = "9876543410" },
        new Customers() { CustomerName = "Tanmay Bhat", Contact_No = "9876543411" },
        new Customers() { CustomerName = "Tejas Desai", Contact_No = "9876543412" },
        new Customers() { CustomerName = "Tushar Mehta", Contact_No = "9876543413" },
        new Customers() { CustomerName = "Umesh Yadav", Contact_No = "9876543420" },
        new Customers() { CustomerName = "Uday Chopra", Contact_No = "9876543421" },
        new Customers() { CustomerName = "Ujjwal Singh", Contact_No = "9876543422" },
        new Customers() { CustomerName = "Uday Shankar", Contact_No = "9876543423" },
        new Customers() { CustomerName = "Vijay Singh", Contact_No = "9876543430" },
        new Customers() { CustomerName = "Vikas Reddy", Contact_No = "9876543431" },
        new Customers() { CustomerName = "Vivek Naidu", Contact_No = "9876543432" },
        new Customers() { CustomerName = "Vinod Bhat", Contact_No = "9876543433" },
        new Customers() { CustomerName = "Waseem Akhtar", Contact_No = "9876543440" },
        new Customers() { CustomerName = "Wahid Khan", Contact_No = "9876543441" },
        new Customers() { CustomerName = "Wasim Khan", Contact_No = "9876543442" },
        new Customers() { CustomerName = "Waman Joshi", Contact_No = "9876543443" },
        new Customers() { CustomerName = "Xavier Fernandes", Contact_No = "9876543450" },
        new Customers() { CustomerName = "Xander Paul", Contact_No = "9876543451" },
        new Customers() { CustomerName = "Xenia D'Souza", Contact_No = "9876543452" },
        new Customers() { CustomerName = "Xavier D'Costa", Contact_No = "9876543453" },
        new Customers() { CustomerName = "Yash Chopra", Contact_No = "9876543460" },
        new Customers() { CustomerName = "Yuvraj Singh", Contact_No = "9876543461" },
        new Customers() { CustomerName = "Yogesh Kumar", Contact_No = "9876543462" },
        new Customers() { CustomerName = "Yusuf Pathan", Contact_No = "9876543463" },
        new Customers() { CustomerName = "Zakir Hussain", Contact_No = "9876543470" },
        new Customers() { CustomerName = "Zubair Khan", Contact_No = "9876543471" },
        new Customers() { CustomerName = "Zain Ali", Contact_No = "9876543472" },
       

    };

            Customers = data.OrderBy(x => x.CustomerName).ToList();



        }

       

    }




}


// public ObservableCollection<GroupMyModel> GroupedCustomers { get; set; }
//var groupedData = data
//    .GroupBy(c => c.FirstLetter)
//    .Select(g => new GroupMyModel(g.Key, g))
//    .OrderBy(g => g.GroupHeaderName)
//    .ToList();

//GroupedCustomers = new ObservableCollection<GroupMyModel>(groupedData);

