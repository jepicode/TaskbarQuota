using System;
using System.IO;
using TaskbarQuota;
using Xunit;

namespace TaskbarQuota.Tests;

public sealed class WidgetDisplayModeSettingsTests
{
    [Theory]
    [InlineData(0, WidgetDisplayMode.BarsOnly)]
    [InlineData(1, WidgetDisplayMode.PercentagesOnly)]
    [InlineData(2, WidgetDisplayMode.BarsAndPercentages)]
    [InlineData(3, WidgetDisplayMode.Compact)]
    public void ReloadDisplayModeForTesting_LoadsPersistedMode(int persistedValue, WidgetDisplayMode expected)
    {
        string path = Path.Combine(AppStorage.AppDataDirectory, "widget-display-mode.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string? previous = File.Exists(path) ? File.ReadAllText(path) : null;
        WidgetDisplayMode previousMode = WidgetSettingsService.Current;
        try
        {
            File.WriteAllText(path, persistedValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
            WidgetSettingsService.ReloadDisplayModeForTesting();

            Assert.Equal(expected, WidgetSettingsService.Current);
        }
        finally
        {
            if (previous is null)
                File.Delete(path);
            else
                File.WriteAllText(path, previous);
            WidgetSettingsService.Apply(previousMode);
            WidgetSettingsService.ReloadDisplayModeForTesting();
        }
    }
    [Fact]
    public void Apply_Compact_PersistsAndRaisesChanged()
    {
        string path = Path.Combine(AppStorage.AppDataDirectory, "widget-display-mode.txt");
        string? previous = File.Exists(path) ? File.ReadAllText(path) : null;
        WidgetDisplayMode previousMode = WidgetSettingsService.Current;
        int changes = 0;
        void OnChanged(object? sender, EventArgs args) => changes++;
        try
        {
            WidgetSettingsService.Changed += OnChanged;
            WidgetSettingsService.Apply(WidgetDisplayMode.Compact);

            Assert.Equal(WidgetDisplayMode.Compact, WidgetSettingsService.Current);
            Assert.Equal("3", File.ReadAllText(path));
            Assert.Equal(1, changes);
        }
        finally
        {
            WidgetSettingsService.Changed -= OnChanged;
            if (previous is null)
                File.Delete(path);
            else
                File.WriteAllText(path, previous);
            WidgetSettingsService.Apply(previousMode);
            WidgetSettingsService.ReloadDisplayModeForTesting();
        }
    }
}
