namespace TradeRiskAPI.Domain.Entities;

/// <summary>
/// Represents a financial trade operation.
/// </summary>
public class Trade
{
    /// <summary>
    /// Trade operation value in dollars.
    /// Must be a positive value.
    /// </summary>
    public decimal Value { get; set; }

    /// <summary>
    /// Client sector ("Public" or "Private").
    /// </summary>
    public string ClientSector { get; set; } = string.Empty;

    /// <summary>
    /// Optional: Client identifier for tracking exposure.
    /// </summary>
    public string? ClientId { get; set; }
}
