using AcmeMoney.Application.Dtos;
using AcmeMoney.Application.Interfaces;
using AcmeMoney.Domain.Common;
using AcmeMoney.Domain.Entities;
using AcmeMoney.Domain.Interfaces;

namespace AcmeMoney.Application.Services;

public class PortfolioAppService : IPortfolioAppService
{
    private readonly IPortfolioRepository _repository;
    private readonly IUserRepository _userRepository;

    public PortfolioAppService(IPortfolioRepository repository, IUserRepository userRepository)
    {
        _repository = repository;
        _userRepository = userRepository;
    }

    public async Task<Result<PortfolioResponse>> Save(PortfolioRequest request)
    {
        var result = Portfolio.Create(request.Id, request.UserId, request.Name);
        if (!result.IsSuccess)
            return Result<PortfolioResponse>.Fail(result.Error!.Message, result.Error!.Code);

        var row = result.Value!;
        if (IsInserting(row))
        {
            var exist = await _repository.FindByName(row.UserId, row.Name);
            if (exist is not null)
                return Result<PortfolioResponse>.Fail($"User already has '{row.Name}' portfolio");
        }

        var user = await _userRepository.FindById(row.UserId);
        if (user is null)
            return Result<PortfolioResponse>.Fail($"User nor found", ErrorCodes.NotFound);

        try
        {
            row = await _repository.Save(row);
            return Result<PortfolioResponse>.Ok(PortfolioResponse.FromEntity(row));
        }
        catch (Exception e)
        {
            Console.WriteLine($"Save Portfolio: {e.Message}");
            return Result<PortfolioResponse>.Fail("Failed to save Portfolio");
        }
    }

    public async Task<Result<PortfolioResponse[]>> Get()
    {
        var rows = await _repository.FindAll();
        var response = rows.Select(PortfolioResponse.FromEntity).ToArray();
        return Result<PortfolioResponse[]>.Ok(response);
    }

    public async Task<Result<PortfolioResponse>> Get(long id)
    {
        if (id <= 0)
            return Result<PortfolioResponse>.Fail(ErrorCodes.Validation);
        var row = await _repository.FindById(id);
        if (row is null)
            return Result<PortfolioResponse>.Fail(ErrorCodes.NotFound);

        var response = PortfolioResponse.FromEntity(row);
        return Result<PortfolioResponse>.Ok(response);
    }

    public async Task<Result> Delete(long id)
    {
        if (id <= 0)
            return Result.Fail(ErrorCodes.Validation);
        var result = await _repository.Delete(id);
        return result;
    }

    private static bool IsInserting(Portfolio row)
    {
        return row.Id == 0;
    }
}
