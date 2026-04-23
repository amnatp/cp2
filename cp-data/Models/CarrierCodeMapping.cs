using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarrierCodeMapping
{
    public string CarrierCode { get; set; } = null!;

    public string SysFreightCode { get; set; } = null!;

    public string? CarrierName { get; set; }
}
