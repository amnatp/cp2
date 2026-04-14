using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class DeliveryRider
{
    public int RiderId { get; set; }

    public string FullName { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public string? Status { get; set; }

    public decimal? CurrentLatitude { get; set; }

    public decimal? CurrentLongitude { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RiderTask> RiderTasks { get; set; } = new List<RiderTask>();
}
