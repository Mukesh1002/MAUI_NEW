namespace WorkoutTimers.App.Views;

//[QueryProperty(nameof(Message), nameof(Message))]
public partial class Settings : ContentPage
{
	public Settings()
	{
		InitializeComponent();
		BindingContext = this;
	}
	private string _msg;

	public string Message
	{
		get { return _msg; }
		set { _msg = value;

			OnPropertyChanged(nameof(Message));

		}
	}

}