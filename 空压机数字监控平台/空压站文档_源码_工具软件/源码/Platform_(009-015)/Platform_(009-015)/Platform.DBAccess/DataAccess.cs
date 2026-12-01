using Platform.DataEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Platform.DBAccess
{
    /// <summary>
    /// 数据库访问操作
    /// </summary>
    public class DataAccess: IDataAccess
    {
        AppContext appContext=new AppContext();

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name="account">账号</param>
        /// <param name="pwd">密码(密文)</param>
        /// <returns></returns>
        public SysUserEntity? Login(string account, string pwd)
        {
            return appContext.SysUsers.FirstOrDefault(u=>u.Account== account && u.Password== pwd);
        }
    }
}
