using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class VAirExportAwb
{
    public string Branch { get; set; } = null!;

    public int TrxNo { get; set; }

    public string AwbNo { get; set; } = null!;

    public string? JobNo { get; set; }

    public string? MawbNo { get; set; }

    public string? MasterJobNo { get; set; }

    public string? AccountInfo1 { get; set; }

    public string? AccountInfo2 { get; set; }

    public string? AccountInfo3 { get; set; }

    public string? AccountInfo4 { get; set; }

    public string? AccountInfo5 { get; set; }

    public string? AccountInfo6 { get; set; }

    public string? AccountInfo7 { get; set; }

    public decimal? ActualChargeWeight { get; set; }

    public string? AgentCode { get; set; }

    public string? AgentAccCode { get; set; }

    public decimal? AgentCcAmt { get; set; }

    public string? AgentIataCode { get; set; }

    public decimal? AgentPpAmt { get; set; }

    public string? AirportDeptCode { get; set; }

    public string? AirportDeptName { get; set; }

    public string? AirportDestCode { get; set; }

    public string? AirportDestName { get; set; }

    public DateTime? ArrivalDateTime { get; set; }

    public string? AsArrangeFlag { get; set; }

    public string? AwbPrefix { get; set; }

    public string? AwbPrintFlag { get; set; }

    public string? BankFlag { get; set; }

    public string? BillingInstruction { get; set; }

    public string? BillMode { get; set; }

    public string? BillToCode { get; set; }

    public string? BookingNo { get; set; }

    public decimal? BuyChargeWeight { get; set; }

    public decimal? BuyRate { get; set; }

    public decimal? BuyTotalAmt { get; set; }

    public string? CargoClass { get; set; }

    public DateTime? CargoReceiptDate { get; set; }

    public string? CarriageDeclareValue { get; set; }

    public decimal? CarrierCcAmt { get; set; }

    public decimal? CarrierPpAmt { get; set; }

    public string? CartageType { get; set; }

    public decimal? ChargeAmt { get; set; }

    public string? ChargeId { get; set; }

    public string? ChargeTableNo { get; set; }

    public string? CloseConsol { get; set; }

    public string? CollectCurrCode { get; set; }

    public decimal? CollectCurrRate { get; set; }

    public string? ColoaderCode { get; set; }

    public string? CommodityCode { get; set; }

    public string? CommodityDescription { get; set; }

    public string? CommodityDescription01 { get; set; }

    public string? CommodityDescription02 { get; set; }

    public string? CommodityDescription03 { get; set; }

    public string? CommodityDescription04 { get; set; }

    public string? CommodityDescription05 { get; set; }

    public string? CommodityDescription06 { get; set; }

    public string? CommodityDescription07 { get; set; }

    public string? CommodityDescription08 { get; set; }

    public string? CommodityDescription09 { get; set; }

    public string? CommodityDescription10 { get; set; }

    public string? CommodityDescription11 { get; set; }

    public string? CommodityDescription12 { get; set; }

    public string? CommodityDescription13 { get; set; }

    public string? CommodityDescription14 { get; set; }

    public string? ComputeFlag { get; set; }

    public DateTime? ConfirmArrivalDate { get; set; }

    public DateTime? ConfirmDepartureDate { get; set; }

    public string? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ConsigneeAccCode { get; set; }

    public string? ConsigneeAddress1 { get; set; }

    public string? ConsigneeAddress2 { get; set; }

    public string? ConsigneeAddress3 { get; set; }

    public string? ConsigneeAddress4 { get; set; }

    public string? ContrFlag { get; set; }

    public string? CopyTemplateName { get; set; }

    public string? CopyTemplateRemark { get; set; }

    public string? CurrCode { get; set; }

    public decimal? CurrRate { get; set; }

    public string? CustomDeclareValue { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerRefNo { get; set; }

    public string? DeliveryAgentCode { get; set; }

    public string? DeliveryAgentName { get; set; }

    public string? DeliveryType { get; set; }

    public string? Description { get; set; }

    public string? Description01 { get; set; }

    public string? Description02 { get; set; }

    public string? Description03 { get; set; }

    public string? Description04 { get; set; }

    public string? Description05 { get; set; }

    public string? Description06 { get; set; }

    public string? Description07 { get; set; }

    public string? Description08 { get; set; }

    public string? Description09 { get; set; }

    public string? Description10 { get; set; }

    public string? Description11 { get; set; }

    public string? Description12 { get; set; }

    public decimal? DestCcAmt { get; set; }

    public string? DestCode { get; set; }

    public string? DestName { get; set; }

    public string? DestCurrCode { get; set; }

    public decimal? DestCurrRate { get; set; }

    public decimal? Dimension { get; set; }

    public string? DimType { get; set; }

    public string? DivisionCode { get; set; }

    public decimal? DocChargeWeight { get; set; }

    public decimal? DocRate { get; set; }

    public decimal? DocTotalAmt { get; set; }

    public string? DueAgentAwbFlag01 { get; set; }

    public string? DueAgentAwbFlag02 { get; set; }

    public string? DueAgentAwbFlag03 { get; set; }

    public string? DueAgentAwbFlag04 { get; set; }

    public string? DueAgentAwbFlag05 { get; set; }

    public string? DueAgentAwbFlag06 { get; set; }

    public string? DueAgentAwbFlag07 { get; set; }

    public string? DueAgentAwbFlag08 { get; set; }

    public string? DueAgentAwbFlag09 { get; set; }

    public string? DueAgentAwbFlag10 { get; set; }

    public string? DueAgentAwbFlag11 { get; set; }

    public string? DueAgentAwbFlag12 { get; set; }

    public string? DueAgentChargeCode01 { get; set; }

    public string? DueAgentChargeCode02 { get; set; }

    public string? DueAgentChargeCode03 { get; set; }

    public string? DueAgentChargeCode04 { get; set; }

    public string? DueAgentChargeCode05 { get; set; }

    public string? DueAgentChargeCode06 { get; set; }

    public string? DueAgentChargeCode07 { get; set; }

    public string? DueAgentChargeCode08 { get; set; }

    public string? DueAgentChargeCode09 { get; set; }

    public string? DueAgentChargeCode10 { get; set; }

    public string? DueAgentChargeCode11 { get; set; }

    public string? DueAgentChargeCode12 { get; set; }

    public string? DueAgentPpCcFlag01 { get; set; }

    public string? DueAgentPpCcFlag02 { get; set; }

    public string? DueAgentPpCcFlag03 { get; set; }

    public string? DueAgentPpCcFlag04 { get; set; }

    public string? DueAgentPpCcFlag05 { get; set; }

    public string? DueAgentPpCcFlag06 { get; set; }

    public string? DueAgentPpCcFlag07 { get; set; }

    public string? DueAgentPpCcFlag08 { get; set; }

    public string? DueAgentPpCcFlag09 { get; set; }

    public string? DueAgentPpCcFlag10 { get; set; }

    public string? DueAgentPpCcFlag11 { get; set; }

    public string? DueAgentPpCcFlag12 { get; set; }

    public decimal? DueAgentRate01 { get; set; }

    public decimal? DueAgentRate02 { get; set; }

    public decimal? DueAgentRate03 { get; set; }

    public decimal? DueAgentRate04 { get; set; }

    public decimal? DueAgentRate05 { get; set; }

    public decimal? DueAgentRate06 { get; set; }

    public decimal? DueAgentRate07 { get; set; }

    public decimal? DueAgentRate08 { get; set; }

    public decimal? DueAgentRate09 { get; set; }

    public decimal? DueAgentRate10 { get; set; }

    public decimal? DueAgentRate11 { get; set; }

    public decimal? DueAgentRate12 { get; set; }

    public decimal? DueAgentTotalAmt { get; set; }

    public string? DueCarrierAwbFlag01 { get; set; }

    public string? DueCarrierAwbFlag02 { get; set; }

    public string? DueCarrierAwbFlag03 { get; set; }

    public string? DueCarrierAwbFlag04 { get; set; }

    public string? DueCarrierAwbFlag05 { get; set; }

    public string? DueCarrierAwbFlag06 { get; set; }

    public string? DueCarrierAwbFlag07 { get; set; }

    public string? DueCarrierAwbFlag08 { get; set; }

    public string? DueCarrierAwbFlag09 { get; set; }

    public string? DueCarrierAwbFlag10 { get; set; }

    public string? DueCarrierAwbFlag11 { get; set; }

    public string? DueCarrierAwbFlag12 { get; set; }

    public string? DueCarrierChargeCode01 { get; set; }

    public string? DueCarrierChargeCode02 { get; set; }

    public string? DueCarrierChargeCode03 { get; set; }

    public string? DueCarrierChargeCode04 { get; set; }

    public string? DueCarrierChargeCode05 { get; set; }

    public string? DueCarrierChargeCode06 { get; set; }

    public string? DueCarrierChargeCode07 { get; set; }

    public string? DueCarrierChargeCode08 { get; set; }

    public string? DueCarrierChargeCode09 { get; set; }

    public string? DueCarrierChargeCode10 { get; set; }

    public string? DueCarrierChargeCode11 { get; set; }

    public string? DueCarrierChargeCode12 { get; set; }

    public string? DueCarrierPpCcFlag01 { get; set; }

    public string? DueCarrierPpCcFlag02 { get; set; }

    public string? DueCarrierPpCcFlag03 { get; set; }

    public string? DueCarrierPpCcFlag04 { get; set; }

    public string? DueCarrierPpCcFlag05 { get; set; }

    public string? DueCarrierPpCcFlag06 { get; set; }

    public string? DueCarrierPpCcFlag07 { get; set; }

    public string? DueCarrierPpCcFlag08 { get; set; }

    public string? DueCarrierPpCcFlag09 { get; set; }

    public string? DueCarrierPpCcFlag10 { get; set; }

    public string? DueCarrierPpCcFlag11 { get; set; }

    public string? DueCarrierPpCcFlag12 { get; set; }

    public decimal? DueCarrierRate01 { get; set; }

    public decimal? DueCarrierRate02 { get; set; }

    public decimal? DueCarrierRate03 { get; set; }

    public decimal? DueCarrierRate04 { get; set; }

    public decimal? DueCarrierRate05 { get; set; }

    public decimal? DueCarrierRate06 { get; set; }

    public decimal? DueCarrierRate07 { get; set; }

    public decimal? DueCarrierRate08 { get; set; }

    public decimal? DueCarrierRate09 { get; set; }

    public decimal? DueCarrierRate10 { get; set; }

    public decimal? DueCarrierRate11 { get; set; }

    public decimal? DueCarrierRate12 { get; set; }

    public decimal? DueCarrierTotalAmt { get; set; }

    public byte? EdiCount { get; set; }

    public byte? EmailCount { get; set; }

    public DateTime? EtaDate1 { get; set; }

    public DateTime? EtaDate2 { get; set; }

    public DateTime? EtaDate3 { get; set; }

    public DateTime? EtaDate4 { get; set; }

    public string? ExecuteBy { get; set; }

    public DateTime? ExecuteDate { get; set; }

    public string? ExecutePlace { get; set; }

    public byte? ExportCount { get; set; }

    public byte? FaxCount { get; set; }

    public string? FirstByAirlineId { get; set; }

    public DateTime? FirstFlightDate { get; set; }

    public string? FirstFlightNo { get; set; }

    public string? FirstToDestCode { get; set; }

    public string? FourthByAirlineId { get; set; }

    public DateTime? FourthFlightDate { get; set; }

    public string? FourthFlightNo { get; set; }

    public string? FourthToDestCode { get; set; }

    public string? FrtBillPartyCode { get; set; }

    public decimal? GrossWeight { get; set; }

    public string? HandlingInfo1 { get; set; }

    public string? HandlingInfo2 { get; set; }

    public string? HandlingInfo3 { get; set; }

    public string? HawbNo { get; set; }

    public string? HouseJobNo { get; set; }

    public string? ImportJobNo { get; set; }

    public decimal? InsuranceAmt { get; set; }

    public string? InsureCurrCode { get; set; }

    public decimal? InsureLocalAmt { get; set; }

    public DateTime? JobDate { get; set; }

    public string? JobMth { get; set; }

    public string? JobType { get; set; }

    public string? KgLbFlag { get; set; }

    public string? KnownConsigneeFlag { get; set; }

    public int? LineItemNo { get; set; }

    public string? LicenseNo { get; set; }

    public decimal? LocalProfitPercent { get; set; }

    public DateTime? LodgeDate { get; set; }

    public string? ManifestConsigneeName { get; set; }

    public string? ManifestConsigneeAddress1 { get; set; }

    public string? ManifestConsigneeAddress2 { get; set; }

    public string? ManifestConsigneeAddress3 { get; set; }

    public string? ManifestConsigneeAddress4 { get; set; }

    public string? ManifestDescription1 { get; set; }

    public string? ManifestDescription2 { get; set; }

    public string? ManifestDescription3 { get; set; }

    public string? ManifestDescription4 { get; set; }

    public string? ManifestDescription5 { get; set; }

    public string? ManifestDescription6 { get; set; }

    public string? ManifestShipperName { get; set; }

    public string? ManifestShipperAddress1 { get; set; }

    public string? ManifestShipperAddress2 { get; set; }

    public string? ManifestShipperAddress3 { get; set; }

    public string? ManifestShipperAddress4 { get; set; }

    public string? NominationFlag { get; set; }

    public string? NominationRemark { get; set; }

    public int? NoOfContainer { get; set; }

    public int? NoOfHighPallet { get; set; }

    public int? NoOfLowPallet { get; set; }

    public string? NotifyCode { get; set; }

    public string? NotifyName { get; set; }

    public string? NotifyAcctCode { get; set; }

    public string? NotifyAddress1 { get; set; }

    public string? NotifyAddress2 { get; set; }

    public string? NotifyAddress3 { get; set; }

    public string? NotifyAddress4 { get; set; }

    public string? OriginCode { get; set; }

    public string? OriginName { get; set; }

    public decimal? OtherAmt { get; set; }

    public string? OtherBillPartyCode { get; set; }

    public string? OtherCharge1 { get; set; }

    public string? OtherCharge2 { get; set; }

    public string? OtherCharge3 { get; set; }

    public string? OtherChargePpCcFlag { get; set; }

    public string? OtherFlag { get; set; }

    public decimal? OtherProfitPercent { get; set; }

    public decimal? OverseasProfitPercent { get; set; }

    public int? Pcs { get; set; }

    public string? PermitNo { get; set; }

    public DateTime? PickupDate { get; set; }

    public DateTime? PickupFfDate { get; set; }

    public string? PostFlag { get; set; }

    public DateTime? PreAlertDestDate { get; set; }

    public byte? PrintCount { get; set; }

    public string? PrintDimFlag { get; set; }

    public string? ProductCode { get; set; }

    public string? QuoteNo { get; set; }

    public string? RateClassCode { get; set; }

    public decimal? RatePercent { get; set; }

    public DateTime? ReceiveFfDate { get; set; }

    public string? RecStatus { get; set; }

    public string? Remark { get; set; }

    public string? RoundingFlag { get; set; }

    public string? SalesCoordinator1 { get; set; }

    public string? SalesCoordinator2 { get; set; }

    public string? SalesDescription1 { get; set; }

    public string? SalesDescription2 { get; set; }

    public string? SalesmanCode { get; set; }

    public string? SecondByAirlineId { get; set; }

    public DateTime? SecondFlightDate { get; set; }

    public string? SecondFlightNo { get; set; }

    public string? SecondToDestCode { get; set; }

    public decimal? SellChargeWeight { get; set; }

    public decimal? SellRate { get; set; }

    public decimal? SellTotalAmt { get; set; }

    public string? ShipmentType { get; set; }

    public string? ShipMode { get; set; }

    public string? ShipperCode { get; set; }

    public string? ShipperName { get; set; }

    public string? ShipperAccCode { get; set; }

    public string? ShipperAddress1 { get; set; }

    public string? ShipperAddress2 { get; set; }

    public string? ShipperAddress3 { get; set; }

    public string? ShipperAddress4 { get; set; }

    public string? SiteCode { get; set; }

    public decimal? Slacqty { get; set; }

    public string? SlacuomCode { get; set; }

    public string? SmawbNo { get; set; }

    public string? SourceJobCreateBy { get; set; }

    public string? SummaryDescription { get; set; }

    public decimal? SupplierAmt { get; set; }

    public string? SupplierCurrCode { get; set; }

    public decimal? TactChargeWeight { get; set; }

    public decimal? TactRate { get; set; }

    public decimal? TactTotalAmt { get; set; }

    public string? TargetJobNo { get; set; }

    public string? TargetSiteCode { get; set; }

    public decimal? TaxChargeCcAmt { get; set; }

    public decimal? TaxChargePpAmt { get; set; }

    public string? TemplateName { get; set; }

    public string? TerminalCode { get; set; }

    public string? ThirdByAirlineId { get; set; }

    public DateTime? ThirdFlightDate { get; set; }

    public string? ThirdFlightNo { get; set; }

    public string? ThirdToDestCode { get; set; }

    public decimal? TotalCcAmt { get; set; }

    public decimal? TotalPpAmt { get; set; }

    public string? TransferFlag { get; set; }

    public DateTime? TrfDate { get; set; }

    public string? TrfFlag { get; set; }

    public string? TrfFormNo { get; set; }

    public string? UomCode { get; set; }

    public decimal? UserChargeWeight { get; set; }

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

    public decimal? VolumetricWeight { get; set; }

    public short? VolumetricWeightRatio { get; set; }

    public decimal? WeightChargeCcAmt { get; set; }

    public decimal? WeightChargePpAmt { get; set; }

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

    public DateTime? Atd { get; set; }

    public DateTime? Ata { get; set; }

    public string? Status { get; set; }

    public DateTime? FlightConfirmDate { get; set; }

    public string? TruckNo { get; set; }

    public DateTime? ConfirmDraftHawbdate { get; set; }

    public DateTime? SubmitEawbdate { get; set; }

    public DateTime? SubmittedToTrackingApiDate { get; set; }

    public string? FlightStatus { get; set; }

    public DateTime? DraftAwbdate { get; set; }

    public DateTime? CustomsClearDate { get; set; }

    public DateTime? NotifyAtdDateTime { get; set; }

    public DateTime? NotifyAtaDateTime { get; set; }

    public string? LastFlightNo { get; set; }

    public DateTime? SubmitPreAlertDate { get; set; }

    public DateTime? PickupDateTime { get; set; }

    public DateTime? EstimatedDeliveryDate { get; set; }

    public DateTime? DeliveredDate { get; set; }

    public DateTime? ImportCustomsDate { get; set; }

    public DateTime? ReleaseDoDate { get; set; }

    public DateTime? LatestUpdate { get; set; }

    public string? LatestUpdateBy { get; set; }
}
