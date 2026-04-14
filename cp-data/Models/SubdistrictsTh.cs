using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class SubdistrictsTh
{
    public int SubdistrictCode { get; set; }

    public int? DistrictCode { get; set; }

    public int? ProvinceCode { get; set; }

    public string? SubdistrictNameEn { get; set; }

    public string? SubdistrictNameTh { get; set; }

    public int? PostalCode { get; set; }

    public virtual DistrictsTh? DistrictCodeNavigation { get; set; }

    public virtual ProvincesTh? ProvinceCodeNavigation { get; set; }
}
