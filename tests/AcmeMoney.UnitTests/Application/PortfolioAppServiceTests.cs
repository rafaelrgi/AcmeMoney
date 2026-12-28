using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Services;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using NSubstitute;

namespace AcmeMoney.UnitTests.Application;

public class PortfolioAppServiceTests
{
    private readonly IPortfolioRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly PortfolioAppService _service;

    public PortfolioAppServiceTests()
    {
        _repository = Substitute.For<IPortfolioRepository>();
        _userRepository = Substitute.For<IUserRepository>();
        _service = new PortfolioAppService(_repository, _userRepository);
    }

    [Fact]
    public async Task Save_ShouldNormalizeName()
    {
        // Arrange
        const long userId = 666;
        const string name = "Money Laundering";
        CreateUser(userId, "Java The Hut", "jh@tatooine.com");
        var request = new PortfolioRequest(0, userId, $"  {name}  ");
        _repository.Save(Arg.Any<Portfolio>()).Returns(x => Task.FromResult(x.Arg<Portfolio>()));

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(name, result.Value.Name);
        await _repository.Received(1).Save(Arg.Any<Portfolio>());
        await _repository.Received(1).FindByName(userId, name);
    }

    [Fact]
    public async Task Save_WhenUserDoesNotExist_ShouldFail()
    {
        // Arrange
        const long userId = 666;
        _userRepository.FindById(userId).Returns(Task.FromResult<User?>(null));
        var request = new PortfolioRequest(0, userId, "Retirement");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorCodes.NotFound, result.Error.Code);
        await _repository.DidNotReceive().Save(Arg.Any<Portfolio>());
    }

    [Fact]
    public async Task Save_WhenNameIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        var request = new PortfolioRequest(0, 1, " ");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByName(Arg.Any<long>(), Arg.Any<string>());
        await _userRepository.DidNotReceive().FindById(Arg.Any<long>());
        await _repository.DidNotReceive().Save(Arg.Any<Portfolio>());
    }

    [Fact]
    public async Task Save_WhenUserAlreadyHasPortfolio_ShouldFail()
    {
        // Arrange
        const long userId = 512;
        const string name = "Investments";
        var existing = Portfolio.Create(55, userId, name);
        Assert.True(existing.IsSuccess);
        _repository.FindByName(userId, name).Returns(Task.FromResult<Portfolio?>(existing.Value));
        var request = new PortfolioRequest(0, userId, name);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal($"User already has '{name}' portfolio", result.Error.Message);
        await _repository.Received(1).FindByName(userId, name);
        await _userRepository.DidNotReceive().FindById(Arg.Any<long>());
        await _repository.DidNotReceive().Save(Arg.Any<Portfolio>());
    }

    [Fact]
    public async Task Save_WhenRepositoryThrows_ShouldFail()
    {
        // Arrange
        const long userId = 666;
        const string name = "Wedding";
        CreateUser(userId, "R2D2", "r2@droid.com");
        _repository.Save(Arg.Any<Portfolio>()).Returns<Task<Portfolio>>(_ => throw new Exception("db error"));
        var request = new PortfolioRequest(0, userId, name);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Failed to save Portfolio", result.Error!.Message);
        await _repository.Received(1).Save(Arg.Any<Portfolio>());
    }

    [Fact]
    public async Task Get_WhenIdIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange

        // Act
        var result1 = await _service.Get(-1);
        var result2 = await _service.Get(0);

        // Assert
        Assert.False(result1.IsSuccess);
        Assert.NotNull(result1.Error);
        Assert.Equal(ErrorCodes.Validation, result1.Error.Code);
        Assert.False(result2.IsSuccess);
        Assert.NotNull(result2.Error);
        Assert.Equal(ErrorCodes.Validation, result2.Error.Code);
        await _repository.DidNotReceive().FindById(Arg.Any<long>());
    }

    [Fact]
    public async Task Get_WhenPortfolioNotFound_ShouldFail()
    {
        // Arrange
        _repository.FindById(1).Returns(Task.FromResult<Portfolio?>(null));

        // Act
        var result = await _service.Get(1);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorCodes.NotFound, result.Error.Code);
    }

    [Fact]
    public async Task Delete_WhenIdIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange

        // Act
        var result1 = await _service.Delete(-1);
        var result2 = await _service.Delete(0);

        // Assert
        Assert.False(result1.IsSuccess);
        Assert.Equal(ErrorCodes.Validation, result1.Error!.Code);
        Assert.False(result2.IsSuccess);
        Assert.Equal(ErrorCodes.Validation, result2.Error!.Code);
        await _repository.DidNotReceive().Delete(Arg.Any<long>());
    }

    [Fact]
    public async Task Delete_WhenRepositoryFails_ShouldPropagateFailure()
    {
        // Arrange
        const long id1 = 128;
        const long id2 = 666;
        _repository.Delete(id1).Returns(Task.FromResult(Result.Fail(ErrorCodes.Unauthorized)));
        _repository.Delete(id2).Returns(Task.FromResult(Result.Fail(ErrorCodes.Failure)));

        // Act
        var result1 = await _service.Delete(id1);
        var result2 = await _service.Delete(id2);

        // Assert
        Assert.False(result1.IsSuccess);
        Assert.NotNull(result1.Error);
        Assert.Equal(ErrorCodes.Unauthorized, result1.Error.Code);
        Assert.False(result2.IsSuccess);
        Assert.NotNull(result2.Error);
        Assert.Equal(ErrorCodes.Failure, result2.Error.Code);
        await _repository.Received(2).Delete(Arg.Any<long>());
    }

    private long CreateUser(long userId, string userName, string userEmail)
    {
        var result = User.Create(userId, userName, userEmail, "1234");
        Assert.True(result.IsSuccess);
        _userRepository.FindById(userId).Returns(Task.FromResult<User?>(result.Value));
        return result.Value!.Id;
    }
}
