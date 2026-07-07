

using System.ComponentModel;

namespace WorkoutTimers.Lib.ViewModels
{
    public class SettingsModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

		private int defaultReps;

		public int DefaultReps
		{
			get { return defaultReps; }
			set { defaultReps = value;
				if(value != defaultReps)
				{
					OnPropertyChanged(nameof(DefaultReps));
				}
			}
		}

		private void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));	
		}

	}
}
