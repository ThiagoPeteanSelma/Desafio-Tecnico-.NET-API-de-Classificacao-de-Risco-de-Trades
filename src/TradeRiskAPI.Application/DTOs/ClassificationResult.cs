using TradeRiskAPI.Domain.Entities;
using TradeRiskAPI.Domain.Enums;

namespace TradeRiskAPI.Application.DTOs;

/// <summary>
/// Represents the result of trade classification with detailed analysis.
/// </summary>
public class ClassificationResult
{
    /// <summary>
    /// List of risk categories for each trade in the same order as input.
    /// </summary>
    public List<string> Categories { get; set; } = new();

    /// <summary>
    /// Statistical summary grouped by risk category.
    /// </summary>
    public Dictionary<string, RiskSummary> Summary { get; set; } = new();

    /// <summary>
    /// Processing time in milliseconds.
    /// Useful for performance monitoring.
    /// </summary>
    public long ProcessingTimeMs { get; set; }
}
