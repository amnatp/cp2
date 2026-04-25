using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

public interface IValueSpendingRepository
{
    Task<ValueSpendingResponseDto> GetValueSpendingAsync(
        string customerCodes, int year, CancellationToken ct = default);
}

public class ValueSpendingRepository(OneDatabaseContext db) : IValueSpendingRepository
{
    public async Task<ValueSpendingResponseDto> GetValueSpendingAsync(
        string customerCodes, int year, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerCodes))
            throw new ArgumentException("Customer codes are required.", nameof(customerCodes));

        if (year < 2000 || year > DateTime.UtcNow.Year + 1)
            throw new ArgumentOutOfRangeException(nameof(year), $"Year {year} is outside the valid range.");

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

        var rawRows = await baseQuery
            .Select(s => new
            {
                Category = (s.TypeOfJob == "DE" || s.TypeOfJob == "DI")
                    ? "CROSS BORDER"
                    : s.ModuleDescription,
                SegmentName = s.SegmentName ?? "",
                Month = s.PostDate!.Value.Month,
                s.LocalSellAmt,
                s.LocalAdvanceSellAmt,
            })
            .ToListAsync(ct);

        var result = rawRows
            .GroupBy(s => new { s.Category, Segment = NormalizeSegment(s.SegmentName), s.Month })
            .Select(g => new ValueSpendingRowDto
            {
                Category    = g.Key.Category,
                ChargeGroup = g.Key.Segment,
                Year        = year,
                Month       = g.Key.Month,
                Amount      = g.Sum(s => s.LocalSellAmt ?? 0),
                Outlay      = g.Sum(s => s.LocalAdvanceSellAmt ?? 0),
            })
            .OrderBy(r => r.Category)
            .ThenBy(r => r.ChargeGroup)
            .ThenBy(r => r.Month)
            .ToList();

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

    private static string NormalizeSegment(string segment)
    {
        var s = segment.Replace(" ", "-").Replace("(", "").Replace(")", "").ToUpperInvariant();
        return s switch
        {
            var x when x.StartsWith("SEA-EXPORT")  => "Freight",
            var x when x.StartsWith("SEA-IMPORT")  => "Freight",
            var x when x.StartsWith("AIR-EXPORT")  => "Freight",
            var x when x.StartsWith("AIR-IMPORT")  => "Freight",
            var x when x.StartsWith("CROSS-BORDER") || x.StartsWith("CROSSBORDER")
                    || x.Contains("CROSS-BORDER-SERVICE") || x.Contains("CROSSBORDERSERVICE") => "Cross Border",
            var x when x.StartsWith("CUSTOMS")      => "Customs",
            var x when x.StartsWith("INLAND")       => "Inland",
            var x when x.Contains("TRANSPORT-ADVANCE") || x.Contains("TRANSPORTADVANCE") || x.StartsWith("TRANSPORT") => "Transport",
            _ => string.IsNullOrWhiteSpace(segment) ? "(Unspecified)" : segment,
        };
    }
}
