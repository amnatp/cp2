using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarStatusHistory
{
    public int HistoryId { get; set; }

    public string CarId { get; set; } = null!;

    public string? Status { get; set; }

    public string? ChangedBy { get; set; }

    public DateTime? ChangedAt { get; set; }

    public string? Remarks { get; set; }

    public virtual CarMain Car { get; set; } = null!;
}
