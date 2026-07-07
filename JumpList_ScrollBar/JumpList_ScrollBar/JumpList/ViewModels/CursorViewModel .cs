using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace JumpList_ScrollBar.JumpList.ViewModels
{


    public class CursorViewModel : INotifyPropertyChanged
    {
        private Rect _selectedCharacterPosition;
        public Rect SelectedCharacterPosition
        {
            get => _selectedCharacterPosition;
            set
            {
                if (_selectedCharacterPosition != value)
                {
                    _selectedCharacterPosition = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

}
