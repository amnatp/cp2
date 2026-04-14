using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class TrackingBooking
{
    public int Id { get; set; }

    public string? BookingNumber { get; set; }

    public string? CarrierScaccode { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerRef { get; set; }

    public string? Status { get; set; }

    public DateTime? Atd { get; set; }

    public DateTime? Ata { get; set; }

    public DateTime? Atc { get; set; }

    public string? TrackingData { get; set; }

    public DateTime? LastUpdated { get; set; }

    public string? TrackingNote { get; set; }
}
