using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Services;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;
using NSubstitute;

namespace AcmeMoney.UnitTests.Application;

public class UserAppServiceTests
{
    private readonly IUserRepository _repository;
    private readonly UserAppService _service;

    public UserAppServiceTests()
    {
        _repository = Substitute.For<IUserRepository>();
        _service = new UserAppService(_repository);
    }

    [Fact]
    public async Task Save_WhenNewUserOk_ShouldSaveAndReturnSavedUser()
    {
        // Arrange
        var request = new UserRequest(0, "Obi1", "ob1@jedi.com", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        await _repository.Received(1).Save(Arg.Any<User>());
        Assert.NotNull(result.Value);
        var user = result.Value;
        Assert.Equal(request.Name, user.Name);
        Assert.Equal(request.Email, user.Email);
    }

    [Fact]
    public async Task Save_ShouldNotReturnPassword()
    {
        // Arrange
        var request = new UserRequest(0, "Obi1", "ob1@jedi.com", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Null(result.Value!.GetType().GetProperty("Password"));
    }

    [Fact]
    public async Task Save_ShouldHashPasswordBeforePersisting()
    {
        // Arrange
        var request = new UserRequest(0, "Obi1", "ob1@jedi.com", "xxxx");
        User? user = null;
        _repository.Save(Arg.Do<User>(u => user = u)).Returns(x => Task.FromResult(x.Arg<User>()));

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(user);
        Assert.NotEqual(request.Password, user!.Password);
        Assert.True(AuthService.CheckPassword(request.Password, user.Password));
    }

    [Fact]
    public async Task Save_ShouldNormalizeEmail()
    {
        // Arrange
        var request = new UserRequest(0, "Obi1", "  oB@jedI.CÔm ", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal("ob@jedi.côm", result.Value.Email);
        await _repository.Received(1).Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenNameIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        var request = new UserRequest(0, "", "ob1@jedi.com", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByEmail(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenEmailIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        var request = new UserRequest(0, "Obi1", "ob1jedi.com", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByEmail(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<User>());

        // Arrange
        request = new UserRequest(0, "Obi1", "", "xxxx");

        // Act
        result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        await _repository.DidNotReceive().FindByEmail(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenPasswordIsInvalid_ShouldFailWithoutCallingRepository()
    {
        // Arrange
        var request1 = new UserRequest(0, "Obi1", "ob@jedi.com", "");
        var request2 = new UserRequest(0, "QuiGon", "qg@jedi.com", "123");
        var request3 = new UserRequest(0, "Mace", "mc@jedi.com", "          ");

        // Act
        var result1 = await _service.Save(request1);
        var result2 = await _service.Save(request2);
        var result3 = await _service.Save(request3);

        // Assert
        Assert.False(result1.IsSuccess);
        Assert.False(result2.IsSuccess);
        Assert.False(result3.IsSuccess);
        await _repository.DidNotReceive().FindByEmail(Arg.Any<string>());
        await _repository.DidNotReceive().Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenEmailExists_ShouldFail()
    {
        // Arrange
        var existingUserResult = User.Create(1, "Obi1", "ob1@jedi.com", "hashed-password");
        _repository.FindByEmail("ob1@jedi.com").Returns(Task.FromResult<User?>(existingUserResult.Value));

        var request = new UserRequest(0, "Kennobi", "oB1@Jedi.COM", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.NotNull(result.Error);
        Assert.Equal("User already exists", result.Error.Message);
        await _repository.Received(1).FindByEmail(existingUserResult.Value!.Email);
        await _repository.DidNotReceive().Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenRepositoryThrows_ShouldFail()
    {
        // Arrange
        _repository.Save(Arg.Any<User>()).Returns<Task<User>>(_ => throw new Exception("db error"));
        var request = new UserRequest(0, "Obi1", "ob1@jedi.com", "xxxx");

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Failed to save user", result.Error!.Message);
        await _repository.Received(1).Save(Arg.Any<User>());
    }

    [Fact]
    public async Task Save_WhenUserExists_ShouldUpdate()
    {
        // Arrange
        const long id = 666;
        const string name = "Vader";
        const string email = "vd@sith.com";
        const string password = "xxxx";
        var request = new UserRequest(id, name, email, password);

        // Act
        var result = await _service.Save(request);

        // Assert
        Assert.True(result.IsSuccess);
        await _repository.Received(1).Save(Arg.Is<User>(u =>
            u.Id == id &&
            u.Name == name &&
            u.Email == email &&
            AuthService.CheckPassword(password, u.Password)));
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
    public async Task Get_WhenUserNotFound_ShouldFail()
    {
        // Arrange
        _repository.FindById(1).Returns(Task.FromResult<User?>(null));

        // Act
        var result = await _service.Get(1);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.NotNull(result.Error);
        Assert.Equal(ErrorCodes.NotFound, result.Error.Code);
    }

    [Fact]
    public async Task Get_WhenUserExists_ShouldReturnTheUser()
    {
        // Arrange
        const long id = 666;
        const string name = "Darth Vader ";
        const string email = "dv@sitH.com ";
        const string password = "#@!$%@$@%";
        var user = User.Create(id, name, email, password).Value;
        _repository.FindById(id).Returns(Task.FromResult(user));

        // Act
        var result = await _service.Get(id);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        Assert.NotNull(result.Value);
        Assert.IsType<UserResponse>(result.Value);
        Assert.Equal(id, result.Value.Id);
        Assert.Equal(name.Trim(), result.Value.Name);
        Assert.Equal(email.Trim().ToLowerInvariant(), result.Value.Email);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllUsersMapped()
    {
        // Arrange
        _repository.FindAll().Returns(Task.FromResult(new List<User>
        {
            User.Create(128, "Obi1", "ob@jedi.com", "hashed-password").Value!,
            User.Create(256, "Yoda", "yo@jedi.com", "hashed-password").Value!,
            User.Create(512, "Anakin", "an@jedi.com", "hashed-password").Value!,
            User.Create(1024, "Mace", "mc@jedi.com", "hashed-password").Value!,
        }));

        // Act
        var result = await _service.Get();

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Null(result.Error);
        Assert.IsType<UserResponse[]>(result.Value);
        Assert.Equal(4, result.Value.Length);
        Assert.Equal(1024, result.Value[3].Id);
        Assert.Equal(128, result.Value[0].Id);
        Assert.Equal("Anakin", result.Value[2].Name);
        Assert.Equal("yo@jedi.com", result.Value[1].Email);
        await _repository.Received(1).FindAll();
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
        Assert.False(result2.IsSuccess);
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

    [Fact]
    public async Task Delete_WhenSuccess_ShouldCallRepositoryWithId()
    {
        // Arrange
        const long id = 666;
        _repository.Delete(id).Returns(Task.FromResult(Result.Ok()));

        // Act
        var result = await _service.Delete(id);

        // Assert
        Assert.True(result.IsSuccess);
        await _repository.Received(1).Delete(id);
    }
}
