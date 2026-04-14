using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class Section
{
    public string Section1 { get; set; } = null!;

    public string? Name { get; set; }

    public virtual ICollection<HarmonizedSystem> HarmonizedSystems { get; set; } = new List<HarmonizedSystem>();
}
