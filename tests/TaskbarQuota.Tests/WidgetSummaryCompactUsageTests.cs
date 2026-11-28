using TaskbarQuota.Controls;
using TaskbarQuota.Usage;

namespace TaskbarQuota.Tests;

public class WidgetSummaryCompactUsageTests
{
    [Theory]
    [InlineData(WidgetDisplayMode.BarsOnly, false)]
    [InlineData(WidgetDisplayMode.PercentagesOnly, false)]
    [InlineData(WidgetDisplayMode.BarsAndPercentages, false)]
    [InlineData(WidgetDisplayMode.Compact, true)]
    public void CompactPresentation_IsEnabledOnlyForTheOptInMode(WidgetDisplayMode mode, bool expected)
        => Assert.Equal(expected, WidgetSummary.IsCompactPresentation(mode));

    [Fact]
    public void MaximumConsumedPercent_UsesHighestIncludedSessionOrWeeklyWindow()
    {
        var usage = new UsageSnapshot(new RateWindow(34)).WithSecondary(new RateWindow(82));

        Assert.True(WidgetSummary.TryGetMaximumConsumedPercent(ProviderId.Claude, usage, out var maximum));
        Assert.Equal(82, maximum);
    }

    [Fact]
    public void MaximumConsumedPercent_SkipsMissingPrimaryAndExcludedOrNonFiniteWindows()
    {
        var usage = new UsageSnapshot(new RateWindow(91))
        {
            HasPrimaryWindow = false,
            Secondary = new RateWindow(double.NaN),
        };

        Assert.False(WidgetSummary.TryGetMaximumConsumedPercent(ProviderId.Codex, usage, out _));

        usage.Secondary = new RateWindow(40) { IsIncluded = false };
        Assert.False(WidgetSummary.TryGetMaximumConsumedPercent(ProviderId.Codex, usage, out _));
    }

    [Fact]
    public void MaximumConsumedPercent_IncludesAntigravityModelWindowsAndSafelyIgnoresMissingModels()
    {
        var usage = new UsageSnapshot(new RateWindow(12))
        {
            Secondary = new RateWindow(35),
            ModelSpecific = new RateWindow(64),
            Monthly = new RateWindow(20),
        };
        usage.ExtraRateWindows.Add(new NamedRateWindow("model-argon", "Argon Weekly", new RateWindow(91)));

        Assert.True(WidgetSummary.TryGetMaximumConsumedPercent(ProviderId.Antigravity, usage, out var maximum));
        Assert.Equal(91, maximum);

        var noModelWindows = new UsageSnapshot(new RateWindow(18));
        Assert.True(WidgetSummary.TryGetMaximumConsumedPercent(ProviderId.Antigravity, noModelWindows, out maximum));
        Assert.Equal(18, maximum);
    }
}
