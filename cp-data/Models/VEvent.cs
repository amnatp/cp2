using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class VEvent
{
    public long EventId { get; set; }

    public DateTime InsertedDate { get; set; }

    public string? EventType { get; set; }

    public string? ReferenceId { get; set; }

    public string? TargetType { get; set; }

    public string? TargetOld { get; set; }

    public string? TargetNew { get; set; }

    public string? Comments { get; set; }

    public string JsonData { get; set; } = null!;
}
