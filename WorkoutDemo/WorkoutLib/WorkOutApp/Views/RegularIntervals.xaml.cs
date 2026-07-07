using WorkoutTimers.Lib.ViewModels;

namespace WorkoutTimers.App.Views;

public partial class RegularIntervals : ContentPage
{
	public RegularIntervals(RegularIntervalsModel model)
	{
		InitializeComponent();
		BindingContext = model;
		model.RefreshIntervalsCommand.Execute(null);
	}
}