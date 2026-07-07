using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.Windows.Input;
using Maui.BindableProperty.Generator.Core;

namespace KashFlowPoc2
{
    public partial class CustomTabBar : TabBar
    {
        [AutoBindable]
        private ICommand? centerViewCommand;

        [AutoBindable]
        private ImageSource? centerViewImageSource;

        [AutoBindable]
        private string? centerViewText;

        [AutoBindable]
        private bool centerViewVisible;

        [AutoBindable]
        public Color? centerViewBackgroundColor;

        [AutoBindable]
        public Color? centerViewBorderColor;
    }
}
