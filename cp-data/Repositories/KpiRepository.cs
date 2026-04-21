using cp_data.Data;
using cp_data.Models;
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
    Task<IEnumerable<KpiEntryDto>> GetKpiEntriesAsync(
        string customerIds, int page = 1, int pageSize = 200, CancellationToken ct = default);

    Task<int> UpsertKpiEntryAsync(
        string customerId, string submittedBy, KpiEntryCreateDto dto, CancellationToken ct = default);
}

public class KpiRepository(OneDatabaseContext db) : IKpiRepository
{
    public async Task<IEnumerable<KpiEntryDto>> GetKpiEntriesAsync(
        string customerIds, int page = 1, int pageSize = 200, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerIds))
            throw new ArgumentException("Customer IDs are required.", nameof(customerIds));

        if (page < 1)     page = 1;
        if (pageSize < 1) pageSize = 200;
        if (pageSize > 500) pageSize = 500;

        var ids = customerIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (ids.Length == 0)
            return Enumerable.Empty<KpiEntryDto>();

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
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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

    public async Task<int> UpsertKpiEntryAsync(
        string customerId, string submittedBy, KpiEntryCreateDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerId))
            throw new ArgumentException("Customer ID is required.", nameof(customerId));
        if (string.IsNullOrWhiteSpace(submittedBy))
            throw new ArgumentException("SubmittedBy is required.", nameof(submittedBy));

        var existing = await db.KpiEntries
            .Include(e => e.KpiEntryItems)
            .FirstOrDefaultAsync(
                e => e.CustomerId == customerId
                  && e.Service    == dto.Service
                  && e.Month      == dto.Month
                  && e.Year       == dto.Year,
                ct);

        if (existing is not null)
        {
            existing.SubmittedBy = submittedBy;
            existing.SubmittedAt = DateTime.UtcNow;

            db.KpiEntryItems.RemoveRange(existing.KpiEntryItems);

            foreach (var item in dto.Items)
            {
                existing.KpiEntryItems.Add(new KpiEntryItem
                {
                    KpiCriterionId = item.CriterionId,
                    Total          = item.Total,
                    Missed         = item.Missed,
                    Pct            = item.Pct,
                });
            }

            await db.SaveChangesAsync(ct);
            return existing.Id;
        }
        else
        {
            var entry = new KpiEntry
            {
                CustomerId  = customerId,
                Service     = dto.Service,
                Month       = dto.Month,
                Year        = dto.Year,
                SubmittedBy = submittedBy,
                SubmittedAt = DateTime.UtcNow,
            };

            foreach (var item in dto.Items)
            {
                entry.KpiEntryItems.Add(new KpiEntryItem
                {
                    KpiCriterionId = item.CriterionId,
                    Total          = item.Total,
                    Missed         = item.Missed,
                    Pct            = item.Pct,
                });
            }

            db.KpiEntries.Add(entry);
            await db.SaveChangesAsync(ct);
            return entry.Id;
        }
    }
}
