
using CommunityToolkit.Maui.Alerts;
using Toast = CommunityToolkit.Maui.Alerts.Toast;

namespace SplitApp
{
    public partial class MainPage : ContentPage
    {
        
       
        public MainPage()
        {
            InitializeComponent();
        }

        double tip = 0;
        private void BillAmount_Completed(object sender, EventArgs e)
        {
            subTotal.Text=BillAmount.Text;

            SplitBill();
        }

        private  void SplitBill()
        {
            {
                if (!string.IsNullOrEmpty(BillAmount.Text) && double.TryParse(BillAmount.Text, out double bill) &&
                    !string.IsNullOrEmpty(Persons.Text) && double.TryParse(Persons.Text, out double totalPersons) &&
                    totalPersons > 0)
                {
                    double tipAmount = bill * (tip / 100);
                    tipAmount = Math.Round(tipAmount, 2);
                    TipValue.Text = "$" + tipAmount.ToString();

                    double totalBillValue = bill + tipAmount;
                    double perPersonValue = totalBillValue / totalPersons;
                    perPersonValue = Math.Round(perPersonValue, 2);

                    PerPersonLabel.Text = "$" + perPersonValue.ToString();
                }
                else
                {
                    DisplayAlert("Invalid Input", "Please enter valid bill amount and number of persons", "Ok");
                    BillAmount.Text = "";
                }
            }

        }

        private void tip_10_prcnt_Clicked(object sender, EventArgs e)
        {
            tip = 10;
            SplitBill();
        }

        private void tip_15_prcnt_Clicked(object sender, EventArgs e)
        {
            tip = 15;
            SplitBill();
        }

        private void tip_20_prcnt_Clicked(object sender, EventArgs e)
        {
            tip = 20;
            SplitBill();
        }

        private void Slider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(BillAmount.Text) && int.TryParse(BillAmount.Text, out int billAmount) && billAmount > 0)
            {
                if (sender is Slider slider)
                {
                    // Round the value to two decimal places
                    double roundedValue = Math.Round(slider.Value, 2);
                    tip = roundedValue;

                    // Ensure SliderValuelabel is not null
                    if (SliderValuelabel != null)
                    {
                        SliderValuelabel.Text = "TIP :" + tip + "%";
                    }

                    SplitBill();
                }
            }
            else
            {
                tip = 0;
            }
        }


        private void MinusPerson_Clicked(object sender, EventArgs e)
        {
            int number = int.Parse(Persons.Text);

            if(number > 1)
            {
                number = number - 1;
            }
            else
            {
                var toast = Toast.Make("Minimum Limit Reached", CommunityToolkit.Maui.Core.ToastDuration.Short, 10);
                toast.Show();
            }
            Persons.Text = number.ToString();

            SplitBill();
        }

        private void PlusPersons_Clicked(object sender, EventArgs e)
        {
            int number = int.Parse(Persons.Text);

            if (number < 15)
            {
                number = number + 1;
            }
            else
            {
                var toast = Toast.Make("Maximum Limit Reached", CommunityToolkit.Maui.Core.ToastDuration.Short, 10);
                toast.Show();
            }
            Persons.Text = number.ToString();

            SplitBill();

        }
    }

}
