using TradeRiskAPI.Domain.Entities;
using TradeRiskAPI.Domain.Enums;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using TradeRiskAPI.Application.DTOs;
using TradeRiskAPI.Application.Interfaces;

namespace TradeRiskAPI.Application.Services;

/// <summary>
/// Service responsible for classifying trades based on business rules.
/// 
/// Classification Rules:
/// - LOWRISK: value < 1,000,000
/// - MEDIUMRISK: value >= 1,000,000 AND clientSector = "Public"
/// - HIGHRISK: value >= 1,000,000 AND clientSector = "Private"
/// 
/// Design Pattern: Service Layer (Application Service)
/// This service encapsulates the trade classification business logic
/// and provides a clear interface for controllers to consume.
/// </summary>
public class TradeClassificationService : ITradeClassificationService
{
    private readonly ILogger<TradeClassificationService> _logger;

    // Business rule constants - allows easy modification of thresholds
    private const decimal LowRiskThreshold = 1_000_000m;

    public TradeClassificationService(ILogger<TradeClassificationService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Classifies trades according to business rules.
    /// Time complexity: O(n) where n is the number of trades
    /// Space complexity: O(n) for the output list
    /// </summary>
    public List<string> ClassifyTrades(List<Trade> trades)
    {
        ValidateTrades(trades);

        _logger.LogInformation("Starting trade classification for {TradeCount} trades", trades.Count);

        var categories = new List<string>(trades.Count);

        foreach (var trade in trades)
        {
            var category = ClassifySingleTrade(trade);
            categories.Add(category);
        }

        _logger.LogInformation("Trade classification completed successfully");
        return categories;
    }

    /// <summary>
    /// Classifies trades and returns comprehensive statistical analysis.
    /// Optimized for processing large volumes (up to 100k trades).
    /// 
    /// Performance optimizations:
    /// - Single pass through data for classification and aggregation
    /// - Dictionary lookups instead of LINQ for summary aggregation
    /// - Stopwatch for accurate performance measurement
    /// </summary>
    public ClassificationResult ClassifyTradesWithAnalysis(List<Trade> trades)
    {
        ValidateTrades(trades);

        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting trade classification with analysis for {TradeCount} trades", trades.Count);

        var result = new ClassificationResult { Categories = new List<string>(trades.Count) };
        var summary = new Dictionary<string, int>();
        var totalsByCategory = new Dictionary<string, decimal>();
        var clientExposure = new Dictionary<string, Dictionary<string, decimal>>();

        // Initialize dictionaries for all risk categories
        InitializeSummaryStructures(summary, totalsByCategory, clientExposure);

        // Single pass: classify and aggregate statistics
        foreach (var trade in trades)
        {
            var category = ClassifySingleTrade(trade);
            result.Categories.Add(category);

            // Aggregate statistics
            summary[category]++;
            totalsByCategory[category] += trade.Value;

            // Track client exposure if clientId is provided
            if (!string.IsNullOrWhiteSpace(trade.ClientId))
            {
                if (!clientExposure[category].ContainsKey(trade.ClientId))
                {
                    clientExposure[category][trade.ClientId] = 0;
                }
                clientExposure[category][trade.ClientId] += trade.Value;
            }
        }

        stopwatch.Stop();

        // Build summary result
        result.Summary = BuildSummary(summary, totalsByCategory, clientExposure);
        result.ProcessingTimeMs = stopwatch.ElapsedMilliseconds;

        _logger.LogInformation(
            "Trade classification with analysis completed in {ProcessingTimeMs}ms. " +
            "LowRisk: {LowRiskCount}, MediumRisk: {MediumRiskCount}, HighRisk: {HighRiskCount}",
            result.ProcessingTimeMs,
            summary["LOWRISK"],
            summary["MEDIUMRISK"],
            summary["HIGHRISK"]
        );

        return result;
    }

    /// <summary>
    /// Classifies a single trade based on value and client sector.
    /// </summary>
    private string ClassifySingleTrade(Trade trade)
    {
        if (trade.Value < LowRiskThreshold)
        {
            return "LOWRISK";
        }

        // Value >= 1,000,000 - check sector
        if (trade.ClientSector.Equals("Public", StringComparison.OrdinalIgnoreCase))
        {
            return "MEDIUMRISK";
        }

        return "HIGHRISK";
    }

    /// <summary>
    /// Validates trade input for business rule compliance.
    /// </summary>
    private void ValidateTrades(List<Trade> trades)
    {
        if (trades == null)
        {
            throw new ArgumentException("Trades list cannot be null");
        }

        if (trades.Count == 0)
        {
            throw new ArgumentException("Trades list cannot be empty");
        }

        if (trades.Count > 100_000)
        {
            _logger.LogWarning(
                "Trade count {TradeCount} exceeds recommended limit of 100,000. " +
                "Performance may be degraded",
                trades.Count
            );
        }

        foreach (var trade in trades)
        {
            ValidateSingleTrade(trade);
        }
    }

    /// <summary>
    /// Validates a single trade object.
    /// </summary>
    private void ValidateSingleTrade(Trade trade)
    {
        if (trade.Value <= 0)
        {
            throw new ArgumentException("Trade value must be positive");
        }

        if (string.IsNullOrWhiteSpace(trade.ClientSector))
        {
            throw new ArgumentException("Client sector must be specified");
        }

        if (!trade.ClientSector.Equals("Public", StringComparison.OrdinalIgnoreCase) &&
            !trade.ClientSector.Equals("Private", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Invalid client sector: {trade.ClientSector}. Must be 'Public' or 'Private'");
        }
    }

    /// <summary>
    /// Initializes data structures for summary aggregation.
    /// </summary>
    private void InitializeSummaryStructures(
        Dictionary<string, int> summary,
        Dictionary<string, decimal> totalsByCategory,
        Dictionary<string, Dictionary<string, decimal>> clientExposure)
    {
        foreach (var category in new[] { "LOWRISK", "MEDIUMRISK", "HIGHRISK" })
        {
            summary[category] = 0;
            totalsByCategory[category] = 0;
            clientExposure[category] = new Dictionary<string, decimal>();
        }
    }

    /// <summary>
    /// Builds the final summary result from aggregated data.
    /// </summary>
    private Dictionary<string, RiskSummary> BuildSummary(
        Dictionary<string, int> summary,
        Dictionary<string, decimal> totalsByCategory,
        Dictionary<string, Dictionary<string, decimal>> clientExposure)
    {
        var result = new Dictionary<string, RiskSummary>();

        foreach (var category in new[] { "LOWRISK", "MEDIUMRISK", "HIGHRISK" })
        {
            var topClient = clientExposure[category].Count > 0
                ? clientExposure[category].OrderByDescending(x => x.Value).First().Key
                : null;

            result[category] = new RiskSummary
            {
                Count = summary[category],
                TotalValue = totalsByCategory[category],
                TopClient = topClient
            };
        }

        return result;
    }
}
