using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface ILeadService
{
    Task SubmitLeadAsync(
    string fullName,
    string email,
    string phoneNumber,
    string loanType,
    decimal? requestedAmount,
    string city,
    string area,
    string message,
    CancellationToken cancellationToken = default);
}