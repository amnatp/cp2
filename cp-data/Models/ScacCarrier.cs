using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class ScacCarrier
{
    public string Scaccode { get; set; } = null!;

    public string CarrierName { get; set; } = null!;

    public string CarrierNameAbbr { get; set; } = null!;
}
