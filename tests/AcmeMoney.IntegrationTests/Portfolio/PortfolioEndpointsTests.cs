using System.Net;
using System.Net.Http.Json;
using AcmeMoney.Application.Dtos;
using AcmeMoney.IntegrationTests.Fixtures;
using Xunit;

namespace AcmeMoney.IntegrationTests.Portfolio;

public class PortfolioEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private const string Api = "/api/portfolios";
    private readonly HttpClient _client;
    private readonly ITestOutputHelper _output;

    public PortfolioEndpointsTests(CustomWebApplicationFactory factory, ITestOutputHelper output)
    {
        _client = factory.CreateClient();
        _output = output;
    }

    [Fact]
    public async Task Create_WhenValid_ShouldPersistAndReturnCreated()
    {
        // Arrange
        const long id = 0;
        const string name = "Retirement";
        const string userName = "Darth Sidous";
        const string userEmail = "ds@deathstar.com";

        var userId = await CreateUserAsync(userName, userEmail, userName);

        // Act
        var saved = await Save(id, userId, name, HttpStatusCode.Created);

        // Assert
        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal(name, saved.Name);

        var fetched = await Get(saved.Id);
        Assert.NotNull(fetched);
        Assert.True(fetched.Id > 0);
        Assert.Equal(userId, fetched.UserId);
        Assert.Equal(name, fetched.Name);
    }

    [Fact]
    public async Task Modify_WhenValid_ShouldPersistAndReturnSaved()
    {
        // Arrange
        const long id = 0;
        const string name = "Emergency fund";
        const string nameWrong = "Emergency savings";
        const string userName = "Yoda";
        const string userEmail = "yo@jedi.com";

        var userId = await CreateUserAsync(userName, userEmail, userName);

        // Act
        var saved = await Save(id, userId, nameWrong, HttpStatusCode.Created);
        Assert.NotNull(saved);

        saved = await Save(id, userId, name, HttpStatusCode.Created);

        // Assert
        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal(name, saved.Name);

        var fetched = await Get(saved.Id);
        Assert.NotNull(fetched);
        Assert.True(fetched.Id > 0);
        Assert.Equal(userId, fetched.UserId);
        Assert.Equal(name, fetched.Name);
    }

    [Fact]
    public async Task Get_WhenValid_ShouldFetchAndReturn()
    {
        // Arrange
        const long id = 0;
        const string name = "Dog day fund";
        const string nameWrong = "Rainy day fund";
        const string userName = "Chewie";
        const string userEmail = "ch@wookie.com";

        var userId = await CreateUserAsync(userName, userEmail, userName);
        var saved = await Save(id, userId, nameWrong, HttpStatusCode.Created);
        Assert.NotNull(saved);
        saved = await Save(id, userId, name, HttpStatusCode.Created);
        Assert.NotNull(saved);

        // Act
        var fetched = await Get(saved.Id);

        // Assert
        Assert.NotNull(fetched);
        Assert.Equal(saved.Id, fetched.Id);
        Assert.Equal(userId, fetched.UserId);
        Assert.Equal(name, fetched.Name);
    }

    [Fact]
    public async Task GetAll_ShouldFetchAndReturn()
    {
        // Arrange
        const string name = "Money Laundering";
        const string userName = "Java The Hut";
        const string userEmail = "jh@tatooine.com";

        var userId = await CreateUserAsync(userName, userEmail, userName);
        var saved = await Save(0, userId, "Xmas Gifts", HttpStatusCode.Created);
        Assert.NotNull(saved);
        saved = await Save(0, userId, "Wedding", HttpStatusCode.Created);
        Assert.NotNull(saved);
        saved = await Save(0, userId, name, HttpStatusCode.Created);
        Assert.NotNull(saved);
        var id = saved.Id;
        saved = await Save(0, userId, "New car", HttpStatusCode.Created);
        Assert.NotNull(saved);

        // Act
        var getResponse = await _client.GetAsync($"{Api}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var fetched = await getResponse.Content.ReadFromJsonAsync<List<PortfolioResponse>>
        (
            cancellationToken: TestContext.Current.CancellationToken
        );

        // Assert
        Assert.NotNull(fetched);
        Assert.True(fetched.Count >= 4);
        Print($">>> GetAll: {fetched.Count}");
        var row = fetched.FirstOrDefault(x => x.Id == id);
        Assert.NotNull(row);
        Assert.Equal(userId, row.UserId);
        Assert.Equal(name, row.Name);
    }

    [Fact]
    public async Task Delete_WhenValid_ShouldRemoveOnlyTarget()
    {
        // Arrange
        const string name = "Investments";
        const string userName = "R2D2";
        const string userEmail = "r2@droid.com";

        var userId = await CreateUserAsync(userName, userEmail, userName);

        var saved1 = await Save(0, userId, "Contingency reserve", HttpStatusCode.Created);
        var saved2 = await Save(0, userId, name, HttpStatusCode.Created);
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
        Assert.Equal(name, fetched.Name);
        Assert.Equal(userId, fetched.UserId);
    }

    private async Task<PortfolioResponse?> Save(long id, long userId, string name, HttpStatusCode? status = null)
    {
        var payload = new { Id = id, UserId = userId, Name = name };
        var response = await _client.PutAsJsonAsync($"{Api}", payload, cancellationToken: TestContext.Current.CancellationToken);

        if (status == null && response.StatusCode != HttpStatusCode.Created && response.StatusCode != HttpStatusCode.OK)
        {
            Print($"Save {id}: {response.StatusCode}");
            return null;
        }

        if (status != null)
            Assert.Equal(status, response.StatusCode);

        return await response.Content.ReadFromJsonAsync<PortfolioResponse>(
            cancellationToken: TestContext.Current.CancellationToken);
    }

    private async Task<PortfolioResponse?> Get(long id)
    {
        var getResponse = await _client.GetAsync($"{Api}/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var row = await getResponse.Content.ReadFromJsonAsync<PortfolioResponse>(
            cancellationToken: TestContext.Current.CancellationToken);
        if (row is null || row.Id != id)
        {
            Print($"Get {id}: {row?.Id.ToString() ?? "null"}");
            return null;
        }

        return row;
    }

    private void Print(string s)
    {
        _output.WriteLine($">>> {s}");
    }

    private async Task<long> CreateUserAsync(string name, string email, string password)
    {
        var userApi = Api.Replace("portfolios", "users");
        var payload = new { Name = name, Email = email, Password = password };
        var response =
            await _client.PutAsJsonAsync($"{userApi}", payload, cancellationToken: TestContext.Current.CancellationToken);

        if (response.StatusCode != HttpStatusCode.Created)
        {
            Print($"Create User {name} | {email} | {password}: {response.StatusCode}");
            return 0;
        }

        var row = await response.Content.ReadFromJsonAsync<UserResponse>(
            cancellationToken: TestContext.Current.CancellationToken);
        return row?.Id ?? 0;
    }
}
