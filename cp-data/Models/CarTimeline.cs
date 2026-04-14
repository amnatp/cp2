using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarTimeline
{
    public int TimelineId { get; set; }

    public string CarId { get; set; } = null!;

    public DateOnly EventDate { get; set; }

    public TimeOnly EventTime { get; set; }

    public string? ActionBy { get; set; }

    public string? Details { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CarMain Car { get; set; } = null!;
}
