#if ANDROID
using Android.Content;
using Google.Android.Material.Tabs;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility.Platform.Android;
using Android.Graphics.Drawables;
using Android.Util;
using Android.Views;
using System.Diagnostics;
using Android.Content.Res;
using Android.Widget;
using Microsoft.Maui.Controls.Compatibility.Platform.Android.AppCompat;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls.Platform;
using KashFlowPoc2;

[assembly: ExportRenderer(typeof(TabbedPage), typeof(CustomTabBarRenderer))]

namespace KashFlowPoc2
{
    public class CustomTabBarRenderer : TabbedPageRenderer
    {
        public CustomTabBarRenderer(Context context) : base(context)
        {
            Console.WriteLine("CustomTabBarRenderer constructor called");
        }

        protected override void OnElementChanged(ElementChangedEventArgs<TabbedPage> e)
        {
            base.OnElementChanged(e);
            Console.WriteLine("OnElementChanged called");

            if (GetChildAt(0) is ViewGroup viewGroup && viewGroup.GetChildAt(1) is TabLayout tabLayout)
            {
                Console.WriteLine("TabLayout found");

                tabLayout.SetSelectedTabIndicatorColor(Android.Graphics.Color.Blue);
                tabLayout.SetSelectedTabIndicatorHeight((int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics));

                tabLayout.TabSelected += (sender, args) =>
                {
                    var selectedTab = args.Tab;
                    for (int i = 0; i < tabLayout.TabCount; i++)
                    {
                        var tab = tabLayout.GetTabAt(i);
                        var tabView = tab.View;

                        if (tab == selectedTab)
                        {
                            tabView.Post(() =>
                            {
                                var blueLine = new Android.Views.View(Context)
                                {
                                    LayoutParameters = new LinearLayout.LayoutParams(
                                        ViewGroup.LayoutParams.MatchParent,
                                        (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics)
                                    )
                                    {
                                        Gravity = GravityFlags.Top
                                    },
                                    Background = new ColorDrawable(Android.Graphics.Color.Blue)
                                };

                                ((ViewGroup)tabView).AddView(blueLine);
                                Console.WriteLine("Blue line added to tab");
                            });
                        }
                        else
                        {
                            for (int j = 0; j < ((ViewGroup)tabView).ChildCount; j++)
                            {
                                var child = ((ViewGroup)tabView).GetChildAt(j);
                                if (child is Android.Views.View && ((Android.Views.View)child).Background is ColorDrawable colorDrawable &&
                                    colorDrawable.Color == Android.Graphics.Color.Blue)
                                {
                                    ((ViewGroup)tabView).RemoveView(child);
                                    Console.WriteLine("Blue line removed from tab");
                                }
                            }
                        }
                    }
                };
            }
            else
            {
                Console.WriteLine("TabLayout not found");
            }
        }
    }
}
#endif

//#if ANDROID
//using Android.Content;
//using Google.Android.Material.Tabs;
//using Microsoft.Maui.Controls.Platform.Compatibility;
//using Microsoft.Maui.Controls;
//using Microsoft.Maui.Controls.Compatibility.Platform.Android;
//using Android.Graphics.Drawables;
//using Android.Util;
//using Android.Views;
//using System.Diagnostics;
//using Android.Content.Res;
//using Android.Widget;
//using Microsoft.Maui.Controls.Compatibility.Platform.Android.AppCompat;
//using Microsoft.Maui.Controls.Compatibility;
//using Microsoft.Maui.Controls.Platform;
//using KashFlowPoc2;

//[assembly: ExportRenderer(typeof(TabbedPage), typeof(CustomTabBarRenderer))]

//namespace KashFlowPoc2
//{
//    public class CustomTabBarRenderer : TabbedPageRenderer
//    {
//        public CustomTabBarRenderer(Context context) : base(context)
//        {
//            Console.WriteLine("CustomTabBarRenderer constructor called");
//        }

//        protected override void OnElementChanged(ElementChangedEventArgs<TabbedPage> e)
//        {
//            base.OnElementChanged(e);
//            Console.WriteLine("OnElementChanged called");

//            if (GetChildAt(0) is ViewGroup viewGroup && viewGroup.GetChildAt(1) is TabLayout tabLayout)
//            {
//                Console.WriteLine("TabLayout found");

//                tabLayout.SetSelectedTabIndicatorColor(Android.Graphics.Color.Blue);
//                tabLayout.SetSelectedTabIndicatorHeight((int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics));

//                tabLayout.TabSelected += (sender, args) =>
//                {
//                    var selectedTab = args.Tab;
//                    for (int i = 0; i < tabLayout.TabCount; i++)
//                    {
//                        var tab = tabLayout.GetTabAt(i);
//                        if (tab == selectedTab)
//                        {
//                            var tabView = tab.View;
//                            tabView.Post(() =>
//                            {
//                                var layoutParams = new LinearLayout.LayoutParams(
//                                    ViewGroup.LayoutParams.MatchParent,
//                                    (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics)
//                                );
//                                layoutParams.Gravity = GravityFlags.Top;
//                                var blueLine = new Android.Views.View(Context)
//                                {
//                                    LayoutParameters = layoutParams,
//                                    Background = new ColorDrawable(Android.Graphics.Color.Blue)
//                                };

//                                ((ViewGroup)tabView).AddView(blueLine);
//                                Console.WriteLine("Blue line added to tab");
//                            });
//                        }
//                        else
//                        {
//                            var tabView = tab.View;
//                            for (int j = 0; j < ((ViewGroup)tabView).ChildCount; j++)
//                            {
//                                var child = ((ViewGroup)tabView).GetChildAt(j);
//                                if (child is Android.Views.View && ((Android.Views.View)child).Background is ColorDrawable colorDrawable &&
//                                    colorDrawable.Color == Android.Graphics.Color.Blue)
//                                {
//                                    ((ViewGroup)tabView).RemoveView(child);
//                                    Console.WriteLine("Blue line removed from tab");
//                                }
//                            }
//                        }
//                    }
//                };
//            }
//            else
//            {
//                Console.WriteLine("TabLayout not found");
//            }
//        }
//    }
//}
//#endif


//#if ANDROID
//using Android.Content;
//using Google.Android.Material.Tabs;
//using Microsoft.Maui.Controls.Platform.Compatibility;
//using Microsoft.Maui.Controls;
//using Microsoft.Maui.Controls.Compatibility.Platform.Android;
//using Android.Graphics.Drawables;
//using Android.Util;
//using Android.Views;
//using System.Diagnostics;
//using Android.Content.Res;
//using Android.Widget;
//using Microsoft.Maui.Controls.Compatibility.Platform.Android.AppCompat;
//using Microsoft.Maui.Controls.Compatibility;
//using Microsoft.Maui.Controls.Platform;
//using KashFlowPoc2;

//[assembly: ExportRenderer(typeof(TabbedPage), typeof(CustomTabBarRenderer))]

//namespace KashFlowPoc2
//{

//    public class CustomTabBarRenderer : TabbedPageRenderer
//    {
//        public CustomTabBarRenderer(Context context) : base(context)
//        {
//            Console.WriteLine("CustomTabBarRenderer constructor called");
//        }

//        protected override void OnElementChanged(ElementChangedEventArgs<TabbedPage> e)
//        {
//            base.OnElementChanged(e);
//            Console.WriteLine("OnElementChanged called");

//            if (GetChildAt(0) is ViewGroup viewGroup && viewGroup.GetChildAt(1) is TabLayout tabLayout)
//            {
//                Console.WriteLine("TabLayout found");

//                tabLayout.SetSelectedTabIndicatorColor(Android.Graphics.Color.Blue);
//                tabLayout.SetSelectedTabIndicatorHeight((int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics));

//                tabLayout.TabSelected += (sender, args) =>
//                {
//                    var selectedTab = args.Tab;
//                    for (int i = 0; i < tabLayout.TabCount; i++)
//                    {
//                        var tab = tabLayout.GetTabAt(i);
//                        if (tab == selectedTab)
//                        {
//                            var tabView = tab.View;
//                            tabView.Post(() =>
//                            {
//                                var layoutParams = new LinearLayout.LayoutParams(
//                                    ViewGroup.LayoutParams.MatchParent,
//                                    (int)TypedValue.ApplyDimension(ComplexUnitType.Dip, 4, Resources.DisplayMetrics)
//                                );
//                                layoutParams.Gravity = GravityFlags.Top;
//                                var blueLine = new Android.Views.View(Context)
//                                {
//                                    LayoutParameters = layoutParams,
//                                    Background = new ColorDrawable(Android.Graphics.Color.Blue)
//                                };

//                                ((ViewGroup)tabView).AddView(blueLine);
//                                Console.WriteLine("Blue line added to tab");
//                            });
//                        }
//                        else
//                        {
//                            var tabView = tab.View;
//                            for (int j = 0; j < ((ViewGroup)tabView).ChildCount; j++)
//                            {
//                                var child = ((ViewGroup)tabView).GetChildAt(j);
//                                if (child is Android.Views.View && ((Android.Views.View)child).Background is ColorDrawable colorDrawable &&
//                                    colorDrawable.Color == Android.Graphics.Color.Blue)
//                                {
//                                    ((ViewGroup)tabView).RemoveView(child);
//                                    Console.WriteLine("Blue line removed from tab");
//                                }
//                            }
//                        }
//                    }
//                };
//            }
//            else
//            {
//                Console.WriteLine("TabLayout not found");
//            }
//        }
//    }
//}
//#endif
