using System.Collections.Generic;
using movecard.Application.Contracts;
using movecard.Domain.Geometry;
using movecard.Domain.Motion;

namespace movecard.Application
{
    /// <summary>应用配置。路径由配置文件提供，不再写死在代码里。</summary>
    public sealed class AppSettings
    {
        public CardConnectionSettings Card { get; set; }

        public List<AxisConfig> Axes { get; set; } = new List<AxisConfig>();

        public string CalibrationFile { get; set; } = string.Empty;

        /// <summary>兼容旧版 Halcon 序列化 HomMat2D 文件（只读）。</summary>
        public string LegacyCalibrationFile { get; set; } = string.Empty;

        public string ContourImagePath { get; set; } = string.Empty;

        public string CapturePointFile { get; set; } = string.Empty;

        public string MotionProgramFile { get; set; } = string.Empty;

        /// <summary>Legacy：保持迁移前舍入行为；Exact：物理正确值。</summary>
        public UnitConversionMode UnitMode { get; set; } = UnitConversionMode.Legacy;

        /// <summary>与迁移前一致的默认参数（IP、三轴导程/脉冲、Legacy 模式）。</summary>
        public static AppSettings CreateDefault()
        {
            return new AppSettings
            {
                Card = new CardConnectionSettings("192.168.0.2", 9000, "192.168.0.1", 9000),
                Axes = new List<AxisConfig>
                {
                    new AxisConfig { AxisNo = 1 },
                    new AxisConfig { AxisNo = 2 },
                    new AxisConfig { AxisNo = 3 }
                },
                // 与迁移前一致的路径默认值；M7 改为从配置文件读取
                ContourImagePath = "C:/Users/20765/Desktop/leaf_xld.bmp.tif",
                LegacyCalibrationFile = "C:/Users/20765/Desktop/九点标定",
                UnitMode = UnitConversionMode.Legacy
            };
        }
    }
}
