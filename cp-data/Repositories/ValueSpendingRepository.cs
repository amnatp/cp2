using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

public interface IValueSpendingRepository
{
    Task<IEnumerable<ValueSpendingRowDto>> GetValueSpendingAsync(
        string customerCodes, int year, int page = 1, int pageSize = 200, CancellationToken ct = default);
}

public class ValueSpendingRepository(OneDatabaseContext db) : IValueSpendingRepository
{
    public async Task<IEnumerable<ValueSpendingRowDto>> GetValueSpendingAsync(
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
            return Enumerable.Empty<ValueSpendingRowDto>();

        var result = await db.SalesPerformanceItemCharges
            .Where(s =>
                s.CustomerCode != null && codes.Contains(s.CustomerCode) &&
                s.PostDate.HasValue &&
                s.PostDate.Value.Year == year &&
                (s.LocalSellAmt.HasValue || s.LocalAdvanceSellAmt.HasValue))
            .Select(s => new
            {
                Category = (s.TypeOfJob == "DE" || s.TypeOfJob == "DI")
                    ? "CROSS BORDER"
                    : s.ModuleDescription,
                Month = s.PostDate!.Value.Month,
                s.LocalSellAmt,
                s.LocalAdvanceSellAmt,
            })
            .GroupBy(s => new { s.Category, s.Month })
            .Select(g => new ValueSpendingRowDto
            {
                Category = g.Key.Category,
                Year     = year,
                Month    = g.Key.Month,
                Amount   = g.Sum(s => s.LocalSellAmt ?? 0),
                Outlay   = g.Sum(s => s.LocalAdvanceSellAmt ?? 0),
            })
            .OrderBy(r => r.Category)
            .ThenBy(r => r.Month)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return result;
    }
}
