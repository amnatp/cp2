using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class SalesPerformanceItemCharge
{
    public string? Branch { get; set; }

    public string? JobType { get; set; }

    public string JobNo { get; set; } = null!;

    public string? MawbOblNo { get; set; }

    public string? AwbBlNo { get; set; }

    public string? ShipmentType { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? Sbu { get; set; }

    public string Team { get; set; } = null!;

    public string? SalesmanCode { get; set; }

    public string? SalesmanName { get; set; }

    public string? ShipperCode { get; set; }

    public string? ShipperName { get; set; }

    public string? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? AgentCode { get; set; }

    public string? AgentName { get; set; }

    public string? VendorCode { get; set; }

    public string? VendorName { get; set; }

    public string? BillToCustomerCode { get; set; }

    public string? BillToCustomer { get; set; }

    public string? Incoterm { get; set; }

    public string? ModuleCode { get; set; }

    public string ModuleDescription { get; set; } = null!;

    public string? TypeOfJob { get; set; }

    public string? SegmentName { get; set; }

    public string? AccCode { get; set; }

    public string? AccDescription { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemDescription { get; set; }

    public string Mode { get; set; } = null!;

    public string SubAccDescription { get; set; } = null!;

    public string SubAccDescription2 { get; set; } = null!;

    public DateTime? PostDate { get; set; }

    public DateTime? Etd { get; set; }

    public DateTime? Eta { get; set; }

    public string? CountryPairCode { get; set; }

    public string? CountryPairName { get; set; }

    public string? OriginDestCountryCode { get; set; }

    public string? OriginDestCountryName { get; set; }

    public string? CountryCodeOrigin { get; set; }

    public string? CountryNameOrigin { get; set; }

    public string? OriginCode { get; set; }

    public string? OriginName { get; set; }

    public string? CountryCodeDest { get; set; }

    public string? CountryNameDest { get; set; }

    public string? DestCode { get; set; }

    public string? DestName { get; set; }

    public string? PortPairCode { get; set; }

    public string? PortPairName { get; set; }

    public string? OriginDestPortCode { get; set; }

    public string? OriginDestPortName { get; set; }

    public string? CargoType { get; set; }

    public string? ShippinglineCodeAirlineCode { get; set; }

    public int? NoOf20ftContainer { get; set; }

    public int? NoOf40ftContainer { get; set; }

    public int? NoOf45ftContainer { get; set; }

    public int? TotalTeus { get; set; }

    public decimal? TotalVolume { get; set; }

    public decimal? GrossWeight { get; set; }

    public decimal? ChargeWeight { get; set; }

    public string? CurrCodeReferPLSheet { get; set; }

    public decimal? CurrRateReferPLSheet { get; set; }

    public decimal? SellAmtReferPLSheet { get; set; }

    public decimal? AdvanceSellAmtReferPLSheet { get; set; }

    public decimal? CostAmtReferPLSheet { get; set; }

    public decimal? AdvanceCostAmtReferPLSheet { get; set; }

    public string Currency { get; set; } = null!;

    public decimal? LocalSellAmt { get; set; }

    public decimal? LocalAdvanceSellAmt { get; set; }

    public decimal? LocalCostAmt { get; set; }

    public decimal? LocalAdvanceCostAmt { get; set; }

    public decimal? InternalCost { get; set; }

    public decimal? Profit { get; set; }

    public DateTime CreateDateTime { get; set; }

    public string StatusCode { get; set; } = null!;
}
