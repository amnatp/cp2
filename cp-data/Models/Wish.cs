using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class Wish
{
    public int Id { get; set; }

    public string WishText { get; set; } = null!;

    public string? Name { get; set; }

    public DateTime? CreatedAt { get; set; }
}
