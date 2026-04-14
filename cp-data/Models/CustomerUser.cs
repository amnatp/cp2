using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CustomerUser
{
    public string Id { get; set; } = null!;

    public string? CustomerCode { get; set; }

    public string? CompanyName { get; set; }
}
