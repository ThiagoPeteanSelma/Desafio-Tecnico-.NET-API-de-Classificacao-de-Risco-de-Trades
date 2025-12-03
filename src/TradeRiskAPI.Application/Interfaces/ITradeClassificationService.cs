using TradeRiskAPI.Domain.Entities;
using TradeRiskAPI.Domain.Enums;
using TradeRiskAPI.Application.DTOs;

namespace TradeRiskAPI.Application.Interfaces;

/// <summary>
/// Interface for trade risk classification service.
/// Defines contracts for classifying trades and analyzing risk distribution.
/// </summary>
public interface ITradeClassificationService
{
    /// <summary>
    /// Classifies a list of trades based on business rules.
    /// </summary>
    /// <param name="trades">List of trades to classify</param>
    /// <returns>List of risk categories in the same order as input trades</returns>
    /// <exception cref="ArgumentException">Thrown when trades list is invalid</exception>
    List<string> ClassifyTrades(List<Trade> trades);

    /// <summary>
    /// Classifies trades and returns detailed statistical summary.
    /// Optimized for processing up to 100,000 trades efficiently.
    /// </summary>
    /// <param name="trades">List of trades to classify and analyze</param>
    /// <returns>Classification results with statistical summary and processing time</returns>
    /// <exception cref="ArgumentException">Thrown when trades list is invalid</exception>
    ClassificationResult ClassifyTradesWithAnalysis(List<Trade> trades);
}
