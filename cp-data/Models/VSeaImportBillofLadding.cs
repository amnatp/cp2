using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class VSeaImportBillofLadding
{
    public string Branch { get; set; } = null!;

    public int TrxNo { get; set; }

    public decimal? AgentCcAmt { get; set; }

    public string? AgentCode { get; set; }

    public decimal? AgentPpAmt { get; set; }

    public string? AirExportFlag { get; set; }

    public string? AlsoNotifyCode { get; set; }

    public string? AlsoNotifyName { get; set; }

    public string? AlsoNotifyAcctCode { get; set; }

    public string? AlsoNotifyAddress1 { get; set; }

    public string? AlsoNotifyAddress2 { get; set; }

    public string? AlsoNotifyAddress3 { get; set; }

    public string? AlsoNotifyAddress4 { get; set; }

    public string? AlternateBlNo { get; set; }

    public string? AppointAgentCode { get; set; }

    public string? AppointAgentName { get; set; }

    public string? AppointAgentAddress1 { get; set; }

    public string? AppointAgentAddress2 { get; set; }

    public string? AppointAgentAddress3 { get; set; }

    public string? AppointAgentAddress4 { get; set; }

    public string? AppointAgentContactName { get; set; }

    public string? AppointAgentFax { get; set; }

    public string? AppointAgentTelephone { get; set; }

    public DateTime? ArrivalDateTime { get; set; }

    public string? BarCode { get; set; }

    public DateTime? BillingDate { get; set; }

    public string? BillingInstruction { get; set; }

    public string? BillMode { get; set; }

    public string? BillToCode { get; set; }

    public DateTime? BlIssueDate { get; set; }

    public string? BlIssuePlace { get; set; }

    public string BlNo { get; set; } = null!;

    public string? BlType { get; set; }

    public string? BreakBulkAgentCode { get; set; }

    public string? BreakBulkAgentName { get; set; }

    public string? BreakBulkAgentAddress1 { get; set; }

    public string? BreakBulkAgentAddress2 { get; set; }

    public string? BreakBulkAgentAddress3 { get; set; }

    public string? BreakBulkAgentAddress4 { get; set; }

    public string? ByWhom { get; set; }

    public string? CargoClass { get; set; }

    public DateTime? CargoCollectionDate { get; set; }

    public DateTime? CargoRcvDate { get; set; }

    public DateTime? CargoReadyDate { get; set; }

    public DateTime? CargoReceiptDate { get; set; }

    public string? CargoType { get; set; }

    public decimal? CarrierCcAmt { get; set; }

    public decimal? CarrierPpAmt { get; set; }

    public string? CfsChargeInstruction { get; set; }

    public decimal? ChargeCollectAmt { get; set; }

    public string? ChargeCollectRemark { get; set; }

    public string? ClearBy { get; set; }

    public DateTime? ClearDateTime { get; set; }

    public string? ClearingRemark { get; set; }

    public string? ClientCode { get; set; }

    public decimal? CollectCashAmt { get; set; }

    public DateTime? CollectDateTime { get; set; }

    public string? CollectFromCode { get; set; }

    public string? CollectFromName { get; set; }

    public string? CollectFromAddress1 { get; set; }

    public string? CollectFromAddress2 { get; set; }

    public string? CollectFromAddress3 { get; set; }

    public string? CollectFromAddress4 { get; set; }

    public string? CollectFromContactName { get; set; }

    public string? CollectionFromPlace { get; set; }

    public string? ColoaderCode { get; set; }

    public string? ColoaderName { get; set; }

    public string? ColoaderRefNo { get; set; }

    public string? CommodityCode { get; set; }

    public string? CommodityDescription { get; set; }

    public string? CommodityDescription01 { get; set; }

    public string? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ConsigneeAccCode { get; set; }

    public string? ConsigneeAddress1 { get; set; }

    public string? ConsigneeAddress2 { get; set; }

    public string? ConsigneeAddress3 { get; set; }

    public string? ConsigneeAddress4 { get; set; }

    public string? ConsigneeContact { get; set; }

    public string? ConsigneePostalCode { get; set; }

    public string? ConsigneeTelephone { get; set; }

    public string? ContainerNo { get; set; }

    public string? ContainerNoType { get; set; }

    public string? ContainerSealNo { get; set; }

    public string? ContainerSealNoType { get; set; }

    public string? ContrFlag { get; set; }

    public string? CopyTemplateName { get; set; }

    public string? CopyTemplateRemark { get; set; }

    public string? CrNo { get; set; }

    public string? CurrCode { get; set; }

    public decimal? CurrRate { get; set; }

    public decimal? CustomDeclareValue { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerContactName { get; set; }

    public string? CustomerRefNo { get; set; }

    public string? DeliveryAgentCode { get; set; }

    public string? DeliveryAgentName { get; set; }

    public string? DeliveryAgentAddress1 { get; set; }

    public string? DeliveryAgentAddress2 { get; set; }

    public string? DeliveryAgentAddress3 { get; set; }

    public string? DeliveryAgentAddress4 { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? DeliveryInstruction1 { get; set; }

    public string? DeliveryInstruction2 { get; set; }

    public string? DeliveryInstruction3 { get; set; }

    public string? DeliveryInstruction4 { get; set; }

    public string? DeliveryInstruction5 { get; set; }

    public string? DeliveryInstruction6 { get; set; }

    public string? DeliveryInstruction7 { get; set; }

    public string? DeliveryInstruction8 { get; set; }

    public string? DeliveryInstructionTemplateName { get; set; }

    public string? DeliveryNo { get; set; }

    public string? DeliveryOrderNo { get; set; }

    public string? DeliveryOrderReadyFlag { get; set; }

    public string? DeliveryOrderReadyRemark { get; set; }

    public DateTime? DeliveryOrderReleaseDate { get; set; }

    public string? DeliveryOrderReleaseTo { get; set; }

    public int? DeliveryPcs { get; set; }

    public string? DeliveryToCode { get; set; }

    public string? DeliveryToName { get; set; }

    public string? DeliveryToAddress1 { get; set; }

    public string? DeliveryToAddress2 { get; set; }

    public string? DeliveryToAddress3 { get; set; }

    public string? DeliveryToAddress4 { get; set; }

    public string? DeliveryToContactName { get; set; }

    public string? DeliveryType { get; set; }

    public int? DemurrageFreeDay { get; set; }

    public string? DepotCode { get; set; }

    public string? DepotName { get; set; }

    public string? DepotAddress1 { get; set; }

    public string? DepotAddress2 { get; set; }

    public string? DepotAddress3 { get; set; }

    public string? DepotAddress4 { get; set; }

    public string? DepotInstruction1 { get; set; }

    public string? DepotInstruction2 { get; set; }

    public string? DepotInstruction3 { get; set; }

    public string? DepotInstruction4 { get; set; }

    public string? DescrepancyDesc { get; set; }

    public string? DestCargoType { get; set; }

    public string? DestCode { get; set; }

    public DateTime? DestEta { get; set; }

    public string? DestName { get; set; }

    public int? DetentionFreeDay { get; set; }

    public string? DgFlag { get; set; }

    public string? DivisionCode { get; set; }

    public DateTime? DocRcvDate { get; set; }

    public byte? EdiCount { get; set; }

    public byte? EmailCount { get; set; }

    public DateTime? EmptyContainerDateTime { get; set; }

    public DateTime? EtaDate { get; set; }

    public DateTime? EtdDate { get; set; }

    public string? ExportBookingNo { get; set; }

    public string? ExportColoaderCode { get; set; }

    public string? ExportColoaderName { get; set; }

    public string? ExportColoaderRefNo { get; set; }

    public byte? ExportCount { get; set; }

    public DateTime? ExportEta { get; set; }

    public DateTime? ExportEtd { get; set; }

    public string? ExportJobNo { get; set; }

    public string? ExportNote { get; set; }

    public string? ExportPortOfDischargeCode { get; set; }

    public string? ExportVesselCode { get; set; }

    public string? ExportVesselName { get; set; }

    public string? ExportVoyage { get; set; }

    public byte? FaxCount { get; set; }

    public string? FeederVesselName { get; set; }

    public string? FeederVoyage { get; set; }

    public string? FifthViaPortCode { get; set; }

    public string? FirstViaPortCode { get; set; }

    public DateTime? FirstViaEtaDate { get; set; }

    public string? FlashPoint { get; set; }

    public string? Footer1 { get; set; }

    public string? Footer2 { get; set; }

    public string? Footer3 { get; set; }

    public string? Footer4 { get; set; }

    public string? Footer5 { get; set; }

    public string? FooterTemplateName { get; set; }

    public string? FourthViaPortCode { get; set; }

    public string? FrtBillPartyCode { get; set; }

    public string? FrtPpCcFlag { get; set; }

    public string? HaulierRemark { get; set; }

    public string? HblNo { get; set; }

    public string? HouseJobNo { get; set; }

    public string? Imco { get; set; }

    public string? ImportCurrCode { get; set; }

    public decimal? ImportRate { get; set; }

    public decimal? InsuranceAmt { get; set; }

    public string? IssueBy { get; set; }

    public DateTime? JobDate { get; set; }

    public string? JobMth { get; set; }

    public string? JobNo { get; set; }

    public string? JobType { get; set; }

    public DateTime? LadenDate { get; set; }

    public string? LetterOfCreditNo { get; set; }

    public string? Marking { get; set; }

    public decimal? MasterGrossWeight { get; set; }

    public string? MasterJobNo { get; set; }

    public int? MasterPcs { get; set; }

    public decimal? MasterVolume { get; set; }

    public string? MotherVesselName { get; set; }

    public string? MotherVoyage { get; set; }

    public string? NblNo { get; set; }

    public string? NominationFlag { get; set; }

    public string? NominationRemark { get; set; }

    public int? NoOf20ftContainer { get; set; }

    public int? NoOf40ftContainer { get; set; }

    public int? NoOf45ftContainer { get; set; }

    public byte? NoOfOriginBl { get; set; }

    public string? Note { get; set; }

    public string? NotifyCode { get; set; }

    public string? NotifyName { get; set; }

    public string? NotifyAcctCode { get; set; }

    public string? NotifyAddress1 { get; set; }

    public string? NotifyAddress2 { get; set; }

    public string? NotifyAddress3 { get; set; }

    public string? NotifyAddress4 { get; set; }

    public string? NvoccCode { get; set; }

    public string? OblNo { get; set; }

    public string? OriginBlNo { get; set; }

    public string? OriginCode { get; set; }

    public string? OriginName { get; set; }

    public string? OtherBillPartyCode { get; set; }

    public string? OtherPpCcFlag { get; set; }

    public string? PayableAmt { get; set; }

    public string? PermitFlag { get; set; }

    public string? PermitNo { get; set; }

    public string? PhoneNo { get; set; }

    public string? Place { get; set; }

    public string? PlaceOfDelivery { get; set; }

    public string? PlaceOfReceipt { get; set; }

    public string? PortOfDischargeCode { get; set; }

    public string? PortOfDischargeName { get; set; }

    public string? PortOfLoadingCode { get; set; }

    public string? PortOfLoadingName { get; set; }

    public string? PpAt { get; set; }

    public string? PrincipleAgentCode { get; set; }

    public byte? PrintCount { get; set; }

    public string? Psn { get; set; }

    public string? QuotationNo { get; set; }

    public string? RateGroup { get; set; }

    public decimal? Rebate { get; set; }

    public string? RebateFlag { get; set; }

    public decimal? RebatePerShp { get; set; }

    public string? RecStatus { get; set; }

    public string? Remark { get; set; }

    public string? SalesCoordinator1 { get; set; }

    public string? SalesCoordinator2 { get; set; }

    public string? SalesDescription1 { get; set; }

    public string? SalesDescription2 { get; set; }

    public string? SalesmanCode { get; set; }

    public string? SblNo { get; set; }

    public string? ScnCode { get; set; }

    public string? SeaExportFlag { get; set; }

    public string? SecondViaPortCode { get; set; }

    public string? ServiceLevel { get; set; }

    public DateTime? ShipDate { get; set; }

    public string? ShipmentId { get; set; }

    public string? ShipmentType { get; set; }

    public string? ShipMode { get; set; }

    public string? ShipperCode { get; set; }

    public string? ShipperName { get; set; }

    public string? ShipperAccCode { get; set; }

    public string? ShipperAddress1 { get; set; }

    public string? ShipperAddress2 { get; set; }

    public string? ShipperAddress3 { get; set; }

    public string? ShipperAddress4 { get; set; }

    public string? ShippinglineCode { get; set; }

    public string? SiteCode { get; set; }

    public string? SmkShipAgentCode { get; set; }

    public string? SourceCompanyCode { get; set; }

    public string? SourceCreateBy { get; set; }

    public string? SourceJobCreateBy { get; set; }

    public string? SourceJobNo { get; set; }

    public int? SourceJobTrxNo { get; set; }

    public string? SourceSiteCode { get; set; }

    public string? SubMasterFlag { get; set; }

    public string? SupplierCurrCode { get; set; }

    public DateTime? SwitchBlIssueDate { get; set; }

    public string? SwitchBlIssuePlace { get; set; }

    public string? SwitchConsigneeCode { get; set; }

    public string? SwitchConsigneeName { get; set; }

    public string? SwitchConsigneeAddress1 { get; set; }

    public string? SwitchConsigneeAddress2 { get; set; }

    public string? SwitchConsigneeAddress3 { get; set; }

    public string? SwitchConsigneeAddress4 { get; set; }

    public string? SwitchDeliveryAgentCode { get; set; }

    public string? SwitchDeliveryAgentName { get; set; }

    public string? SwitchDeliveryAgentAddress1 { get; set; }

    public string? SwitchDeliveryAgentAddress2 { get; set; }

    public string? SwitchDeliveryAgentAddress3 { get; set; }

    public string? SwitchDeliveryAgentAddress4 { get; set; }

    public DateTime? SwitchLadenDate { get; set; }

    public string? SwitchNotifyCode { get; set; }

    public string? SwitchNotifyName { get; set; }

    public string? SwitchNotifyAddress1 { get; set; }

    public string? SwitchNotifyAddress2 { get; set; }

    public string? SwitchNotifyAddress3 { get; set; }

    public string? SwitchNotifyAddress4 { get; set; }

    public string? SwitchShipperCode { get; set; }

    public string? SwitchShipperName { get; set; }

    public string? SwitchShipperAddress1 { get; set; }

    public string? SwitchShipperAddress2 { get; set; }

    public string? SwitchShipperAddress3 { get; set; }

    public string? SwitchShipperAddress4 { get; set; }

    public string? SwitchVesselName { get; set; }

    public string? SwitchVoyageNo { get; set; }

    public string? TableName { get; set; }

    public string? TallyBy { get; set; }

    public string? TargetCompanyCode { get; set; }

    public string? TargetJobNo { get; set; }

    public string? TargetSiteCode { get; set; }

    public decimal? TaxCcAmt { get; set; }

    public decimal? TaxPpAmt { get; set; }

    public string? TelexReleaseFlag { get; set; }

    public string? TemplateName { get; set; }

    public string? Terminal { get; set; }

    public string? ThirdViaPortCode { get; set; }

    public decimal? TotalActualVolume { get; set; }

    public decimal? TotalChargeWeight { get; set; }

    public string? TotalContainer { get; set; }

    public decimal? TotalGrossWeight { get; set; }

    public int? TotalPcs { get; set; }

    public decimal? TotalVolume { get; set; }

    public decimal? TranshipmentAmt { get; set; }

    public string? TranshipmentCurrCode { get; set; }

    public string? TranshipmentFlag { get; set; }

    public decimal? TranshipmentRate { get; set; }

    public string? TranshipmentRateRemark { get; set; }

    public string? TransportCompanyCode { get; set; }

    public string? TransportCompanyName { get; set; }

    public string? TransportCompanyAddress1 { get; set; }

    public string? TransportCompanyAddress2 { get; set; }

    public string? TransportCompanyAddress3 { get; set; }

    public string? TransportCompanyAddress4 { get; set; }

    public string? TransportCompanyContactName { get; set; }

    public string? TransportCompanyFax { get; set; }

    public string? TransportCompanyTelephone { get; set; }

    public DateTime? TrkReceiptDate { get; set; }

    public DateTime? TrkRcvDate { get; set; }

    public string? TruckerCode { get; set; }

    public string? TruckerName { get; set; }

    public DateTime? TruckingDate { get; set; }

    public DateTime? TruckInDateTime { get; set; }

    public DateTime? TruckOutDateTime { get; set; }

    public string? UcrNo { get; set; }

    public string? UnNo { get; set; }

    public DateTime? UnstuffDate { get; set; }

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

    public string? UserGroup { get; set; }

    public string? VesselCode { get; set; }

    public string? VesselName { get; set; }

    public string? VoyageNo { get; set; }

    public string? WarehouseChargeTemplateName { get; set; }

    public string? YardCode { get; set; }

    public string? YardName { get; set; }

    public string? YardAddress1 { get; set; }

    public string? YardAddress2 { get; set; }

    public string? YardAddress3 { get; set; }

    public string? YardAddress4 { get; set; }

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

    public string? UserDefine21 { get; set; }

    public string? UserDefine22 { get; set; }

    public string? UserDefine23 { get; set; }

    public string? UserDefine24 { get; set; }

    public string? UserDefine25 { get; set; }

    public string? UserDefine26 { get; set; }

    public string? UserDefine27 { get; set; }

    public string? UserDefine28 { get; set; }

    public string? UserDefine29 { get; set; }

    public string? UserDefine30 { get; set; }

    public string? UserDefine31 { get; set; }

    public string? UserDefine32 { get; set; }

    public string? UserDefine33 { get; set; }

    public string? UserDefine34 { get; set; }

    public string? UserDefine35 { get; set; }

    public DateTime? PickupDate { get; set; }

    public DateTime? ConfirmDraftHbldate { get; set; }

    public DateTime? SubmitEawbdate { get; set; }

    public DateTime? SubmittedToTrackingApiDate { get; set; }

    public string? FlightStatus { get; set; }

    public DateTime? DraftBldate { get; set; }

    public DateTime? CustomsClearDate { get; set; }

    public DateTime? PreAlertDestDate { get; set; }

    public DateTime? SubmitAmsdate { get; set; }

    public DateTime? SubmitVgmdate { get; set; }

    public DateTime? NotifyAtdDateTime { get; set; }

    public DateTime? NotifyAtaDateTime { get; set; }

    public DateTime? Atd { get; set; }

    public DateTime? Ata { get; set; }

    public DateTime? SubmitSidate { get; set; }

    public string? TruckNo { get; set; }

    public string? BookingNo { get; set; }

    public DateTime? ReleaseDoDate { get; set; }

    public DateTime? DeliveryDateTime { get; set; }
}
