using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class ProvincesTh
{
    public int ProvinceCode { get; set; }

    public string? ProvinceNameEn { get; set; }

    public string? ProvinceNameTh { get; set; }

    public virtual ICollection<DistrictsTh> DistrictsThs { get; set; } = new List<DistrictsTh>();

    public virtual ICollection<SubdistrictsTh> SubdistrictsThs { get; set; } = new List<SubdistrictsTh>();
}
