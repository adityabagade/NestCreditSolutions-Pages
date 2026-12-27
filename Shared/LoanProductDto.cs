using System;

namespace NestCreditSolutions.Application.DTOs;

public sealed record LoanProductDto(
    Guid Id,
    string Name,
    string Slug,
    string ShortDescription,
    string Description,
    bool IsActive,
    int DisplayOrder);