using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class Customer
{
    public string Id { get; set; } = null!;

    public string? Branch { get; set; }

    public string? SalesTeam { get; set; }

    public string? SalesOwner { get; set; }

    public string? Name { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? PostalCode { get; set; }

    public string? IndustryEstate { get; set; }

    public string? CustomerSize { get; set; }

    public string? SalesStage { get; set; }

    public string? Vertical { get; set; }

    public string? Industry { get; set; }

    public string? Commodities { get; set; }

    public string? Status { get; set; }

    public string? Type { get; set; }

    public string? CustomerOverallKeyChallenges { get; set; }

    public string? CustomerRelationShipLevel { get; set; }

    public string? Country { get; set; }

    public string? CusMobile { get; set; }

    public string? CusPhone { get; set; }

    public string? CusMail { get; set; }

    public string? CusOfficialSoicalId { get; set; }

    public string? CusWebsite { get; set; }

    public string? GeneralInformation { get; set; }

    public string? BusinessOpportunities { get; set; }

    public string? GoogleMap { get; set; }

    public string? CurrentTransportProvider { get; set; }

    public DateTime? TransportContractEndAt { get; set; }

    public string? CurrentWarehouseProvider { get; set; }

    public string? WarehouseServiceEndAt { get; set; }

    public string? CurrentDistributionProvider { get; set; }

    public string? DistributionServiceEndAt { get; set; }

    public string? WiceShareCompareToTotal { get; set; }

    public string? Competitors { get; set; }

    public string? SeasonalityFluctuation { get; set; }

    public string? CustomerProfile { get; set; }

    public string? VolumeTrendYoYBySegment { get; set; }

    public string? HowToWinBusinessByTradelane { get; set; }

    public string? AverageVolumePerDay { get; set; }

    public string? OperatingFlow { get; set; }

    public string? DevelopCommunicationStrategyWithKey { get; set; }

    public string? ProgramToVisitCustomer { get; set; }

    public string? NetworkingWithAgentOrWiceBranches { get; set; }

    public string? CarrierSelectionCriteriaBothInboundOutboundFullLoadInOut { get; set; }

    public string? HowToDigitalizeProcessWithCustomer { get; set; }

    public string? LogisticsCost { get; set; }

    public bool? IsDisabled { get; set; }

    public string? ContactName { get; set; }

    public string? ContactPosition { get; set; }

    public string? ContactDepartment { get; set; }

    public string? ContactPhone { get; set; }

    public string? ContactEmail { get; set; }

    public string? ContactLineId { get; set; }

    public string? ContactRelationShipLevel { get; set; }

    public DateTime? CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? NoteAndFollowUp { get; set; }

    public int? TargetSeaExportVolume { get; set; }

    public int? TargetSeaImportVolume { get; set; }

    public decimal? TargetAirExportVolume { get; set; }

    public decimal? TargetAirImportVolume { get; set; }

    public int? TargetTransportVolume { get; set; }

    public int? TargetCustomsVolume { get; set; }

    public int? TargetCrossBorderTransportVolume { get; set; }

    public string? CreatedBy { get; set; }

    public int? Rating { get; set; }

    public decimal? TargetRevenue { get; set; }

    public decimal? TargetSeaExportRevenue { get; set; }

    public decimal? TargetSeaImportRevenue { get; set; }

    public decimal? TargetAirExportRevenue { get; set; }

    public decimal? TargetAirImportRevenue { get; set; }

    public decimal? TargetTransportRevenue { get; set; }

    public decimal? TargetCustomsRevenue { get; set; }

    public decimal? TargetCrossBorderTransportRevenue { get; set; }

    public decimal? TargetSeaExportGp { get; set; }

    public decimal? TargetSeaImportGp { get; set; }

    public decimal? TargetAirExportGp { get; set; }

    public decimal? TargetAirImportGp { get; set; }

    public decimal? TargetTransportGp { get; set; }

    public decimal? TargetCustomsGp { get; set; }

    public decimal? TargetCrossBorderTransportGp { get; set; }

    public string? SysfreightCustomerCodes { get; set; }

    public string? RegionalCustomerCode { get; set; }

    public virtual ICollection<KpiEntry> KpiEntries { get; set; } = new List<KpiEntry>();
}
