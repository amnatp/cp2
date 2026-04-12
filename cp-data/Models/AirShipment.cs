namespace cp_data.Models;

public class AirShipment
{
    // Job-specific identifiers (null for booking records)
    public string? JobNo { get; set; }
    public string? MasterJobNo { get; set; }

    // Common identifiers
    public string? AwbNo { get; set; }
    public string? BookingNo { get; set; }
    public string? MawbNo { get; set; }

    // Commodity
    public string? CommodityDescription { get; set; }

    // Flight legs
    public string? FirstByAirlineId { get; set; }
    public DateTime? FirstFlightDate { get; set; }
    public DateTime? EtaDate1 { get; set; }
    public string? FirstFlightNo { get; set; }

    public string? SecondByAirlineId { get; set; }
    public DateTime? SecondFlightDate { get; set; }
    public DateTime? EtaDate2 { get; set; }

    public string? ThirdByAirlineId { get; set; }
    public DateTime? ThirdFlightDate { get; set; }
    public DateTime? EtaDate3 { get; set; }

    public string? FourthByAirlineId { get; set; }
    public DateTime? FourthFlightDate { get; set; }
    public DateTime? EtaDate4 { get; set; }

    public string? LastFlightNo { get; set; }

    // Parties
    public string? ShipperName { get; set; }
    public string? ConsigneeName { get; set; }

    // Delivery
    public string? DeliveryType { get; set; }
    public string? DeliveryAgentCode { get; set; }

    // Weight & pieces
    public decimal? Pcs { get; set; }
    public string? UomCode { get; set; }
    public decimal? GrossWeight { get; set; }
    public decimal? DocChargeWeight { get; set; }  // Job only

    // Origin / destination
    public string? OriginCode { get; set; }
    public string? DestCode { get; set; }
    public string? AirportDeptCode { get; set; }
    public string? AirportDeptName { get; set; }
    public string? AirportDestCode { get; set; }
    public string? AirportDestName { get; set; }

    // User-defined fields
    public string? UserDefine01 { get; set; }
    public string? UserDefine02 { get; set; }
    public string? CustomerRefNo { get; set; }

    // Key dates
    public DateTime? PickupDate { get; set; }
    public DateTime? SubmitEawbdate { get; set; }
    public DateTime? SubmitPreAlertDate { get; set; }   // Job only
    public DateTime? ConfirmDraftHbldate { get; set; }  // Booking only
    public DateTime? ConfirmDraftHawbdate { get; set; } // Job only
    public DateTime? CustomsClearDate { get; set; }
    public DateTime? ImportCustomsDate { get; set; }    // Job only
    public DateTime? EstimatedDeliveryDate { get; set; } // Job only
    public DateTime? ReleaseDoDate { get; set; }        // Job only
    public string? TruckNo { get; set; }

    // ATD / ATA
    public DateTime? NotifyAtdDateTime { get; set; }
    public DateTime? NotifyAtaDateTime { get; set; }
    public DateTime? Atd { get; set; }
    public DateTime? Ata { get; set; }

    // Other
    public string? Branch { get; set; }
    public string? StatusCode { get; set; }
}
