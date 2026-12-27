using NestCreditSolutions.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface ILoanProductService
{
    Task<IReadOnlyList<LoanProductDto>> GetActiveAsync(
        CancellationToken cancellationToken = default);

    Task<LoanProductDto?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);
}