namespace cp_data.ViewModels;

public class SeaShipmentViewModel
{
    public ShipmentDirection ImportOrExport { get; set; }

    // Identifiers
    public string? JobNo { get; set; }
    public string? BlNo { get; set; }
    public string? HblNo { get; set; }
    public string? BookingNo { get; set; }

    // Parties
    public string? ShipperName { get; set; }
    public string? ConsigneeName { get; set; }

    // Origin / destination
    public string? OriginCode { get; set; }
    public string? DestCode { get; set; }

    // Vessel
    public string? VesselName { get; set; }
    public string? VoyageNo { get; set; }

    // Key dates
    public DateTime? EtdDate { get; set; }
    public DateTime? EtaDate { get; set; }
    public DateTime? AtaDate { get; set; }
    public DateTime? CustomsClearDate { get; set; }
    public DateTime? DeliveryOrderReleaseDate { get; set; }
    public DateTime? ReleaseDoDate { get; set; }

    // Notify
    public DateTime? NotifyAtdDateTime { get; set; }
    public DateTime? NotifyAtaDateTime { get; set; }

    // Weight & pieces
    public int? TotalPcs { get; set; }
    public decimal? TotalGrossWeight { get; set; }

    // Delivery
    public string? DeliveryType { get; set; }
    public string? TruckNo { get; set; }

    // Reference
    public string? CustomerRefNo { get; set; }

    // Other
    public string? Branch { get; set; }
    public string? StatusCode { get; set; }
}
