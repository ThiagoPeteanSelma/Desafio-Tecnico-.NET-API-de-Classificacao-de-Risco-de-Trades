using TradeRiskAPI.Domain.Entities;
using TradeRiskAPI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace TradeRiskAPI.Web.Controllers;

/// <summary>
/// API controller for trade risk classification.
/// 
/// Endpoints provide trade classification functionality with support for
/// basic classification and comprehensive statistical analysis.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TradesController : ControllerBase
{
    private readonly ITradeClassificationService _classificationService;
    private readonly ILogger<TradesController> _logger;

    public TradesController(ITradeClassificationService classificationService, ILogger<TradesController> logger)
    {
        _classificationService = classificationService ?? throw new ArgumentNullException(nameof(classificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Classifies a list of trades based on risk criteria.
    /// 
    /// Endpoint: POST /api/trades/classify
    /// 
    /// Business Rules:
    /// - LOWRISK: value less than 1,000,000
    /// - MEDIUMRISK: value >= 1,000,000 AND public sector client
    /// - HIGHRISK: value >= 1,000,000 AND private sector client
    /// </summary>
    /// <param name="trades">List of trades to classify</param>
    /// <returns>Classification result with risk categories</returns>
    /// <response code="200">Successfully classified trades</response>
    /// <response code="400">Invalid input data (empty list, null values, invalid sector)</response>
    /// <response code="500">Server error during classification</response>
    [HttpPost("classify")]
    [ProducesResponseType(typeof(TradeClassificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public IActionResult Classify([FromBody] List<Trade> trades)
    {
        try
        {
            _logger.LogInformation("Received classification request for {TradeCount} trades", trades?.Count ?? 0);

            var categories = _classificationService.ClassifyTrades(trades);

            var response = new TradeClassificationResponse
            {
                Categories = categories
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Validation error in classification: {Error}", ex.Message);
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during trade classification");
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while processing your request" });
        }
    }

    /// <summary>
    /// Classifies trades and returns comprehensive statistical analysis.
    /// 
    /// Endpoint: POST /api/trades/classify-with-analysis
    /// 
    /// This endpoint is optimized for analyzing large portfolios (up to 100,000 trades).
    /// Returns detailed statistics including count, total value, and top client per risk category.
    /// </summary>
    /// <param name="trades">List of trades to classify and analyze</param>
    /// <returns>Classification result with statistical summary and processing time</returns>
    /// <response code="200">Successfully classified and analyzed trades</response>
    /// <response code="400">Invalid input data (empty list, null values, invalid sector)</response>
    /// <response code="500">Server error during classification</response>
    [HttpPost("classify-with-analysis")]
    [ProducesResponseType(typeof(TradeAnalysisResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public IActionResult ClassifyWithAnalysis([FromBody] List<Trade> trades)
    {
        try
        {
            _logger.LogInformation("Received analysis request for {TradeCount} trades", trades?.Count ?? 0);

            var result = _classificationService.ClassifyTradesWithAnalysis(trades);

            var response = new TradeAnalysisResponse
            {
                Categories = result.Categories,
                Summary = result.Summary,
                ProcessingTimeMs = result.ProcessingTimeMs
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning("Validation error in analysis: {Error}", ex.Message);
            return BadRequest(new ErrorResponse { Error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during trade analysis");
            return StatusCode(500, new ErrorResponse { Error = "An error occurred while processing your request" });
        }
    }

    /// <summary>
    /// Health check endpoint to verify API availability.
    /// </summary>
    /// <returns>Health status</returns>
    [HttpGet("health")]
    [ProducesResponseType(typeof(HealthCheckResponse), StatusCodes.Status200OK)]
    public IActionResult Health()
    {
        return Ok(new HealthCheckResponse { Status = "Healthy", Timestamp = DateTime.UtcNow });
    }
}

/// <summary>
/// Request/Response DTOs for API communication.
/// </summary>
public class TradeClassificationResponse
{
    public List<string> Categories { get; set; } = new();
}

public class TradeAnalysisResponse
{
    public List<string> Categories { get; set; } = new();
    public Dictionary<string, RiskSummary> Summary { get; set; } = new();
    public long ProcessingTimeMs { get; set; }
}

public class ErrorResponse
{
    public string Error { get; set; } = string.Empty;
}

public class HealthCheckResponse
{
    public string Status { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}
