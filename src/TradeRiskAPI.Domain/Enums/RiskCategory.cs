namespace TradeRiskAPI.Domain.Enums;

/// <summary>
/// Represents the risk categories for trade classification.
/// </summary>
public enum RiskCategory
{
    /// <summary>
    /// Low risk trades (value < 1,000,000)
    /// </summary>
    LowRisk,

    /// <summary>
    /// Medium risk trades (value >= 1,000,000 and public sector)
    /// </summary>
    MediumRisk,

    /// <summary>
    /// High risk trades (value >= 1,000,000 and private sector)
    /// </summary>
    HighRisk
}
