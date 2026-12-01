using Platfrom.views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Platfrom
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        //启动项目
        protected override Window CreateShell()
        {
            return Container.Resolve<LoginWin>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            
        }
    }

}
