
#if ANDROID
using Android.Content;
using Android.Views;
using Google.Android.Material.BottomNavigation;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using Android.Graphics.Drawables;
using Android.Util;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Android.Widget;
using KashFlowPoc2;
using Microsoft.Maui.Controls.Compatibility;

[assembly: ExportRenderer(typeof(Shell), typeof(CustomShellRenderer))]
namespace KashFlowPoc2
{
    public class CustomShellRenderer : ShellRenderer
    {
        public CustomShellRenderer(Context context) : base(context)
        {
        }

        protected override IShellBottomNavViewAppearanceTracker CreateBottomNavViewAppearanceTracker(ShellItem shellItem)
        {
            return new CustomBottomNavViewAppearanceTracker(this, shellItem);
        }
    }

    public class CustomBottomNavViewAppearanceTracker : ShellBottomNavViewAppearanceTracker
    {
        public CustomBottomNavViewAppearanceTracker(IShellContext shellContext, ShellItem shellItem)
            : base(shellContext, shellItem)
        {
        }

        public override void SetAppearance(BottomNavigationView bottomView, IShellAppearanceElement appearance)
        {
            base.SetAppearance(bottomView, appearance);
            bottomView.SetBackgroundColor(Android.Graphics.Color.White);
            PreAddBlueLines(bottomView);
            SetInitialBlueLineState(bottomView);
            bottomView.SetOnNavigationItemSelectedListener(new CustomNavigationItemSelectedListener(bottomView));
        }

        private void PreAddBlueLines(BottomNavigationView bottomView)
        {
            var menuView = bottomView.GetChildAt(0) as ViewGroup;
            if (menuView != null)
            {
                for (int i = 0; i < menuView.ChildCount; i++)
                {
                    var menuItemView = menuView.GetChildAt(i) as ViewGroup;
                    if (menuItemView != null)
                    {
                        var layoutParams = new LinearLayout.LayoutParams(
                            ViewGroup.LayoutParams.MatchParent,
                            (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, bottomView.Resources.DisplayMetrics)
                        )
                        {
                            Gravity = GravityFlags.Top
                        };

                        var blueLine = new Android.Views.View(bottomView.Context)
                        {
                            LayoutParameters = layoutParams,
                            Background = new ColorDrawable(Android.Graphics.Color.Blue),
                            Visibility = ViewStates.Invisible,
                            Tag = "BlueLineView"
                        };

                        menuItemView.AddView(blueLine);
                    }
                }
            }
        }

        private void SetInitialBlueLineState(BottomNavigationView bottomView)
        {
            var menuView = bottomView.GetChildAt(0) as ViewGroup;
            if (menuView != null && menuView.ChildCount > 0)
            {
                var firstTabItemView = menuView.GetChildAt(0) as ViewGroup;
                if (firstTabItemView != null)
                {
                    for (int j = 0; j < firstTabItemView.ChildCount; j++)
                    {
                        var subChild = firstTabItemView.GetChildAt(j);
                        if (subChild is Android.Views.View blueLineView && blueLineView.Tag != null && blueLineView.Tag.ToString() == "BlueLineView")
                        {
                            blueLineView.Visibility = ViewStates.Visible;
                        }
                    }
                }
            }
        }
    }

    public class CustomNavigationItemSelectedListener : Java.Lang.Object, BottomNavigationView.IOnNavigationItemSelectedListener
    {
        private readonly BottomNavigationView _bottomView;

        public CustomNavigationItemSelectedListener(BottomNavigationView bottomView)
        {
            _bottomView = bottomView;
        }

        public bool OnNavigationItemSelected(IMenuItem item)
        {
            ToggleBlueLines(_bottomView, item);
            return true;
        }

        private void ToggleBlueLines(BottomNavigationView bottomView, IMenuItem selectedItem)
        {
            var menuView = bottomView.GetChildAt(0) as ViewGroup;
            if (menuView != null)
            {
                for (int i = 0; i < menuView.ChildCount; i++)
                {
                    var menuItemView = menuView.GetChildAt(i) as ViewGroup;
                    if (menuItemView != null)
                    {
                        for (int j = 0; j < menuItemView.ChildCount; j++)
                        {
                            var subChild = menuItemView.GetChildAt(j);
                            if (subChild is Android.Views.View blueLineView && blueLineView.Tag != null && blueLineView.Tag.ToString() == "BlueLineView")
                            {
                                // Skip showing blue line for the 5th item (index 4) and beyond
                                if (menuItemView.Id == selectedItem.ItemId && i < 4)
                                {
                                    blueLineView.Visibility = ViewStates.Visible;
                                }
                                else
                                {
                                    blueLineView.Visibility = ViewStates.Invisible;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
#endif

