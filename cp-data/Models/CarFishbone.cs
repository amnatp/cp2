using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarFishbone
{
    public int FishboneId { get; set; }

    public string CarId { get; set; } = null!;

    public string? RootCauseType { get; set; }

    public string? MainCause { get; set; }

    public string? SubCause1 { get; set; }

    public string? SubCause2 { get; set; }

    public string? Category { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual CarMain Car { get; set; } = null!;
}
