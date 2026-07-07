using BMI_Caluclator.MVVM.ViewsModel;

namespace BMI_Caluclator.MVVM.Views;

public partial class BMI_View : ContentPage
{
	public BMI_View()
	{
		InitializeComponent();

		BindingContext = new BMI_ViewsModel();
	}
}