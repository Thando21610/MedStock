namespace MedStock.Application.Common.Abstractions;

public static class CachePolicy
{
    public static readonly TimeSpan ProductCatalogue = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan ReferenceData = TimeSpan.FromHours(1);
    public static readonly TimeSpan Locations = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan UiConfiguration = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan DashboardSummary = TimeSpan.FromMinutes(1);
    public static readonly TimeSpan ReplenishmentSuggestions = TimeSpan.FromMinutes(1);
}
