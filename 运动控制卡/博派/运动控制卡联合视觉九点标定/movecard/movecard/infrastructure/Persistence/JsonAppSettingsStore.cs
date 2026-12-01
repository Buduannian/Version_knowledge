using System;
using System.IO;
using movecard.Application;
using movecard.Application.Ports;
using movecard.Domain.Errors;
using Newtonsoft.Json;

namespace movecard.Infrastructure.Persistence
{
    /// <summary>appsettings.json：首次运行写入默认值，之后以文件为准。</summary>
    internal sealed class JsonAppSettingsStore : IAppSettingsStore
    {
        private readonly string _path;

        public JsonAppSettingsStore(string path)
        {
            _path = path ?? throw new ArgumentNullException(nameof(path));
        }

        public AppSettings Load()
        {
            if (!File.Exists(_path))
            {
                AppSettings defaults = AppSettings.CreateDefault();
                try
                {
                    Save(defaults);
                }
                catch
                {
                    // 无法写盘时仍使用默认值启动
                }

                return defaults;
            }

            try
            {
                AppSettings settings = JsonConvert.DeserializeObject<AppSettings>(File.ReadAllText(_path));
                if (settings == null)
                    throw new ConfigurationException("配置文件内容为空：" + _path, string.Empty, _path);

                return settings;
            }
            catch (ConfigurationException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new ConfigurationException("读取配置文件失败：" + _path, string.Empty, _path, exception);
            }
        }

        public void Save(AppSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            try
            {
                string directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllText(_path, JsonConvert.SerializeObject(settings, Formatting.Indented));
            }
            catch (Exception exception)
            {
                throw new ConfigurationException("保存配置文件失败：" + _path, string.Empty, _path, exception);
            }
        }
    }
}
