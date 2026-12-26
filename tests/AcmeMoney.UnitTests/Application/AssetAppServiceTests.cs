using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Services;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using NSubstitute;

namespace AcmeMoney.UnitTests.Application;

public class AssetAppServiceTests
{
    private readonly IAssetRepository _repository;
    private readonly AssetAppService _service;

    public AssetAppServiceTests()
    {
        _repository = Substitute.For<IAssetRepository>();
        _service = new AssetAppService(_repository);
    }

    [Fact]
    public async Task Save_ShouldNormalizeTicker()
    {
        // Arrange
        const string name = "Pedro Brás";
        const string ticker = "PETR4";
        const string assetClass = "Stock";
        const string currency = "USD";
        var request = new AssetRequest(0, name, $" {ticker.ToLowerInvariant()} ", assetClass, currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(ticker, result.Value.Ticker);
        await _repository.Received(1).Save(Arg.Any<Asset>());
        await _repository.Received(1).FindByTicker(ticker);
    }

    [Fact]
    public void GetClass_ShouldReturnClassFromString()
    {
        // Arrange

        // Act
        var invalid1 = Asset.GetClass(" ");
        var invalid2 = Asset.GetClass("xxx");
        var invalid3 = Asset.GetClass("stock fii");
        var stock = Asset.GetClass("stock");
        var fii = Asset.GetClass("FII");
        var fixedIncome = Asset.GetClass(" FixedIncome");
        var crypto = Asset.GetClass("Crypto ");


        // Assert
        Assert.Equal(AssetClass.Invalid, invalid1);
        Assert.Equal(AssetClass.Invalid, invalid2);
        Assert.Equal(AssetClass.Invalid, invalid3);
        Assert.Equal(AssetClass.Stock, stock);
        Assert.Equal(AssetClass.Fii, fii);
        Assert.Equal(AssetClass.FixedIncome, fixedIncome);
        Assert.Equal(AssetClass.Crypto, crypto);
    }

    [Fact]
    public async Task Save_ShouldNormalizeCurrency()
    {
        // Arrange
        const string name = "Pedro Brás";
        const string ticker = "PETR4";
        const string assetClass = "Stock";
        const string currency = "USD";
        var request = new AssetRequest(0, name, ticker, assetClass, $" {currency.ToLowerInvariant()} ");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(currency, result.Value.Currency);
        await _repository.Received(1).Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenCurrencyEmptyShouldApplyDefault()
    {
        // Arrange
        const string name = "Pedro Brás";
        const string ticker = "PETR4";
        const string assetClass = "Stock";
        const string currency = "BRL";
        var request = new AssetRequest(0, name, ticker, assetClass, $" ");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(currency, result.Value.Currency);
        await _repository.Received(1).Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenNameIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        const string name = " ";
        const string ticker = "SELIC";
        const string assetClass = "FixedIncome";
        const string currency = "BRL";
        var request = new AssetRequest(0, name, ticker, assetClass, currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByTicker(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenTickerIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        const string name = "Cdi 100%";
        const string ticker = "";
        const string assetClass = "FixedIncome";
        const string currency = "BRL";
        var request = new AssetRequest(0, name, ticker, assetClass, currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByTicker(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenClassIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        const string name = "Cdi 100%";
        const string ticker = "CDI100";
        const string assetClass = "Plata";
        const string currency = "BRL";
        var request = new AssetRequest(0, name, ticker, assetClass, currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByTicker(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenTickerExists_ShouldFail()
    {
        // Arrange
        const long id = 666;
        const string name = "Itau SA";
        const string ticker = "ITAUSA";
        const AssetClass assetClass = AssetClass.Stock;
        const string currency = "BRL";

        var existingResult = Asset.Create(id, name, ticker, assetClass, currency);
        Assert.True(existingResult.IsSuccess);
        _repository.FindByTicker(ticker).Returns(Task.FromResult<Asset?>(existingResult.Value));
        var request = new AssetRequest(0, $"{name} 2", $"{ticker.ToLowerInvariant()} ", assetClass.ToString(), currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("Asset already exists", result.Error.Message);
        await _repository.Received(1).FindByTicker(ticker);
        await _repository.DidNotReceive().Save(Arg.Any<Asset>());
    }

    [Fact]
    public async Task Save_WhenRepositoryThrows_ShouldFail()
    {
        // Arrange
        _repository.Save(Arg.Any<Asset>()).Returns<Task<Asset>>(_ => throw new Exception("db error"));
        const string name = "Itau SA";
        const string ticker = "ITAUSA";
        const string assetClass = "Stock";
        const string currency = "BRL";
        var request = new AssetRequest(0, name, ticker, assetClass, currency);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Failed to save Asset", result.Error!.Message);
        await _repository.Received(1).Save(Arg.Any<Asset>());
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
    public async Task Get_WhenAssetNotFound_ShouldFail()
    {
        // Arrange
        _repository.FindById(1).Returns(Task.FromResult<Asset?>(null));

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
}
