using System.Net;
using System.Net.Http.Json;
using AcmeMoney.Application.Dtos;
using AcmeMoney.IntegrationTests.Fixtures;
using Xunit;

namespace AcmeMoney.IntegrationTests.Assets;

public class AssetEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Api = "/api/assets";
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public AssetEndpointsTests(CustomWebApplicationFactory factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task Create_WhenValid_ShouldPersistAndReturnCreated()
    {
        // Arrange
        const long id = 0;
        const string name = "Tesouro Selic";
        const string ticker = "SELIC";
        const string assetClass = "FixedIncome";

        // Act
        var saved = await Save(id, name, ticker, assetClass, "BRL", HttpStatusCode.Created);

        // Assert
        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal(ticker, saved.Ticker);
        Assert.Equal(name, saved.Name);
        Assert.Equal(assetClass, saved.Class);

        var fetched = await Get(saved.Id);
        Assert.NotNull(fetched);
        Assert.True(fetched.Id > 0);
        Assert.Equal(ticker, fetched.Ticker);
        Assert.Equal(name, fetched.Name);
        Assert.Equal(assetClass, fetched.Class);
    }

    [Fact]
    public async Task Modify_WhenValid_ShouldPersistAndReturnSaved()
    {
        // Arrange
        const long id = 0;
        const string name = "Itau SA Holding";
        const string nameWrong = "Itau Bank SA";
        const string ticker = "ITAUSA";
        const string assetClass = "Stock";

        // Act
        var saved = await Save(id, nameWrong, ticker, assetClass, "BRL", HttpStatusCode.Created);
        Assert.NotNull(saved);

        saved = await Save(saved.Id, name, ticker, assetClass, "BRL", HttpStatusCode.OK);

        // Assert
        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal(ticker, saved.Ticker);
        Assert.Equal(name, saved.Name);
        Assert.NotEqual(nameWrong, saved.Name);
        Assert.Equal(assetClass, saved.Class);

        var fetched = await Get(saved.Id);
        Assert.NotNull(fetched);
        Assert.Equal(saved.Id, fetched.Id);
        Assert.Equal(ticker, fetched.Ticker);
        Assert.Equal(name, fetched.Name);
        Assert.NotEqual(nameWrong, fetched.Name);
        Assert.Equal(assetClass, fetched.Class);
    }

    [Fact]
    public async Task Get_WhenValid_ShouldFetchAndReturn()
    {
        // Arrange
        const string name = "Pedro Brás";
        const string ticker = "PETR4";
        const string assetClass = "Stock";
        var saved = await Save(0, "Vale Rio Doce", "VALE3", assetClass, "BRL");
        Assert.NotNull(saved);
        saved = await Save(0, name, ticker, assetClass, "BRL");
        Assert.NotNull(saved);
        var id = saved.Id;

        // Act
        var fetched = await Get(id);

        // Assert
        Assert.NotNull(fetched);
        Assert.Equal(saved.Id, fetched.Id);
        Assert.Equal(ticker, fetched.Ticker);
        Assert.Equal(name, fetched.Name);
        Assert.Equal(assetClass, fetched.Class);
    }

    [Fact]
    public async Task GetAll_ShouldFetchAndReturn()
    {
        // Arrange
        const string name = "iShares S&P 500";
        const string ticker = "IVVB11";
        const string assetClass = "Etf";
        const string currency = "BRL";
        var saved = await Save(0, "Weg", "WEGE3", "Stock", currency);
        Assert.NotNull(saved);
        saved = await Save(0, "Sabesp", "SBSP3", "Stock", "USD");
        Assert.NotNull(saved);
        saved = await Save(0, name, ticker, assetClass, currency);
        Assert.NotNull(saved);
        var id = saved.Id;
        saved = await Save(0, "Equatorial", "EQTL3", "Stock", currency);
        Assert.NotNull(saved);
        saved = await Save(0, "Embraer", "EMBJ3", "Stock", "USD");
        Assert.NotNull(saved);

        // Act
        var getResponse = await _client.GetAsync($"{Api}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var assets = await getResponse.Content.ReadFromJsonAsync<List<AssetResponse>>
        (
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Assert
        Assert.NotNull(assets);
        Assert.True(assets.Count >= 5);
        Print($"GetAll: {assets.Count}");
        var fetched = assets.FirstOrDefault(x => x.Id == id);
        Assert.NotNull(fetched);
        Assert.Equal(id, fetched.Id);
        Assert.Equal(ticker, fetched.Ticker);
        Assert.Equal(name, fetched.Name);
        Assert.Equal(assetClass, fetched.Class);
        Assert.Equal(currency, fetched.Currency);
    }

    [Fact]
    public async Task Delete_WhenValid_ShouldRemoveOnlyTarget()
    {
        // Arrange
        var saved1 = await Save(0, "Banco do Brasil", "BBAS3", "Stock", "BRL", HttpStatusCode.Created);
        var saved2 = await Save(0, "BTG Pactual", "BPAC11", "Stock", "BRL", HttpStatusCode.Created);
        Assert.NotNull(saved1);
        Assert.NotNull(saved2);

        // Act
        var deleteResponse = await _client.DeleteAsync($"{Api}/{saved1.Id}", TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        var dead = await _client.GetAsync($"{Api}/{saved1.Id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, dead.StatusCode);

        var fetched = await Get(saved2.Id);
        Assert.NotNull(fetched);
        Assert.Equal(saved2.Id, fetched.Id);
        Assert.Equal("BPAC11", fetched.Ticker);
        Assert.Equal("BTG Pactual", fetched.Name);
    }

    private async Task<AssetResponse?> Save(long id, string name, string ticker, string assetClass, string currency,
        HttpStatusCode? status = null)
    {
        var payload = new { Id = id, Name = name, Ticker = ticker, Class = assetClass, Currency = currency };
        var response = await _client.PutAsJsonAsync($"{Api}", payload, cancellationToken: TestContext.Current.CancellationToken);

        if (status == null && response.StatusCode != HttpStatusCode.Created && response.StatusCode != HttpStatusCode.OK)
        {
            Print($"Save {id}: {response.StatusCode}");
            return null;
        }

        if (status != null)
            Assert.Equal(status, response.StatusCode);

        return await response.Content.ReadFromJsonAsync<AssetResponse>(
            cancellationToken: TestContext.Current.CancellationToken);
    }

    private async Task<AssetResponse?> Get(long id)
    {
        var getResponse = await _client.GetAsync($"{Api}/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var asset = await getResponse.Content.ReadFromJsonAsync<AssetResponse>(
            cancellationToken: TestContext.Current.CancellationToken);
        if (asset is null || asset.Id != id)
        {
            Print($"Get {id}: {asset?.Id.ToString() ?? "null"}");
            return null;
        }

        return asset;
    }

    private void Print(string s)
    {
        _output.WriteLine($">>> {s}");
    }
}
