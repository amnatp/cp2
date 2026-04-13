using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

public interface IValueSpendingRepository
{
    Task<IEnumerable<ValueSpendingRowDto>> GetValueSpendingAsync(
        string customerCodes, int year, CancellationToken ct = default);
}

public class ValueSpendingRepository(OneDatabaseContext db) : IValueSpendingRepository
{
    public async Task<IEnumerable<ValueSpendingRowDto>> GetValueSpendingAsync(
        string customerCodes, int year, CancellationToken ct = default)
    {
        var codes = customerCodes
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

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
            .ToListAsync(ct);

        return result;
    }
}
