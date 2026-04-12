using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class VJob
{
    public string JobNo { get; set; } = null!;

    public string? AirlineCode { get; set; }

    public string? AirportDeptCode { get; set; }

    public string? AirportDeptName { get; set; }

    public string? AirportDestCode { get; set; }

    public string? AirportDestName { get; set; }

    public string? Aju { get; set; }

    public string? AwbBlNo { get; set; }

    public string? AwbBlStatus { get; set; }

    public string? AwbBlType { get; set; }

    public string? Bc11 { get; set; }

    public string? Bc2023 { get; set; }

    public string? BillingFlag { get; set; }

    public string? BillingInstruction { get; set; }

    public string? BillingRemark { get; set; }

    public string? CargoDesc { get; set; }

    public string? CargoType { get; set; }

    public decimal? ChargeRate { get; set; }

    public decimal? ChargeWeight { get; set; }

    public DateTime? CloseDateTime { get; set; }

    public string? CollectFromCode { get; set; }

    public string? CollectFromName { get; set; }

    public string? CollectFromAddress1 { get; set; }

    public string? CollectFromAddress2 { get; set; }

    public string? CollectFromAddress3 { get; set; }

    public string? CollectFromAddress4 { get; set; }

    public DateTime? CollectionDateTime { get; set; }

    public string? CollectionFromPlace { get; set; }

    public string? ColoaderCode { get; set; }

    public string? CommodityCode { get; set; }

    public string? CommodityDescription { get; set; }

    public string? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ContainerNo { get; set; }

    public decimal? CostAmt { get; set; }

    public string? CostingApproveFlag { get; set; }

    public string? CustomApproveFlag { get; set; }

    public string? CustomBrokerageFlag { get; set; }

    public string? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerRefNo { get; set; }

    public string? DeliveryAgentCode { get; set; }

    public string? DeliveryAgentName { get; set; }

    public DateTime? DeliveryDateTime { get; set; }

    public string? DeliveryInstruction1 { get; set; }

    public string? DeliveryInstruction2 { get; set; }

    public string? DeliveryInstruction3 { get; set; }

    public string? DeliveryInstruction4 { get; set; }

    public string? DeliveryInstruction5 { get; set; }

    public string? DeliveryTerm { get; set; }

    public string? DeliveryToCode { get; set; }

    public string? DeliveryToName { get; set; }

    public string? DeliveryToAddress1 { get; set; }

    public string? DeliveryToAddress2 { get; set; }

    public string? DeliveryToAddress3 { get; set; }

    public string? DeliveryToAddress4 { get; set; }

    public string? DeliveryType { get; set; }

    public string? DestCode { get; set; }

    public string? DestName { get; set; }

    public byte? EdiCount { get; set; }

    public DateTime? Eta { get; set; }

    public DateTime? Etd { get; set; }

    public string? FeederVesselName { get; set; }

    public string? FeederVoyage { get; set; }

    public string? FirstViaPortCode { get; set; }

    public string? Freetime { get; set; }

    public string? FrtPpCcFlag { get; set; }

    public string? GeneralRemark { get; set; }

    public string? GeneratingBbfeeFlag { get; set; }

    public decimal? GrossProfit { get; set; }

    public decimal? GrossWeight { get; set; }

    public string? HawbHblNo { get; set; }

    public string? HouseSeqNo { get; set; }

    public string? InvoiceCompleteFlag { get; set; }

    public decimal? InvoiceLocalAmt { get; set; }

    public string? JobCostingRemark { get; set; }

    public DateTime? JobDate { get; set; }

    public string? JobMth { get; set; }

    public string? JobType { get; set; }

    public string? LinkingToAutoJob { get; set; }

    public string? LocalJobFlag { get; set; }

    public string? MasterJobNo { get; set; }

    public string? MawbOblNo { get; set; }

    public string? MiscFlag { get; set; }

    public string? ModuleCode { get; set; }

    public string? MotherVesselName { get; set; }

    public string? MotherVoyage { get; set; }

    public string? MultiModalJobNo { get; set; }

    public int? NoOf20ftContainer { get; set; }

    public int? NoOf40ftContainer { get; set; }

    public int? NoOf45ftContainer { get; set; }

    public string? Note { get; set; }

    public string? OriginCode { get; set; }

    public string? OriginName { get; set; }

    public string? OtherPpCcFlag { get; set; }

    public decimal? Payment { get; set; }

    public string? PaymentRemark { get; set; }

    public string? PaymentInstruction { get; set; }

    public int? Pcs { get; set; }

    public string? PermitNo { get; set; }

    public string? Place { get; set; }

    public string? PlexisOnHandNo { get; set; }

    public string? PortOfDischargeCode { get; set; }

    public string? PortOfDischargeName { get; set; }

    public string? PortOfLoading { get; set; }

    public string? PortOfLoadingName { get; set; }

    public string? PostFlag { get; set; }

    public string? PpCcFlag { get; set; }

    public string? ProductCode { get; set; }

    public decimal? ProvisionCostAmt { get; set; }

    public decimal? PurchaseAmt { get; set; }

    public decimal? ReceiptAmt { get; set; }

    public string? Remark { get; set; }

    public decimal? SalesAmt { get; set; }

    public string? SalesmanCode { get; set; }

    public string? ShipmentType { get; set; }

    public string? ShipperCode { get; set; }

    public string? ShipperName { get; set; }

    public string? ShippinglineCode { get; set; }

    public string? SourceJobNo { get; set; }

    public string? SubMasterFlag { get; set; }

    public string? TemplateName { get; set; }

    public string? Termcode { get; set; }

    public string? TotalPackages { get; set; }

    public string? TransportCompanyCode { get; set; }

    public string? TransportCompanyName { get; set; }

    public string? TransportCompanyAddress1 { get; set; }

    public string? TransportCompanyAddress2 { get; set; }

    public string? TransportCompanyAddress3 { get; set; }

    public string? TransportCompanyAddress4 { get; set; }

    public string? TransportJobNo { get; set; }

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

    public decimal? Volume { get; set; }

    public string? VoyageNo { get; set; }

    public string? WorkStation { get; set; }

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

    public string? UserDefine36 { get; set; }

    public string? UserDefine37 { get; set; }

    public string? UserDefine38 { get; set; }

    public string? UserDefine39 { get; set; }

    public string? UserDefine40 { get; set; }

    public string? EdiRemark { get; set; }

    public string? LockDocumentFlag { get; set; }

    public string? MultiModalFlag { get; set; }

    public string? SourceSiteCode { get; set; }

    public string? OriginalBranchCode { get; set; }

    public string? OriginalDepartmentCode { get; set; }

    public string? BranchCode { get; set; }

    public string? DepartmentCode { get; set; }

    public string? UserDefine41 { get; set; }

    public string? UserDefine42 { get; set; }

    public string? UserDefine43 { get; set; }

    public string? UserDefine44 { get; set; }

    public string? UserDefine45 { get; set; }

    public string? UserDefine46 { get; set; }

    public string? UserDefine47 { get; set; }

    public string? UserDefine48 { get; set; }

    public string? UserDefine49 { get; set; }

    public string? UserDefine50 { get; set; }

    public string? Branch { get; set; }
}
