using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class KpiEntryItem
{
    public int Id { get; set; }

    public int KpiEntryId { get; set; }

    public string SectionName { get; set; } = null!;

    public string Label { get; set; } = null!;

    public int? Total { get; set; }

    public int? Missed { get; set; }

    public string? Pct { get; set; }

    public virtual KpiEntry KpiEntry { get; set; } = null!;
}
