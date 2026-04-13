using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

file static class MonthAbbr
{
    private static readonly string[] Abbr = ["JAN","FEB","MAR","APR","MAY","JUN","JUL","AUG","SEP","OCT","NOV","DEC"];
    public static string FromByte(byte m) => m >= 1 && m <= 12 ? Abbr[m - 1] : m.ToString();
}

public interface IKpiRepository
{
    Task<IEnumerable<KpiEntryDto>> GetKpiEntriesAsync(string customerIds, CancellationToken ct = default);
}

public class KpiRepository(OneDatabaseContext db) : IKpiRepository
{
    public async Task<IEnumerable<KpiEntryDto>> GetKpiEntriesAsync(string customerIds, CancellationToken ct = default)
    {
        var ids = customerIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        // Resolve short codes (e.g. "MEAJOH") to full customer IDs via SysfreightCustomerCodes
        var allCustomers = await db.Customers
            .Where(c => c.SysfreightCustomerCodes != null)
            .Select(c => new { c.Id, c.SysfreightCustomerCodes })
            .ToListAsync(ct);

        var customerDbIds = allCustomers
            .Where(c => ids.Any(code =>
                c.SysfreightCustomerCodes!
                    .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Contains(code, StringComparer.OrdinalIgnoreCase)))
            .Select(c => c.Id)
            .Distinct()
            .ToList();

        if (customerDbIds.Count == 0)
            return Enumerable.Empty<KpiEntryDto>();

        var entries = await db.KpiEntries
            .Where(e => customerDbIds.Contains(e.CustomerId))
            .Include(e => e.KpiEntryItems)
            .OrderByDescending(e => e.Year)
            .ThenByDescending(e => e.Month)
            .ToListAsync(ct);

        return entries.Select(e => new KpiEntryDto
        {
            Id          = e.Id,
            Service     = e.Service,
            Month       = MonthAbbr.FromByte(e.Month),
            Year        = e.Year,
            SubmittedBy = e.SubmittedBy,
            SubmittedAt = e.SubmittedAt,
            Items       = e.KpiEntryItems
                .Select(i => new KpiEntryItemDto
                {
                    CriterionId = i.KpiCriterionId,
                    Total       = i.Total,
                    Missed      = i.Missed,
                    Pct         = i.Pct,
                })
                .ToList(),
        });
    }
}
