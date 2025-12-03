using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using TradeRiskAPI.Application.Services;
using TradeRiskAPI.Domain.Entities;

namespace TradeRiskAPI.Tests.Application;

/// <summary>
/// Unit tests for TradeClassificationService.
/// 
/// Test coverage includes:
/// - Positive cases: valid trades classified correctly
/// - Negative cases: invalid inputs raise exceptions
/// - Edge cases: boundary values, large datasets, special characters
/// </summary>
public class TradeClassificationServiceTests
{
    private readonly ILogger<TradeClassificationService> _mockLogger;
    private readonly TradeClassificationService _service;

    public TradeClassificationServiceTests()
    {
        var loggerMock = new Mock<ILogger<TradeClassificationService>>();
        _mockLogger = loggerMock.Object;
        _service = new TradeClassificationService(_mockLogger);
    }

    #region Positive Test Cases

    [Fact]
    public void ClassifyTrades_WithLowRiskTrade_ReturnsLowRiskCategory()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Single(result);
        Assert.Equal("LOWRISK", result[0]);
    }

    [Fact]
    public void ClassifyTrades_WithMediumRiskTrade_ReturnsMediumRiskCategory()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 2_000_000m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Single(result);
        Assert.Equal("MEDIUMRISK", result[0]);
    }

    [Fact]
    public void ClassifyTrades_WithHighRiskTrade_ReturnsHighRiskCategory()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 2_000_000m, ClientSector = "Private" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Single(result);
        Assert.Equal("HIGHRISK", result[0]);
    }

    [Fact]
    public void ClassifyTrades_WithMixedRiskTrades_ReturnsCorrectCategories()
    {
        // Arrange - mirrors the challenge example
        var trades = new List<Trade>
        {
            new Trade { Value = 2_000_000m, ClientSector = "Private" },      // HIGHRISK
            new Trade { Value = 400_000m, ClientSector = "Public" },         // LOWRISK
            new Trade { Value = 500_000m, ClientSector = "Public" },         // LOWRISK
            new Trade { Value = 3_000_000m, ClientSector = "Public" }        // MEDIUMRISK
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Equal(4, result.Count);
        Assert.Equal("HIGHRISK", result[0]);
        Assert.Equal("LOWRISK", result[1]);
        Assert.Equal("LOWRISK", result[2]);
        Assert.Equal("MEDIUMRISK", result[3]);
    }

    [Fact]
    public void ClassifyTrades_WithBoundaryValue_Exactly1Million_ReturnsMediumRisk()
    {
        // Arrange - edge case at exactly 1,000,000
        var trades = new List<Trade>
        {
            new Trade { Value = 1_000_000m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Equal("MEDIUMRISK", result[0]);
    }

    [Fact]
    public void ClassifyTrades_WithBoundaryValue_JustBelow1Million_ReturnsLowRisk()
    {
        // Arrange - edge case just below 1,000,000
        var trades = new List<Trade>
        {
            new Trade { Value = 999_999.99m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Equal("LOWRISK", result[0]);
    }

    [Fact]
    public void ClassifyTrades_CaseSensitivity_PrivateInDifferentCases()
    {
        // Arrange - test case-insensitive sector matching
        var trades = new List<Trade>
        {
            new Trade { Value = 2_000_000m, ClientSector = "private" },     // lowercase
            new Trade { Value = 2_000_000m, ClientSector = "PRIVATE" },     // uppercase
            new Trade { Value = 2_000_000m, ClientSector = "Private" }      // mixed case
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.All(result, category => Assert.Equal("HIGHRISK", category));
    }

    [Fact]
    public void ClassifyTradesWithAnalysis_ReturnsCorrectStatistics()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public", ClientId = "CLI001" },
            new Trade { Value = 1_500_000m, ClientSector = "Public", ClientId = "CLI002" },
            new Trade { Value = 2_000_000m, ClientSector = "Private", ClientId = "CLI003" }
        };

        // Act
        var result = _service.ClassifyTradesWithAnalysis(trades);

        // Assert
        Assert.Equal(3, result.Categories.Count);
        Assert.Contains("LOWRISK", result.Summary.Keys);
        Assert.Contains("MEDIUMRISK", result.Summary.Keys);
        Assert.Contains("HIGHRISK", result.Summary.Keys);

        Assert.Equal(1, result.Summary["LOWRISK"].Count);
        Assert.Equal(500_000m, result.Summary["LOWRISK"].TotalValue);

        Assert.Equal(1, result.Summary["MEDIUMRISK"].Count);
        Assert.Equal(1_500_000m, result.Summary["MEDIUMRISK"].TotalValue);

        Assert.Equal(1, result.Summary["HIGHRISK"].Count);
        Assert.Equal(2_000_000m, result.Summary["HIGHRISK"].TotalValue);
    }

    [Fact]
    public void ClassifyTradesWithAnalysis_IdentifiesTopClientPerCategory()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 100_000m, ClientSector = "Public", ClientId = "CLI001" },
            new Trade { Value = 200_000m, ClientSector = "Public", ClientId = "CLI002" },
            new Trade { Value = 3_000_000m, ClientSector = "Public", ClientId = "CLI001" },  // CLI001 has more exposure
            new Trade { Value = 5_000_000m, ClientSector = "Private", ClientId = "CLI003" }
        };

        // Act
        var result = _service.ClassifyTradesWithAnalysis(trades);

        // Assert
        Assert.Equal("CLI001", result.Summary["MEDIUMRISK"].TopClient);  // CLI001 has 3M in MEDIUMRISK
        Assert.Equal("CLI003", result.Summary["HIGHRISK"].TopClient);
    }

    [Fact]
    public void ClassifyTradesWithAnalysis_ProcessingTimeIsRecorded()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTradesWithAnalysis(trades);

        // Assert
        Assert.True(result.ProcessingTimeMs >= 0);
    }

    #endregion

    #region Negative Test Cases

    [Fact]
    public void ClassifyTrades_WithNullList_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(null!));
    }

    [Fact]
    public void ClassifyTrades_WithEmptyList_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(new List<Trade>()));
    }

    [Fact]
    public void ClassifyTrades_WithNegativeValue_ThrowsArgumentException()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = -1000m, ClientSector = "Public" }
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(trades));
        Assert.Contains("positive", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ClassifyTrades_WithZeroValue_ThrowsArgumentException()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 0, ClientSector = "Public" }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(trades));
    }

    [Fact]
    public void ClassifyTrades_WithNullClientSector_ThrowsArgumentException()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = null! }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(trades));
    }

    [Fact]
    public void ClassifyTrades_WithInvalidClientSector_ThrowsArgumentException()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Invalid" }
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(trades));
        Assert.Contains("Invalid client sector", exception.Message);
    }

    [Fact]
    public void ClassifyTrades_WithEmptyClientSector_ThrowsArgumentException()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "" }
        };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _service.ClassifyTrades(trades));
    }

    #endregion

    #region Edge Cases & Performance

    [Fact]
    public void ClassifyTrades_WithLargeDataset_Processes1000Trades()
    {
        // Arrange - 1,000 trades with various values
        var trades = Enumerable.Range(0, 1_000)
            .Select(i => new Trade
            {
                Value = (i % 2 == 0) ? 500_000m : 2_000_000m,
                ClientSector = (i % 2 == 0) ? "Public" : "Private"
            })
            .ToList();

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Equal(1_000, result.Count);
        Assert.Equal(500, result.Count(c => c == "LOWRISK"));
        Assert.Equal(500, result.Count(c => c == "HIGHRISK"));
    }

    [Fact]
    public void ClassifyTradesWithAnalysis_WithLargeDataset_Performs100kTrades()
    {
        // Arrange - 100,000 trades (maximum recommended)
        var trades = Enumerable.Range(0, 100_000)
            .Select(i => new Trade
            {
                Value = (decimal)(i % 3 == 0 ? 500_000 : i % 3 == 1 ? 1_500_000 : 2_000_000),
                ClientSector = i % 2 == 0 ? "Public" : "Private",
                ClientId = $"CLI{i % 100}"  // 100 unique clients
            })
            .ToList();

        // Act
        var result = _service.ClassifyTradesWithAnalysis(trades);

        // Assert
        Assert.Equal(100_000, result.Categories.Count);
        Assert.True(result.ProcessingTimeMs > 0);
        Assert.True(result.ProcessingTimeMs < 5000);  // Should complete within 5 seconds
        Assert.NotNull(result.Summary["LOWRISK"].TopClient);
    }

    [Fact]
    public void ClassifyTrades_WithVeryLargeValues_ClassifiesCorrectly()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 1_000_000_000m, ClientSector = "Public" },     // 1 billion
            new Trade { Value = 1_000_000_000m, ClientSector = "Private" }
        };

        // Act
        var result = _service.ClassifyTrades(trades);

        // Assert
        Assert.Equal("MEDIUMRISK", result[0]);
        Assert.Equal("HIGHRISK", result[1]);
    }

    [Fact]
    public void ClassifyTradesWithAnalysis_WithoutClientIds_ReturnsNullTopClient()
    {
        // Arrange - trades without ClientId
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public" },
            new Trade { Value = 2_000_000m, ClientSector = "Public" }
        };

        // Act
        var result = _service.ClassifyTradesWithAnalysis(trades);

        // Assert
        Assert.Null(result.Summary["LOWRISK"].TopClient);
        Assert.Null(result.Summary["MEDIUMRISK"].TopClient);
    }

    #endregion
}
