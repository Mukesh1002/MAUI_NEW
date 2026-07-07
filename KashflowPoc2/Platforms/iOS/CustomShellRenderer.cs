#if IOS || MACCATALYST
using System;
using CoreGraphics;
using Foundation;
using UIKit;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Platform;
using Microsoft.Maui.Controls.Platform.Compatibility;
using Microsoft.Maui.Controls.Handlers.Compatibility;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Hosting;
using KashFlowPoc2;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Platform;
using KashFlowPoc2.Views;

[assembly: ExportRenderer(typeof(Shell), typeof(CustomShellRenderer))]
namespace KashFlowPoc2
{
    public class CustomShellRenderer : ShellRenderer
    {
        protected override IShellItemRenderer CreateShellItemRenderer(ShellItem item)
        {
            return new CustomShellItemRenderer(this)
            {
                ShellItem = item
            };
        }
    }

    internal class CustomShellItemRenderer : ShellItemRenderer
    {
        UIButton? middleView;


        private readonly Dictionary<string, string> _menuTitleToRouteMap = new Dictionary<string, string>
        {
            { "Home", nameof(CashbookPage) },
            { "Accounts", nameof(AccountsPage) },
            { "Plus", nameof(TrendsPage) }
        };


        public CustomShellItemRenderer(IShellContext context) : base(context)
        {
        }

        public override void ViewWillLayoutSubviews()
        {
            base.ViewWillLayoutSubviews();
            if (View is not null && ShellItem is CustomTabBar { CenterViewVisible: true } tabbar)
            {
                if (middleView is not null)
                {
                    middleView.RemoveFromSuperview();
                }

                if (middleView is null)
                {
                    var image = tabbar.CenterViewImageSource?.ToUIImage();

                    middleView = new UIButton(UIButtonType.Custom);
                    middleView.BackgroundColor = tabbar.CenterViewBackgroundColor?.ToPlatform();
                    middleView.SetTitle(tabbar.CenterViewText, UIControlState.Normal);
                    middleView.Frame = new CGRect(CGPoint.Empty, new CGSize(70, 70));
                    if (image != null)
                    {
                        middleView.SetImage(image, UIControlState.Normal);
                        middleView.Frame = new CGRect(CGPoint.Empty, image.Size);
                    }

                    middleView.AutoresizingMask = UIViewAutoresizing.FlexibleRightMargin |
                                                  UIViewAutoresizing.FlexibleLeftMargin |
                                                  UIViewAutoresizing.FlexibleBottomMargin;
                    middleView.Layer.CornerRadius = middleView.Frame.Width / 2;
                    middleView.Layer.MasksToBounds = true;

                    middleView.TouchUpInside += (sender, e) =>
                    {
                        tabbar.CenterViewCommand?.Execute(null);
                    };
                }

                middleView.Center = new CGPoint(View.Bounds.GetMidX(), TabBar.Frame.Top - middleView.Frame.Height / 2);

                View.AddSubview(middleView);
            }
        }
    }

    internal static class ImageSourceExtensions
    {
        public static UIImage? ToUIImage(this ImageSource imageSource)
        {
            UIImage? image = null;
            if (imageSource is FileImageSource fileImageSource)
            {
                image = UIImage.FromFile(fileImageSource.File);
            }
            else if (imageSource is StreamImageSource streamImageSource)
            {
                streamImageSource.Stream(System.Threading.CancellationToken.None).ContinueWith(t =>
                {
                    if (t.IsCompleted)
                    {
                        using (var stream = t.Result)
                        {
                            if (stream != null)
                            {
                                var data = NSData.FromStream(stream);
                                image = UIImage.LoadFromData(data);
                            }
                        }
                    }
                }).Wait();
            }

            return image;
        }
    }
}
#endif
