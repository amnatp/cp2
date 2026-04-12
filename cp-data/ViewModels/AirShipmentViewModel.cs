namespace cp_data.ViewModels;

public class AirShipmentViewModel
{
    public ShipmentDirection ImportOrExport { get; set; }

    // Identifiers
    public string? JobNo { get; set; }
    public string? MasterJobNo { get; set; }
    public string? AwbNo { get; set; }
    public string? MawbNo { get; set; }
    public string? BookingNo { get; set; }

    // Commodity
    public string? CommodityDescription { get; set; }

    // Parties
    public string? ShipperName { get; set; }
    public string? ConsigneeName { get; set; }

    // Origin / destination
    public string? OriginCode { get; set; }
    public string? DestCode { get; set; }
    public string? AirportDeptCode { get; set; }
    public string? AirportDeptName { get; set; }
    public string? AirportDestCode { get; set; }
    public string? AirportDestName { get; set; }

    // Flight legs
    public string? FirstByAirlineId { get; set; }
    public string? FirstFlightNo { get; set; }
    public DateTime? FirstFlightDate { get; set; }
    public DateTime? EtaDate1 { get; set; }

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

    // Weight & pieces
    public decimal? Pcs { get; set; }
    public string? UomCode { get; set; }
    public decimal? GrossWeight { get; set; }
    public decimal? DocChargeWeight { get; set; }

    // Delivery
    public string? DeliveryType { get; set; }
    public string? DeliveryAgentCode { get; set; }
    public string? TruckNo { get; set; }

    // Key dates
    public DateTime? PickupDate { get; set; }
    public DateTime? SubmitEawbdate { get; set; }
    public DateTime? SubmitPreAlertDate { get; set; }
    public DateTime? ConfirmDraftHbldate { get; set; }
    public DateTime? ConfirmDraftHawbdate { get; set; }
    public DateTime? CustomsClearDate { get; set; }
    public DateTime? ImportCustomsDate { get; set; }
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? ReleaseDoDate { get; set; }

    // ATD / ATA
    public DateTime? NotifyAtdDateTime { get; set; }
    public DateTime? NotifyAtaDateTime { get; set; }
    public DateTime? Atd { get; set; }
    public DateTime? Ata { get; set; }

    // User-defined / reference
    public string? CustomerRefNo { get; set; }
    public string? UserDefine01 { get; set; }
    public string? UserDefine02 { get; set; }

    // Other
    public string? Branch { get; set; }
    public string? StatusCode { get; set; }
}
