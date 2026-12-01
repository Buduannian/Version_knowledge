using Platform.Models;
using Platform.Views.DialogWin;
using Prism.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Platform.ViewModels
{
    public class MainUCViewModel : BindableBase, IDialogAware
    {
        public MainUCViewModel()
        {
            //左侧菜单初始化
            InitMenu();
        }
        /// <summary>
        /// 登录成功的用户信息
        /// </summary>
        public SysUserModel LoginUserModel { get; set; } = new SysUserModel();

        #region IDialogAware的实现

        public string Title { get; set; } = "主界面";

        public DialogCloseListener RequestClose { get; set; }

        /// <summary>
        /// 是否可以关闭
        /// </summary>
        /// <returns></returns>
        public bool CanCloseDialog()
        {
            return true;
        }

        /// <summary>
        /// 关闭时
        /// </summary>
        public void OnDialogClosed()
        {

        }

        /// <summary>
        /// 打开时
        /// </summary>
        /// <param name="parameters"></param>
        public void OnDialogOpened(IDialogParameters parameters)
        {
            LoginUserModel = parameters.GetValue<SysUserModel>("LoginUser");
        }
        #endregion

        #region 左侧菜单
        private UserControl _viewFunc;//右侧功能对象

        public UserControl ViewFunc
        {
            get { return _viewFunc; }
            set
            {
                SetProperty(ref _viewFunc, value);
            }
        }

        public List<MenuModel> MenuList { get; set; }

        /// <summary>
        /// 左侧菜单初始化
        /// </summary>
        private void InitMenu()
        {
            MenuList =
                [
                    new MenuModel{  IsSelected=true, MenuName="监控", MenuIcon="\ue639",TargetFunc="MonitorUC"},
                    new MenuModel{  MenuName="趋势", MenuIcon="\ue61a",TargetFunc="TrendUC"},
                    new MenuModel{  MenuName="报警", MenuIcon="\ue60b",TargetFunc="AlarmUC"},
                    new MenuModel{  MenuName="报表", MenuIcon="\ue703",TargetFunc="ReportUC"},
                    new MenuModel{  MenuName="配置", MenuIcon="\ue60f",TargetFunc="SettingsUC"},
                ];

            DoSwitchFunc(MenuList[0]);//默认第一个功能
        }

        //切换功能命令
        public DelegateCommand<MenuModel> SwitchFuncCommand => new DelegateCommand<MenuModel>(DoSwitchFunc);

        /// <summary>
        /// 切换功能
        /// </summary>
        /// <param name="menuModel"></param>
        private void DoSwitchFunc(MenuModel menuModel)
        {
            //1、只针对该功能实现
            //2、代码优化（封装）

            //如果不是管理员，并且不是监控功能
            if (!LoginUserModel.IsAdmin && menuModel.TargetFunc != "MonitorUC")
            {
                MenuList[0].IsSelected = true;//没有权限，默认还是选择监控功能
                RightRemindWin rightRemindWin = new RightRemindWin();
                bool? dialogResult = rightRemindWin.ShowDialog();
                //1、如果用户选择重新登录，执行重新登录
                //2、否则，不处理
                if (dialogResult == true)
                {
                    //重新登录
                    Process.Start("Platform.exe");
                    Application.Current.Shutdown();
                }
            }
            else
            {
                //和之前点击的功能是一样的，就不用再执行
                if (ViewFunc != null && ViewFunc.GetType().Name == menuModel.TargetFunc)
                {
                    return;
                }
                Type type = Assembly.Load("Platform").GetType("Platform.Views.FunctionUC." + menuModel.TargetFunc)!;
                ViewFunc = Activator.CreateInstance(type) as UserControl;
            }
        }
        #endregion
    }
}
