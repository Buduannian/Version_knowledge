using System;
using System.IO;
using movecard.Application;
using movecard.Application.Contracts;
using movecard.Domain.Geometry;
using movecard.Infrastructure.Persistence;
using Xunit;

namespace MoveCard.Tests
{
    public class JsonAppSettingsStoreTests
    {
        [Fact]
        public void MissingFile_ReturnsDefaultsAndCreatesFile()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-settings-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "appsettings.json");

            try
            {
                var store = new JsonAppSettingsStore(path);

                AppSettings settings = store.Load();

                Assert.True(File.Exists(path));
                Assert.Equal("192.168.0.2", settings.Card.RemoteIp);
                Assert.Equal(3, settings.Axes.Count);
                Assert.Equal(UnitConversionMode.Legacy, settings.UnitMode);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }

        [Fact]
        public void SaveAndLoad_RoundTrips()
        {
            string directory = Path.Combine(Path.GetTempPath(), "movecard-settings-" + Guid.NewGuid().ToString("N"));
            string path = Path.Combine(directory, "appsettings.json");

            try
            {
                var store = new JsonAppSettingsStore(path);
                AppSettings settings = AppSettings.CreateDefault();
                settings.Card = new CardConnectionSettings("10.0.0.2", 8000, "10.0.0.1", 8001);
                settings.Axes[0].LeadMm = 5.0;
                settings.UnitMode = UnitConversionMode.Exact;
                settings.ContourImagePath = "C:/tmp/contour.bmp";

                store.Save(settings);
                AppSettings loaded = store.Load();

                Assert.Equal("10.0.0.2", loaded.Card.RemoteIp);
                Assert.Equal(8000, loaded.Card.RemotePort);
                Assert.Equal("10.0.0.1", loaded.Card.LocalIp);
                Assert.Equal(8001, loaded.Card.LocalPort);
                Assert.Equal(5.0, loaded.Axes[0].LeadMm);
                Assert.Equal(UnitConversionMode.Exact, loaded.UnitMode);
                Assert.Equal("C:/tmp/contour.bmp", loaded.ContourImagePath);
            }
            finally
            {
                if (Directory.Exists(directory))
                    Directory.Delete(directory, true);
            }
        }
    }
}
