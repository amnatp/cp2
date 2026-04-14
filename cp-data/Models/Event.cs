using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class Event
{
    public long EventId { get; set; }

    public DateTime InsertedDate { get; set; }

    public DateTime? LastUpdatedDate { get; set; }

    public string JsonData { get; set; } = null!;

    public string EventType { get; set; } = null!;

    public string? User { get; set; }
}
