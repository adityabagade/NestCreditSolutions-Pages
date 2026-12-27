using System.Net.Http.Json;
using NestCreditSolutions.Application.Common.Interfaces;
namespace NestCreditSolutions.Web.Services;
public sealed class SupabaseForms(IConfiguration config) : ILeadService, IContactMessageService
{
    async Task Insert(string table, object row, CancellationToken c)
    {
        using var http = new HttpClient();
        using var req = new HttpRequestMessage(HttpMethod.Post, $"{config["Supabase:Url"]}/rest/v1/{table}") { Content = JsonContent.Create(row) };
        req.Headers.Add("apikey", config["Supabase:Key"]);
        req.Headers.Add("Prefer", "return=minimal");
        (await http.SendAsync(req, c)).EnsureSuccessStatusCode();
    }
    public Task SubmitLeadAsync(string fullName, string email, string phoneNumber, string loanType, decimal? requestedAmount, string city, string area, string message, CancellationToken c = default) =>
        Insert("leads", new { full_name = fullName, email, phone_number = phoneNumber, loan_type = loanType, requested_amount = requestedAmount, city, area, message }, c);
    public Task SubmitContactMessageAsync(string name, string email, string phoneNumber, string subject, string message, string city, string area, CancellationToken c = default) =>
        Insert("contact_messages", new { name, email, phone_number = phoneNumber, subject, message, city, area }, c);
}
