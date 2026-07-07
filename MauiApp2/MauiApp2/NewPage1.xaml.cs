
namespace MauiApp2;

public partial class NewPage1 : ContentPage
{
	public NewPage1()
	{
		InitializeComponent();
	}

    private void Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new MainPage());
        
    }
}