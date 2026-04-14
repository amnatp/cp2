using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class RiderLocation
{
    public int RiderLocationId { get; set; }

    public string RiderLocationName { get; set; } = null!;

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? Province { get; set; }

    public string? District { get; set; }

    public string? Subdistrict { get; set; }

    public string? PostalCode { get; set; }

    public string? Country { get; set; }

    public string? PhoneNumber { get; set; }

    public string? ContactPerson { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsRemote { get; set; }

    public decimal? Distance { get; set; }

    public virtual ICollection<RiderTask> RiderTaskDeliveryLocations { get; set; } = new List<RiderTask>();

    public virtual ICollection<RiderTask> RiderTaskPickupLocations { get; set; } = new List<RiderTask>();
}
