using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class HarmonizedSystem
{
    public string? Section { get; set; }

    public string Hscode { get; set; } = null!;

    public string? Description { get; set; }

    public string? Parent { get; set; }

    public int? Level { get; set; }

    public virtual Section? SectionNavigation { get; set; }
}
