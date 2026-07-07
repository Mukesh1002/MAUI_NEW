namespace WorkoutTimers.App.Views;



[QueryProperty("Message", "Mymsg")]
public partial class Settings : ContentPage
{

	

    public Settings()
	{
		InitializeComponent();
	}

    public string Message { get => mymsg.Text; set => mymsg.Text = value; }
}