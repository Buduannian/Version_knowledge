using Platform.DBAccess;
using Platform.ViewModels;
using Platform.Views;
using Prism.Ioc;
using System.Configuration;
using System.Data;
using System.Windows;

namespace Platform
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            //启动登录界面
            return Container.Resolve<LoginWin>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            ////注册数据访问
            //containerRegistry.Register<IDataAccess,DataAccess>();

            //注册数据访问
            containerRegistry.Register<IDataAccess, DataAccess>();

            //显式注册 LoginWin 对应的 ViewModel
            containerRegistry.Register<LoginWinViewModel>();
            ViewModelLocationProvider.Register<LoginWin, LoginWinViewModel>();
        }
    }

}
