using AcmeMoney.Application.Dtos;
using AcmeMoney.Domain.Common;

namespace AcmeMoney.Application.Interfaces;

public interface IPortfolioAppService
{
    Task<Result<PortfolioResponse>> Save(PortfolioRequest request);
    Task<Result<PortfolioResponse[]>> Get();
    Task<Result<PortfolioResponse>> Get(long id);
    Task<Result> Delete(long id);
}
