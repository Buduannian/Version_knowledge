using System;
using System.IO;
using System.Windows.Forms;
using movecard.Application;
using movecard.Infrastructure.Calibration;
using movecard.Infrastructure.Googol;
using movecard.Infrastructure.Halcon;
using movecard.Infrastructure.Logging;
using movecard.Infrastructure.Persistence;
using WinFormsApplication = System.Windows.Forms.Application;

namespace movecard
{
    internal static class Program
    {
        /// <summary>应用程序的主入口点：组合根。</summary>
        [STAThread]
        private static void Main()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string logDirectory = Path.Combine(baseDirectory, "logs");

            WinFormsApplication.ThreadException += (sender, args) => HandleCrash(logDirectory, args.Exception);
            AppDomain.CurrentDomain.UnhandledException += (sender, args) =>
                HandleCrash(logDirectory, args.ExceptionObject as Exception);

            WinFormsApplication.EnableVisualStyles();
            WinFormsApplication.SetCompatibleTextRenderingDefault(false);

            try
            {
                var settingsStore = new JsonAppSettingsStore(Path.Combine(baseDirectory, "appsettings.json"));
                AppSettings settings = settingsStore.Load();

                var log = new FileLog(logDirectory);
                var motion = new MotionService(new GoogolMotionController(settings.UnitMode), log);
                var calibration = new CalibrationService(
                    new AffineCalibrationSolver(),
                    new JsonCalibrationStore(Path.Combine(baseDirectory, "calibration.json")),
                    log);
                var drawing = new DrawingService(new HalconContourExtractor(), calibration, motion, log);
                var calibrationImport = new CalibrationImportService(new CsvPixelPointStore(), calibration, log);
                var legacyStore = new LegacyHomMatStore(settings.LegacyCalibrationFile);

                var form = new Form1();
                form.Initialize(settings, motion, calibration, drawing, calibrationImport, legacyStore);

                WinFormsApplication.Run(form);
            }
            catch (Exception exception)
            {
                HandleCrash(logDirectory, exception);
            }
        }

        private static void HandleCrash(string logDirectory, Exception exception)
        {
            try
            {
                Directory.CreateDirectory(logDirectory);
                File.AppendAllText(
                    Path.Combine(logDirectory, "crash-" + DateTime.Now.ToString("yyyyMMdd") + ".log"),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + exception + Environment.NewLine);
            }
            catch
            {
                // 崩溃日志写入失败时忽略
            }

            MessageBox.Show(
                exception == null ? "发生未知异常" : exception.Message,
                "程序异常",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
