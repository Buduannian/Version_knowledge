using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
namespace JGVision
{
    public class AppConfig
    {
        static Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
        /// <summary>
        /// 向app写数据
        /// </summary>
        /// <param name="data"></param>
        public void WriteAppConfig(string key, string value)
        {
            if (ExistKey(key))
                config.AppSettings.Settings[key].Value = value;
            else
                config.AppSettings.Settings.Add(key, value);
            config.Save(ConfigurationSaveMode.Full);
        }
        /// <summary>
        /// App是否存在键
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public bool ExistKey(string key)
        {
            
            if (config.AppSettings.Settings.AllKeys.Where(intem => intem.Equals(key)).Count() > 0)
            {
                return true;
            }
            else
                return false;
        }
        /// <summary>
        /// 读取App数据
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public string ReadAppConfig(string key)
        {
            if (key == string.Empty) return "";
            return config.AppSettings.Settings[key].Value;
        }

    }
}
