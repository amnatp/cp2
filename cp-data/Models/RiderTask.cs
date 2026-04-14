using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class RiderTask
{
    public int TaskId { get; set; }

    public string JobId { get; set; } = null!;

    public string? Description { get; set; }

    public int PickupLocationId { get; set; }

    public int DeliveryLocationId { get; set; }

    public int? AssignedRiderId { get; set; }

    public DateOnly AssignedDate { get; set; }

    public string ShiftPeriod { get; set; } = null!;

    public int CreatedByUserId { get; set; }

    public string? TaskStatus { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? Notes { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual DeliveryRider? AssignedRider { get; set; }

    public virtual RiderLocation DeliveryLocation { get; set; } = null!;

    public virtual RiderLocation PickupLocation { get; set; } = null!;
}
