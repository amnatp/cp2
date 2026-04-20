using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

public interface IValueSpendingRepository
{
    Task<ValueSpendingResponseDto> GetValueSpendingAsync(
        string customerCodes, int year, int page = 1, int pageSize = 200, CancellationToken ct = default);
}

public class ValueSpendingRepository(OneDatabaseContext db) : IValueSpendingRepository
{
    public async Task<ValueSpendingResponseDto> GetValueSpendingAsync(
        string customerCodes, int year, int page = 1, int pageSize = 200, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerCodes))
            throw new ArgumentException("Customer codes are required.", nameof(customerCodes));

        if (year < 2000 || year > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(year), $"Year {year} is outside the valid range.");

        if (page < 1)     page = 1;
        if (pageSize < 1) pageSize = 200;
        if (pageSize > 500) pageSize = 500;

        var codes = customerCodes
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (codes.Length == 0)
            return new ValueSpendingResponseDto();

        var baseQuery = db.SalesPerformanceItemCharges
            .Where(s =>
                s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                s.PostDate.HasValue &&
                s.PostDate.Value.Year == year &&
                (s.LocalSellAmt.HasValue || s.LocalAdvanceSellAmt.HasValue));

        var result = await baseQuery
            .Select(s => new
            {
                Category = (s.TypeOfJob == "DE" || s.TypeOfJob == "DI")
                    ? "CROSS BORDER"
                    : s.ModuleDescription,
                ChargeGroup = s.SubAccDescription ?? "",
                Month = s.PostDate!.Value.Month,
                s.LocalSellAmt,
                s.LocalAdvanceSellAmt,
            })
            .GroupBy(s => new { s.Category, s.ChargeGroup, s.Month })
            .Select(g => new ValueSpendingRowDto
            {
                Category    = g.Key.Category,
                ChargeGroup = g.Key.ChargeGroup,
                Year        = year,
                Month       = g.Key.Month,
                Amount      = g.Sum(s => s.LocalSellAmt ?? 0),
                Outlay      = g.Sum(s => s.LocalAdvanceSellAmt ?? 0),
            })
            .OrderBy(r => r.Category)
            .ThenBy(r => r.ChargeGroup)
            .ThenBy(r => r.Month)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var demurrage = await db.SalesPerformanceItemCharges
            .Where(s =>
                s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                s.PostDate.HasValue &&
                s.PostDate.Value.Year == year &&
                s.ItemDescription != null &&
                EF.Functions.Like(s.ItemDescription, "%DEMURRAGE%"))
            .GroupBy(s => s.PostDate!.Value.Month)
            .Select(g => new MonthlyAmountDto { Month = g.Key, Amount = g.Sum(s => (s.LocalSellAmt ?? 0) + (s.LocalAdvanceSellAmt ?? 0)) })
            .ToListAsync(ct);

        var detention = await db.SalesPerformanceItemCharges
            .Where(s =>
                s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                s.PostDate.HasValue &&
                s.PostDate.Value.Year == year &&
                s.ItemDescription != null &&
                EF.Functions.Like(s.ItemDescription, "%DETENTION%"))
            .GroupBy(s => s.PostDate!.Value.Month)
            .Select(g => new MonthlyAmountDto { Month = g.Key, Amount = g.Sum(s => (s.LocalSellAmt ?? 0) + (s.LocalAdvanceSellAmt ?? 0)) })
            .ToListAsync(ct);

        return new ValueSpendingResponseDto
        {
            Rows      = result,
            Demurrage = demurrage,
            Detention = detention,
            LaborTransport = await db.SalesPerformanceItemCharges
                .Where(s =>
                    s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                    s.PostDate.HasValue &&
                    s.PostDate.Value.Year == year &&
                    s.ItemDescription != null &&
                    (EF.Functions.Like(s.ItemDescription, "%Labour%") || EF.Functions.Like(s.ItemDescription, "%Labor%")) &&
                    s.AccDescription == "Transport")
                .GroupBy(s => s.PostDate!.Value.Month)
                .Select(g => new MonthlyAmountDto { Month = g.Key, Amount = g.Sum(s => (s.LocalSellAmt ?? 0) + (s.LocalAdvanceSellAmt ?? 0)) })
                .ToListAsync(ct),
            LaborCustoms = await db.SalesPerformanceItemCharges
                .Where(s =>
                    s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                    s.PostDate.HasValue &&
                    s.PostDate.Value.Year == year &&
                    s.ItemDescription != null &&
                    (EF.Functions.Like(s.ItemDescription, "%Labour%") || EF.Functions.Like(s.ItemDescription, "%Labor%")) &&
                    s.AccDescription == "Customs Broker")
                .GroupBy(s => s.PostDate!.Value.Month)
                .Select(g => new MonthlyAmountDto { Month = g.Key, Amount = g.Sum(s => (s.LocalSellAmt ?? 0) + (s.LocalAdvanceSellAmt ?? 0)) })
                .ToListAsync(ct),
        };
    }
}
