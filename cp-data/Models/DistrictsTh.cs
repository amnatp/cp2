using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class DistrictsTh
{
    public int DistrictCode { get; set; }

    public int? ProvinceCode { get; set; }

    public string? DistrictNameEn { get; set; }

    public string? DistrictNameTh { get; set; }

    public int? PostalCode { get; set; }

    public virtual ProvincesTh? ProvinceCodeNavigation { get; set; }

    public virtual ICollection<SubdistrictsTh> SubdistrictsThs { get; set; } = new List<SubdistrictsTh>();
}
