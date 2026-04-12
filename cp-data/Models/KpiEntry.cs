using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class KpiEntry
{
    public int Id { get; set; }

    public string CustomerId { get; set; } = null!;

    public string Service { get; set; } = null!;

    public string Month { get; set; } = null!;

    public short Year { get; set; }

    public string SubmittedBy { get; set; } = null!;

    public DateTime SubmittedAt { get; set; }

    public virtual Customer Customer { get; set; } = null!;

    public virtual ICollection<KpiEntryItem> KpiEntryItems { get; set; } = new List<KpiEntryItem>();
}
