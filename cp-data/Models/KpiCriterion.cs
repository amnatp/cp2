using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class KpiCriterion
{
    public int Id { get; set; }

    public string Service { get; set; } = null!;

    public string SectionGroup { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? SubLabel { get; set; }

    public string? KpiDays { get; set; }

    public string? TargetKpi { get; set; }

    public short SortOrder { get; set; }

    public bool IsActive { get; set; }

    public virtual ICollection<KpiEntryItem> KpiEntryItems { get; set; } = new List<KpiEntryItem>();
}
