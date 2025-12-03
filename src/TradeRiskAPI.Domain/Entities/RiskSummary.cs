namespace TradeRiskAPI.Domain.Entities;

/// <summary>
/// Represents statistical summary for a risk category.
/// </summary>
public class RiskSummary
{
    /// <summary>
    /// Number of trades in this risk category.
    /// </summary>
    public int Count { get; set; }

    /// <summary>
    /// Total aggregated value of all trades in this category.
    /// </summary>
    public decimal TotalValue { get; set; }

    /// <summary>
    /// Client ID with the highest exposure in this category.
    /// </summary>
    public string? TopClient { get; set; }
}
