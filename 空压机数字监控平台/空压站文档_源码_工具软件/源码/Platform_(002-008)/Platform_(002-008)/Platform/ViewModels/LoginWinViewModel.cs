using Platform.DBAccess;
using Platform.Helper;
using Platform.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platform.ViewModels
{
    /// <summary>
    /// 登录视图模型
    /// </summary>
    public class LoginWinViewModel : BindableBase
    {
        private IDataAccess _dataAccess;//数据访问实例
        public LoginWinViewModel(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;//数据访问实例
        }

        /// <summary>
        /// 登录用户
        /// </summary>
        public SysUserModel SysUser { get; set; } = new SysUserModel { Account = "longma", Password = "123456" };

        #region 登录结果
        private string _loginErrorMsg;

        public string LoginErrorMsg
        {
            get { return _loginErrorMsg; }
            set
            {
                SetProperty(ref _loginErrorMsg, value);//通知
            }
        }
        #endregion

        #region 登录
        public DelegateCommand LoginCommand => new DelegateCommand(DoLogin);

        /// <summary>
        /// 执行登录
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        private void DoLogin()
        {
            if (string.IsNullOrEmpty(SysUser.Account) || string.IsNullOrEmpty(SysUser.Password))
            {
                LoginErrorMsg = "账号和密码不能为空";
                return;
            }

            string md5Pwd = Md5Hepler.ComputeMD5Hash(SysUser.Password);//md5处理
            var loginUser = _dataAccess.Login(SysUser.Account, md5Pwd);
            if (loginUser == null)
            {
                LoginErrorMsg = "账号或密码错误";
            }
        }
        #endregion
    }
}
