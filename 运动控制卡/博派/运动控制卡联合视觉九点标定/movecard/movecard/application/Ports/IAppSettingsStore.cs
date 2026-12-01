namespace movecard.Application.Ports
{
    /// <summary>应用配置读写。</summary>
    public interface IAppSettingsStore
    {
        AppSettings Load();

        void Save(AppSettings settings);
    }
}
