using System.Threading;
using System.Threading.Tasks;

namespace NestCreditSolutions.Application.Common.Interfaces;

public interface IContactMessageService
{
    Task SubmitContactMessageAsync(
    string name,
    string email,
    string phoneNumber,
    string subject,
    string message,
    string city,
    string area,
    CancellationToken cancellationToken = default);
}