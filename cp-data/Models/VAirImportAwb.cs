using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class VAirImportAwb
{
    public string Branch { get; set; } = null!;

    public int TrxNo { get; set; }

    public string? AwbNo { get; set; }

    public string? JobNo { get; set; }

    public string? HawbNo { get; set; }

    public string? HouseJobNo { get; set; }

    public string? MasterJobNo { get; set; }

    public string? MawbNo { get; set; }

    public DateTime? ActualDeliveryDateTime { get; set; }

    public decimal? ActualGrossWeight { get; set; }

    public string? ActualOriginCode1 { get; set; }

    public string? ActualOriginCode2 { get; set; }

    public string? ActualOriginCode3 { get; set; }

    public string? AirExportFlag { get; set; }

    public string? ApptAgentCode { get; set; }

    public string? ApptAgentName { get; set; }

    public string? ApptAgentContact { get; set; }

    public string? ApptAgentTelephone { get; set; }

    public DateTime? ArrivalDateTime { get; set; }

    public int? AvailablePcs { get; set; }

    public string? BankDraftFlag { get; set; }

    public string? BankDraftNo { get; set; }

    public string? BankDraftStampFlag { get; set; }

    public string? BankEndorseFlag { get; set; }

    public string? BankEndorseStampFlag { get; set; }

    public string? BillingInstruction { get; set; }

    public string? BillingParty01 { get; set; }

    public string? BillingParty02 { get; set; }

    public string? BillMode { get; set; }

    public string? BillToCode { get; set; }

    public string? BrandFlag { get; set; }

    public string? BreakBulkAgentCode { get; set; }

    public string? BreakBulkAgentName { get; set; }

    public decimal? BuyRate { get; set; }

    public decimal? BuyTotalAmt { get; set; }

    public decimal? BuyTotalLocalAmt { get; set; }

    public string? CargoClass { get; set; }

    public DateTime? CargoReadyDate { get; set; }

    public DateTime? CargoReceiptDate { get; set; }

    public decimal? CarriageDeclareValue { get; set; }

    public string? CashStatusCode { get; set; }

    public decimal? CcfeePercent { get; set; }

    public decimal? ChargeWeight { get; set; }

    public string? CollectFlag { get; set; }

    public string? CollectFromCode { get; set; }

    public string? CollectFromName { get; set; }

    public string? CollectFromAddress1 { get; set; }

    public string? CollectFromAddress2 { get; set; }

    public string? CollectFromAddress3 { get; set; }

    public string? CollectFromAddress4 { get; set; }

    public DateTime? CollectionDateTime { get; set; }

    public string? CollectionFromPlace { get; set; }

    public string? CommodityCode { get; set; }

    public string? CommodityDescription { get; set; }

    public string? CommodityDescription01 { get; set; }

    public string? ComputerCode { get; set; }

    public string? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ConsigneeAddress1 { get; set; }

    public string? ConsigneeAddress2 { get; set; }

    public string? ConsigneeAddress3 { get; set; }

    public string? ConsigneeAddress4 { get; set; }

    public string? ConsigneeContact { get; set; }

    public string? ConsigneePostalCode { get; set; }

    public string? ConsigneeTelephone { get; set; }

    public string? ContrFlag { get; set; }

    public string? CopyTemplateName { get; set; }

    public string? CopyTemplateRemark { get; set; }

    public string? CountryCode { get; set; }

    public string? CreditFlag { get; set; }

    public string? CurrCode { get; set; }

    public decimal? CurrRate { get; set; }

    public string? CustomBondClearNo { get; set; }

    public string? CustomBondFlag { get; set; }

    public string? CustomBondReceiptNo { get; set; }

    public string? CustomBondStampFlag { get; set; }

    public decimal? CustomDeclareValue { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerContactName { get; set; }

    public string? CustomerRefNo { get; set; }

    public DateTime? DateAdded { get; set; }

    public DateTime? DateChanged { get; set; }

    public string? DeliveryAgentCode { get; set; }

    public string? DeliveryAgentName { get; set; }

    public string? DeliveryBy { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? DeliveryInstruction1 { get; set; }

    public string? DeliveryInstruction2 { get; set; }

    public string? DeliveryInstruction3 { get; set; }

    public string? DeliveryInstruction4 { get; set; }

    public string? DeliveryInstruction5 { get; set; }

    public string? DeliveryNo { get; set; }

    public string? DeliveryOrderFlag { get; set; }

    public short? DeliveryPcs { get; set; }

    public string? DeliveryTerm { get; set; }

    public string? DeliveryToCode { get; set; }

    public string? DeliveryToName { get; set; }

    public string? DeliveryToAddress1 { get; set; }

    public string? DeliveryToAddress2 { get; set; }

    public string? DeliveryToAddress3 { get; set; }

    public string? DeliveryToAddress4 { get; set; }

    public string? DestCode { get; set; }

    public string? DestName { get; set; }

    public string? DivisionCode { get; set; }

    public DateTime? DocReleaseDate { get; set; }

    public string? DocumentNoteFlag { get; set; }

    public decimal? DueAgentCcAmt { get; set; }

    public decimal? DueAgentPpAmt { get; set; }

    public decimal? DueCarrierCcAmt { get; set; }

    public decimal? DueCarrierPpAmt { get; set; }

    public byte? EdiCount { get; set; }

    public byte? EmailCount { get; set; }

    public string? EnquiryStatus { get; set; }

    public DateTime? EtaDate1 { get; set; }

    public DateTime? EtaDate2 { get; set; }

    public DateTime? EtaDate3 { get; set; }

    public DateTime? EtdDate1 { get; set; }

    public DateTime? EtdDate2 { get; set; }

    public DateTime? EtdDate3 { get; set; }

    public string? ExportBookingNo { get; set; }

    public byte? ExportCount { get; set; }

    public string? ExportJobNo { get; set; }

    public decimal? Factor { get; set; }

    public byte? FaxCount { get; set; }

    public decimal? FinalAmt { get; set; }

    public string? FinalCurrCode { get; set; }

    public decimal? FinalRate { get; set; }

    public DateTime? FirstFlightDate { get; set; }

    public string? FlightNo { get; set; }

    public string? FlightNo1 { get; set; }

    public string? FlightNo2 { get; set; }

    public string? FlightNo3 { get; set; }

    public string? Footer1 { get; set; }

    public string? Footer2 { get; set; }

    public string? Footer3 { get; set; }

    public string? Footer4 { get; set; }

    public decimal? FrtAmt { get; set; }

    public string? GenerateApFlag { get; set; }

    public string? GenerateInvFlag { get; set; }

    public decimal? GrossWeight { get; set; }

    public string? HsCode { get; set; }

    public decimal? IataRate { get; set; }

    public decimal? IataTotalAmt { get; set; }

    public decimal? IataTotalLocalAmt { get; set; }

    public decimal? InsuranceAmt { get; set; }

    public string? InvoiceStatusCode { get; set; }

    public string? IssuerChanged { get; set; }

    public string? IssuerCode { get; set; }

    public DateTime? JobDate { get; set; }

    public string? JobMth { get; set; }

    public string? JobType { get; set; }

    public string? KgLbFlag { get; set; }

    public string? LastSeqNo { get; set; }

    public string? Marking { get; set; }

    public string? NominationFlag { get; set; }

    public string? NominationRemark { get; set; }

    public string? NotifyCode { get; set; }

    public string? NotifyName { get; set; }

    public string? NotifyAddress1 { get; set; }

    public string? NotifyAddress2 { get; set; }

    public string? NotifyAddress3 { get; set; }

    public string? NotifyAddress4 { get; set; }

    public string? OriginAwbNo { get; set; }

    public string? OriginCode { get; set; }

    public string? OriginName { get; set; }

    public string? OriginCode1 { get; set; }

    public string? OriginCode2 { get; set; }

    public string? OriginCode3 { get; set; }

    public string? OriginMawbNo { get; set; }

    public string? OtherFlag { get; set; }

    public string? PartialNo { get; set; }

    public int? Pcs { get; set; }

    public decimal? PercentOfProfitShare { get; set; }

    public DateTime? PermitDate { get; set; }

    public string? PermitNo { get; set; }

    public string? Place { get; set; }

    public string? PostFlag { get; set; }

    public string? PpCcFlag01 { get; set; }

    public string? PpCcFlag02 { get; set; }

    public decimal? Price { get; set; }

    public byte? PrintCount { get; set; }

    public string? ProfitShareFlag { get; set; }

    public decimal? ProfitShareRate { get; set; }

    public DateTime? ProofDeliverDateTime { get; set; }

    public string? QuoteNo { get; set; }

    public string? RateClassCode { get; set; }

    public string? RateGroup { get; set; }

    public DateTime? ReceiveCallDateTime { get; set; }

    public string? RecipientName { get; set; }

    public decimal? RecoverableAmt { get; set; }

    public string? RecStatus { get; set; }

    public string? RegionCode { get; set; }

    public string? Remark { get; set; }

    public decimal? SalesAmt { get; set; }

    public string? SalesCoordinator1 { get; set; }

    public string? SalesCoordinator2 { get; set; }

    public string? SalesDescription1 { get; set; }

    public string? SalesDescription2 { get; set; }

    public string? SalesmanCode { get; set; }

    public string? SeaExportFlag { get; set; }

    public decimal? SellRate { get; set; }

    public decimal? SellTotalAmt { get; set; }

    public decimal? SellTotalLocalAmt { get; set; }

    public string? SeqNo { get; set; }

    public string? ServiceIndicator { get; set; }

    public string? ServiceLevel { get; set; }

    public string? ShipmentType { get; set; }

    public string? ShipMode { get; set; }

    public string? ShipperCode { get; set; }

    public string? ShipperName { get; set; }

    public string? ShipperAccCode { get; set; }

    public string? ShipperAddress1 { get; set; }

    public string? ShipperAddress2 { get; set; }

    public string? ShipperAddress3 { get; set; }

    public string? ShipperAddress4 { get; set; }

    public string? ShortLandedFlag { get; set; }

    public string? SiteCode { get; set; }

    public string? SmawbNo { get; set; }

    public string? SourceCreateBy { get; set; }

    public string? SourceJobCreateBy { get; set; }

    public string? SourceJobNo { get; set; }

    public string? SourceSiteCode { get; set; }

    public decimal? TaxCcAmt { get; set; }

    public decimal? TaxPpAmt { get; set; }

    public decimal? TotalCcAmt { get; set; }

    public decimal? TotalLocalAmt { get; set; }

    public int? TotalPcs { get; set; }

    public decimal? TotalPpAmt { get; set; }

    public string? TransferFlag { get; set; }

    public string? TranshipmentFlag { get; set; }

    public string? TransportCompanyCode { get; set; }

    public string? TransportCompanyName { get; set; }

    public string? TransportCompanyAddress1 { get; set; }

    public string? TransportCompanyAddress2 { get; set; }

    public string? TransportCompanyAddress3 { get; set; }

    public string? TransportCompanyAddress4 { get; set; }

    public DateTime? TrkReceiptDate { get; set; }

    public string? UlFlag { get; set; }

    public string? UomCode { get; set; }

    public string? UserDefine01 { get; set; }

    public string? UserDefine02 { get; set; }

    public string? UserDefine03 { get; set; }

    public string? UserDefine04 { get; set; }

    public string? UserDefine05 { get; set; }

    public string? UserDefine06 { get; set; }

    public string? UserDefine07 { get; set; }

    public string? UserDefine08 { get; set; }

    public string? UserDefine09 { get; set; }

    public string? UserDefine10 { get; set; }

    public string? UserDefine11 { get; set; }

    public string? UserDefine12 { get; set; }

    public string? UserDefine13 { get; set; }

    public string? UserDefine14 { get; set; }

    public string? UserDefine15 { get; set; }

    public string? UserDefine16 { get; set; }

    public string? UserDefine17 { get; set; }

    public string? UserDefine18 { get; set; }

    public string? UserDefine19 { get; set; }

    public string? UserDefine20 { get; set; }

    public decimal? ValueChargeCcAmt { get; set; }

    public decimal? ValueChargePpAmt { get; set; }

    public string? VehicleNo { get; set; }

    public string? ViaAgentCode { get; set; }

    public string? ViaAgentName { get; set; }

    public decimal? VolumetricWeight { get; set; }

    public decimal? WeightChargeCcamt { get; set; }

    public decimal? WeightChargePpamt { get; set; }

    public string? WeightValueFlag { get; set; }

    public string WorkStation { get; set; } = null!;

    public string? OriginalBranchCode { get; set; }

    public string? OriginalDepartmentCode { get; set; }

    public string? BranchCode { get; set; }

    public string? DepartmentCode { get; set; }

    public string StatusCode { get; set; } = null!;

    public string CreateBy { get; set; } = null!;

    public DateTime CreateDateTime { get; set; }

    public string UpdateBy { get; set; } = null!;

    public DateTime UpdateDateTime { get; set; }

    public string? AttachmentFlag { get; set; }

    public DateTime? CustomsClearDate { get; set; }

    public DateTime? DeliveredDate { get; set; }

    public string? HasTransport { get; set; }

    public string? HasCustoms { get; set; }

    public DateTime? ReleaseDoDate { get; set; }

    public DateTime? NotifyAtdDateTime { get; set; }

    public DateTime? NotifyAtaDateTime { get; set; }

    public string? TruckNo { get; set; }

    public DateTime? Atd { get; set; }

    public DateTime? Ata { get; set; }

    public DateTime? LatestUpdate { get; set; }

    public string? LatestUpdateBy { get; set; }
}
