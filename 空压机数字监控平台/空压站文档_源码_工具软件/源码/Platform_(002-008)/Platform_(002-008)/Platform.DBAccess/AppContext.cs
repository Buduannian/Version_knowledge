
using Microsoft.EntityFrameworkCore;
using Platform.DataEntities;
using System.IO;

namespace Platform.DBAccess
{
    public class AppContext : DbContext
    {
        /// <summary>
        /// 用户表
        /// </summary>
        public virtual DbSet<SysUserEntity> SysUsers { get; set; }

        /// <summary>
        /// 配置sqlite 连接
        /// </summary>
        /// <param name="optionsBuilder"></param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // 数据库文件路径（通常放在项目的 bin 目录下）
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Platform.db");
            optionsBuilder.UseSqlite($"Data Source={dbPath}");

            // Sqlite数据库的连接字符串
            //string connStr = ConfigurationManager.ConnectionStrings["SqliteConnString"].ConnectionString;
            //optionsBuilder.UseSqlite(connStr);
        }
    }

}
