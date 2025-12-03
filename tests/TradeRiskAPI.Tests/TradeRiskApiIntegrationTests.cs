using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using TradeRiskAPI.Domain.Entities;
using Newtonsoft.Json;

namespace TradeRiskAPI.Tests.Integration;

/// <summary>
/// Integration tests for Trade Risk Classification API.
/// 
/// These tests verify end-to-end API functionality including:
/// - HTTP response codes
/// - JSON serialization/deserialization
/// - Controller behavior with the service layer
/// - Error handling and validation
/// </summary>
public class TradeRiskApiIntegrationTests : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _factory;
    private HttpClient? _client;

    public async Task InitializeAsync()
    {
        _factory = new WebApplicationFactory<Program>();
        _client = _factory.CreateClient();
        await Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        _client?.Dispose();
        await (_factory?.DisposeAsync() ?? ValueTask.CompletedTask);
    }

    #region Health Check Tests

    [Fact]
    public async Task Health_ReturnsOk()
    {
        // Act
        var response = await _client!.GetAsync("/api/trades/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentString = await response.Content.ReadAsStringAsync();
        var content = JsonConvert.DeserializeObject<dynamic>(contentString);
        Assert.NotNull(content);
    }

    #endregion

    #region Classification Endpoint Tests

    [Fact]
    public async Task Classify_WithValidTrades_Returns200Ok()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public" },
            new Trade { Value = 2_000_000m, ClientSector = "Private" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contentString = await response.Content.ReadAsStringAsync();
        var content = JsonConvert.DeserializeObject<dynamic>(contentString);
        Assert.NotNull(content);
    }

    [Fact]
    public async Task Classify_WithValidTrades_ReturnsCorrectCategories()
    {
        // Arrange - challenge example
        var trades = new List<Trade>
        {
            new Trade { Value = 2_000_000m, ClientSector = "Private" },
            new Trade { Value = 400_000m, ClientSector = "Public" },
            new Trade { Value = 500_000m, ClientSector = "Public" },
            new Trade { Value = 3_000_000m, ClientSector = "Public" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Contains("HIGHRISK", content);
        Assert.Contains("LOWRISK", content);
        Assert.Contains("MEDIUMRISK", content);
    }

    [Fact]
    public async Task Classify_WithEmptyList_Returns400BadRequest()
    {
        // Arrange
        var trades = new List<Trade>();

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Classify_WithNegativeValue_Returns400BadRequest()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = -1000m, ClientSector = "Public" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Classify_WithInvalidSector_Returns400BadRequest()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Invalid" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion

    #region Analysis Endpoint Tests

    [Fact]
    public async Task ClassifyWithAnalysis_WithValidTrades_Returns200Ok()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public", ClientId = "CLI001" },
            new Trade { Value = 2_000_000m, ClientSector = "Private", ClientId = "CLI002" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify-with-analysis", trades);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ClassifyWithAnalysis_ReturnsSummaryStatistics()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public", ClientId = "CLI001" },
            new Trade { Value = 500_000m, ClientSector = "Public", ClientId = "CLI002" },
            new Trade { Value = 1_500_000m, ClientSector = "Public", ClientId = "CLI003" },
            new Trade { Value = 2_000_000m, ClientSector = "Private", ClientId = "CLI004" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify-with-analysis", trades);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        
        // Verify response contains expected fields
        Assert.Contains("categories", content);
        Assert.Contains("summary", content);
        Assert.Contains("processingTimeMs", content);
    }

    [Fact]
    public async Task ClassifyWithAnalysis_WithEmptyList_Returns400BadRequest()
    {
        // Arrange
        var trades = new List<Trade>();

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify-with-analysis", trades);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ClassifyWithAnalysis_WithLargeDataset_Returns200Ok()
    {
        // Arrange - 1,000 trades
        var trades = Enumerable.Range(0, 1_000)
            .Select(i => new Trade
            {
                Value = (i % 2 == 0) ? 500_000m : 2_000_000m,
                ClientSector = (i % 2 == 0) ? "Public" : "Private",
                ClientId = $"CLI{i % 50}"
            })
            .ToList();

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify-with-analysis", trades);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    #endregion

    #region Content Type Tests

    [Fact]
    public async Task Classify_ResponseContentType_IsJson()
    {
        // Arrange
        var trades = new List<Trade>
        {
            new Trade { Value = 500_000m, ClientSector = "Public" }
        };

        // Act
        var response = await _client!.PostAsJsonAsync("/api/trades/classify", trades);

        // Assert
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    #endregion
}
