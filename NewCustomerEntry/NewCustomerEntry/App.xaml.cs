using Microsoft.Maui.Platform;
using NewCustomerEntry.handlers;

namespace NewCustomerEntry
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("MzM1ODUwNUAzMjM2MmUzMDJlMzBSeGt0QTBWS0Q4Vm5YMWZocUFTcjR1ellucTlIVXk1bEtSa2dMMGJNOENzPQ==");


            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping(nameof(BorderlessEntry), (handler, view) =>
            {
                if (view is BorderlessEntry)
                {
                    #if __ANDROID__
                    handler.PlatformView.SetBackgroundColor(Colors.Transparent.ToPlatform());
                   #elif __IOS__
                                   handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
                   #elif WINDOWS
                               handler.PlatformView.FontWeight = Microsoft.UI.Text.FontWeights.Thin;
                   #endif
                }
            });


            MainPage = new MainPage();
        }
    }
}
