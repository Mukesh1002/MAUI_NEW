using System.Diagnostics;

namespace MauiApp2;

public partial class Controls : ContentPage
{
	public Controls()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		DisplayAlert("The text you have entered is: ", $"{Input1.Text}", "Okay");
    }

    private void sldr_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        sldrlabel.Text = e.NewValue.ToString();
    }
}