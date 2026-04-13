using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class KpiEntryItem
{
    public int Id { get; set; }

    public int KpiEntryId { get; set; }

    public int KpiCriterionId { get; set; }

    public int? Total { get; set; }

    public int? Missed { get; set; }

    public decimal? Pct { get; set; }

    public virtual KpiCriterion KpiCriterion { get; set; } = null!;

    public virtual KpiEntry KpiEntry { get; set; } = null!;
}
