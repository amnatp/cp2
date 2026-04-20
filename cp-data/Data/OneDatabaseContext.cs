using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using cp_data.Models;

namespace cp_data.Data;

public partial class OneDatabaseContext : DbContext
{
    public OneDatabaseContext()
    {
    }

    public OneDatabaseContext(DbContextOptions<OneDatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ChargeItemTh> ChargeItemThs { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<KpiCriterion> KpiCriteria { get; set; }

    public virtual DbSet<KpiEntry> KpiEntries { get; set; }

    public virtual DbSet<KpiEntryItem> KpiEntryItems { get; set; }

    public virtual DbSet<SalesPerformanceItemCharge> SalesPerformanceItemCharges { get; set; }

    public virtual DbSet<VAirExportAwb> VAirExportAwbs { get; set; }

    public virtual DbSet<VAirImportAwb> VAirImportAwbs { get; set; }

    public virtual DbSet<VJob> VJobs { get; set; }

    public virtual DbSet<VSeaExportBillofLadding> VSeaExportBillofLaddings { get; set; }

    public virtual DbSet<VSeaImportBillofLadding> VSeaImportBillofLaddings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=wicelogistics.database.windows.net;database=one_database;user id=manager;password=a[7WoPAhGYo7GA{");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ChargeItemTh>(entity =>
        {
            entity.HasKey(e => e.ItemCode).HasName("PK_chargecode");

            entity.ToTable("ChargeItem_th");

            entity.Property(e => e.ItemCode).HasMaxLength(30);
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.ChargeType).HasMaxLength(5);
            entity.Property(e => e.ChargeUnit).HasMaxLength(1);
            entity.Property(e => e.ConsolItemCode).HasMaxLength(30);
            entity.Property(e => e.CostAccCode).HasMaxLength(15);
            entity.Property(e => e.CostAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CostAnalysisCode).HasMaxLength(10);
            entity.Property(e => e.CostCenterCode).HasMaxLength(10);
            entity.Property(e => e.CostPercent).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CostVatCode).HasMaxLength(3);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrCode).HasMaxLength(3);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.ItemDescription).HasMaxLength(50);
            entity.Property(e => e.ItemShortCode).HasMaxLength(10);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.LocalName).HasMaxLength(255);
            entity.Property(e => e.LockVatFlag).HasMaxLength(1);
            entity.Property(e => e.ProvisionAccCode).HasMaxLength(15);
            entity.Property(e => e.RecoverableFlag).HasMaxLength(1);
            entity.Property(e => e.Remark).HasMaxLength(255);
            entity.Property(e => e.SalesAccCode).HasMaxLength(15);
            entity.Property(e => e.SalesAnalysisCode).HasMaxLength(10);
            entity.Property(e => e.SalesCostFlag).HasMaxLength(1);
            entity.Property(e => e.SalesProvisionAccCode).HasMaxLength(15);
            entity.Property(e => e.SiteCode).HasMaxLength(20);
            entity.Property(e => e.SplitByMethod).HasMaxLength(1);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.VatCode).HasMaxLength(3);
            entity.Property(e => e.WholdTaxCode)
                .HasMaxLength(3)
                .HasColumnName("WHoldTaxCode");
            entity.Property(e => e.WholdTaxDescription)
                .HasMaxLength(20)
                .HasColumnName("WHoldTaxDescription");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("customer");

            entity.HasIndex(e => e.Name, "IX_customer_name");

            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .HasColumnName("id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.AverageVolumePerDay)
                .HasColumnType("text")
                .HasColumnName("average_volume_per_day");
            entity.Property(e => e.Branch)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("branch");
            entity.Property(e => e.BusinessOpportunities)
                .HasMaxLength(250)
                .HasColumnName("business_opportunities");
            entity.Property(e => e.CarrierSelectionCriteriaBothInboundOutboundFullLoadInOut)
                .HasColumnType("text")
                .HasColumnName("carrier_selection_criteria_both_inbound_outbound_full_load_in_out");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .HasColumnName("city");
            entity.Property(e => e.Commodities)
                .HasMaxLength(250)
                .HasColumnName("commodities");
            entity.Property(e => e.Competitors)
                .HasColumnType("text")
                .HasColumnName("competitors");
            entity.Property(e => e.ContactDepartment)
                .HasMaxLength(200)
                .HasColumnName("contact_department");
            entity.Property(e => e.ContactEmail)
                .HasMaxLength(100)
                .HasColumnName("contact_email");
            entity.Property(e => e.ContactLineId)
                .HasMaxLength(50)
                .HasColumnName("contact_line_id");
            entity.Property(e => e.ContactName)
                .HasMaxLength(200)
                .HasColumnName("contact_name");
            entity.Property(e => e.ContactPhone)
                .HasMaxLength(50)
                .HasColumnName("contact_phone");
            entity.Property(e => e.ContactPosition)
                .HasMaxLength(200)
                .HasColumnName("contact_position");
            entity.Property(e => e.ContactRelationShipLevel)
                .HasMaxLength(50)
                .HasColumnName("contact_relation_ship_level");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .HasColumnName("country");
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())", "DF_customer_created_date")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.CurrentDistributionProvider)
                .HasMaxLength(200)
                .HasColumnName("current_distribution_provider");
            entity.Property(e => e.CurrentTransportProvider)
                .HasMaxLength(200)
                .HasColumnName("current_transport_provider");
            entity.Property(e => e.CurrentWarehouseProvider)
                .HasMaxLength(200)
                .HasColumnName("current_warehouse_provider");
            entity.Property(e => e.CusMail)
                .HasMaxLength(200)
                .HasColumnName("cus_mail");
            entity.Property(e => e.CusMobile)
                .HasMaxLength(200)
                .HasColumnName("cus_mobile");
            entity.Property(e => e.CusOfficialSoicalId)
                .HasMaxLength(200)
                .HasColumnName("cus_official_soical_id");
            entity.Property(e => e.CusPhone)
                .HasMaxLength(200)
                .HasColumnName("cus_phone");
            entity.Property(e => e.CusWebsite)
                .HasMaxLength(200)
                .HasColumnName("cus_website");
            entity.Property(e => e.CustomerOverallKeyChallenges)
                .HasColumnType("text")
                .HasColumnName("customer_overall_key_challenges");
            entity.Property(e => e.CustomerProfile)
                .HasColumnType("text")
                .HasColumnName("customer_profile");
            entity.Property(e => e.CustomerRelationShipLevel)
                .HasMaxLength(50)
                .HasColumnName("customer_relation_ship_level");
            entity.Property(e => e.CustomerSize)
                .HasMaxLength(50)
                .HasColumnName("customer_size");
            entity.Property(e => e.DevelopCommunicationStrategyWithKey)
                .HasColumnType("text")
                .HasColumnName("develop_communication_strategy_with_key");
            entity.Property(e => e.DistributionServiceEndAt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("distribution_service_end_at");
            entity.Property(e => e.GeneralInformation)
                .HasColumnType("text")
                .HasColumnName("general_information");
            entity.Property(e => e.GoogleMap).HasColumnName("google_map");
            entity.Property(e => e.HowToDigitalizeProcessWithCustomer)
                .HasColumnType("text")
                .HasColumnName("how_to_digitalize_process_with_customer");
            entity.Property(e => e.HowToWinBusinessByTradelane)
                .HasColumnType("text")
                .HasColumnName("how_to_win_business_by_tradelane");
            entity.Property(e => e.Industry)
                .HasMaxLength(200)
                .HasColumnName("industry");
            entity.Property(e => e.IndustryEstate)
                .HasMaxLength(200)
                .HasColumnName("industry_estate");
            entity.Property(e => e.IsDisabled).HasColumnName("isDisabled");
            entity.Property(e => e.LogisticsCost)
                .HasColumnType("text")
                .HasColumnName("logistics_cost");
            entity.Property(e => e.ModifiedDate)
                .HasDefaultValueSql("(getdate())", "DF_customer_modifed_date")
                .HasColumnType("datetime")
                .HasColumnName("modified_date");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.NetworkingWithAgentOrWiceBranches)
                .HasColumnType("text")
                .HasColumnName("networking_with_agent_or_wice_branches");
            entity.Property(e => e.NoteAndFollowUp)
                .HasColumnType("text")
                .HasColumnName("note_and_follow_up");
            entity.Property(e => e.OperatingFlow)
                .HasColumnType("text")
                .HasColumnName("operating_flow");
            entity.Property(e => e.PostalCode)
                .HasMaxLength(50)
                .HasColumnName("postal_code");
            entity.Property(e => e.ProgramToVisitCustomer)
                .HasColumnType("text")
                .HasColumnName("program_to_visit_customer");
            entity.Property(e => e.RegionalCustomerCode)
                .HasMaxLength(50)
                .HasColumnName("regional_customer_code");
            entity.Property(e => e.SalesOwner).HasColumnName("sales_owner");
            entity.Property(e => e.SalesStage)
                .HasMaxLength(50)
                .HasColumnName("sales_stage");
            entity.Property(e => e.SalesTeam).HasColumnName("sales_team");
            entity.Property(e => e.SeasonalityFluctuation)
                .HasColumnType("text")
                .HasColumnName("seasonality_fluctuation");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.SysfreightCustomerCodes).HasColumnName("sysfreight_customer_codes");
            entity.Property(e => e.TargetAirExportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_air_export_gp");
            entity.Property(e => e.TargetAirExportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_air_export_revenue");
            entity.Property(e => e.TargetAirExportVolume)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("target_air_export_volume");
            entity.Property(e => e.TargetAirImportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_air_import_gp");
            entity.Property(e => e.TargetAirImportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_air_import_revenue");
            entity.Property(e => e.TargetAirImportVolume)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("target_air_import_volume");
            entity.Property(e => e.TargetCrossBorderTransportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_cross_border_transport_gp");
            entity.Property(e => e.TargetCrossBorderTransportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_cross_border_transport_revenue");
            entity.Property(e => e.TargetCrossBorderTransportVolume).HasColumnName("target_cross_border_transport_volume");
            entity.Property(e => e.TargetCustomsGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_customs_gp");
            entity.Property(e => e.TargetCustomsRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_customs_revenue");
            entity.Property(e => e.TargetCustomsVolume).HasColumnName("target_customs_volume");
            entity.Property(e => e.TargetRevenue)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("target_revenue");
            entity.Property(e => e.TargetSeaExportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_sea_export_gp");
            entity.Property(e => e.TargetSeaExportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_sea_export_revenue");
            entity.Property(e => e.TargetSeaExportVolume).HasColumnName("target_sea_export_volume");
            entity.Property(e => e.TargetSeaImportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_sea_import_gp");
            entity.Property(e => e.TargetSeaImportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_sea_import_revenue");
            entity.Property(e => e.TargetSeaImportVolume).HasColumnName("target_sea_import_volume");
            entity.Property(e => e.TargetTransportGp)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_transport_gp");
            entity.Property(e => e.TargetTransportRevenue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("target_transport_revenue");
            entity.Property(e => e.TargetTransportVolume).HasColumnName("target_transport_volume");
            entity.Property(e => e.TransportContractEndAt)
                .HasColumnType("smalldatetime")
                .HasColumnName("transport_contract_end_at");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
            entity.Property(e => e.Vertical)
                .HasMaxLength(50)
                .HasColumnName("vertical");
            entity.Property(e => e.VolumeTrendYoYBySegment)
                .HasColumnType("text")
                .HasColumnName("volume_trend_YoY_by_segment");
            entity.Property(e => e.WarehouseServiceEndAt)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("warehouse_service_end_at");
            entity.Property(e => e.WiceShareCompareToTotal)
                .HasColumnType("text")
                .HasColumnName("wice_share_compare_to_total");
        });

        modelBuilder.Entity<KpiCriterion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__kpi_crit__3214EC07C86A3F6C");

            entity.ToTable("kpi_criterion");

            entity.HasIndex(e => new { e.Service, e.SortOrder }, "IX_kpi_criterion_service");

            entity.Property(e => e.Category).HasMaxLength(200);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.KpiDays).HasMaxLength(20);
            entity.Property(e => e.SectionGroup).HasMaxLength(100);
            entity.Property(e => e.Service).HasMaxLength(20);
            entity.Property(e => e.SubLabel).HasMaxLength(500);
            entity.Property(e => e.TargetKpi).HasMaxLength(10);
        });

        modelBuilder.Entity<KpiEntry>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__kpi_entr__3214EC0775FF8F2F");

            entity.ToTable("kpi_entry");

            entity.HasIndex(e => new { e.CustomerId, e.Year, e.Month }, "IX_kpi_entry_customer");

            entity.HasIndex(e => new { e.CustomerId, e.Service, e.Month, e.Year }, "UQ_kpi_entry").IsUnique();

            entity.Property(e => e.CustomerId).HasMaxLength(100);
            entity.Property(e => e.Service).HasMaxLength(20);
            entity.Property(e => e.SubmittedAt).HasColumnType("datetime");
            entity.Property(e => e.SubmittedBy).HasMaxLength(200);
        });

        modelBuilder.Entity<KpiEntryItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__kpi_entr__3214EC0725DF3538");

            entity.ToTable("kpi_entry_item");

            entity.HasIndex(e => e.KpiEntryId, "IX_kpi_entry_item_entry");

            entity.HasIndex(e => new { e.KpiEntryId, e.KpiCriterionId }, "UQ_kpi_entry_item").IsUnique();

            entity.Property(e => e.Pct).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.KpiCriterion).WithMany(p => p.KpiEntryItems)
                .HasForeignKey(d => d.KpiCriterionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__kpi_entry__KpiCr__47326E26");

            entity.HasOne(d => d.KpiEntry).WithMany(p => p.KpiEntryItems)
                .HasForeignKey(d => d.KpiEntryId)
                .HasConstraintName("FK__kpi_entry__KpiEn__463E49ED");
        });

        modelBuilder.Entity<SalesPerformanceItemCharge>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SalesPerformance_ItemCharge");

            entity.Property(e => e.AccCode).HasMaxLength(15);
            entity.Property(e => e.AccDescription).HasMaxLength(50);
            entity.Property(e => e.AdvanceCostAmtReferPLSheet)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("AdvanceCostAmt refer P/L Sheet");
            entity.Property(e => e.AdvanceSellAmtReferPLSheet)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("AdvanceSellAmt refer P/L Sheet");
            entity.Property(e => e.AgentCode).HasMaxLength(10);
            entity.Property(e => e.AgentName).HasMaxLength(80);
            entity.Property(e => e.AwbBlNo).HasMaxLength(30);
            entity.Property(e => e.BillToCustomer)
                .HasMaxLength(80)
                .HasColumnName("Bill to Customer");
            entity.Property(e => e.BillToCustomerCode)
                .HasMaxLength(10)
                .HasColumnName("Bill to Customer (Code)");
            entity.Property(e => e.Branch).HasMaxLength(20);
            entity.Property(e => e.CargoType).HasMaxLength(5);
            entity.Property(e => e.ChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeName).HasMaxLength(80);
            entity.Property(e => e.CostAmtReferPLSheet)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("CostAmt refer P/L Sheet");
            entity.Property(e => e.CountryCodeDest)
                .HasMaxLength(50)
                .HasColumnName("CountryCode_Dest");
            entity.Property(e => e.CountryCodeOrigin)
                .HasMaxLength(50)
                .HasColumnName("CountryCode_Origin");
            entity.Property(e => e.CountryNameDest)
                .HasMaxLength(200)
                .HasColumnName("CountryName_Dest");
            entity.Property(e => e.CountryNameOrigin)
                .HasMaxLength(200)
                .HasColumnName("CountryName_Origin");
            entity.Property(e => e.CountryPairCode)
                .HasMaxLength(103)
                .HasColumnName("Country-Pair Code");
            entity.Property(e => e.CountryPairName)
                .HasMaxLength(403)
                .HasColumnName("Country-Pair Name");
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrCodeReferPLSheet)
                .HasMaxLength(3)
                .HasColumnName("CurrCode refer P/L Sheet");
            entity.Property(e => e.CurrRateReferPLSheet)
                .HasColumnType("decimal(17, 10)")
                .HasColumnName("CurrRate refer P/L Sheet");
            entity.Property(e => e.Currency)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.Eta).HasColumnType("datetime");
            entity.Property(e => e.Etd).HasColumnType("datetime");
            entity.Property(e => e.GrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.Incoterm).HasMaxLength(5);
            entity.Property(e => e.InternalCost)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Internal_cost");
            entity.Property(e => e.ItemCode).HasMaxLength(30);
            entity.Property(e => e.ItemDescription)
                .HasMaxLength(50)
                .HasColumnName("Item_Description");
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(2);
            entity.Property(e => e.LocalAdvanceCostAmt)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Local_AdvanceCostAmt");
            entity.Property(e => e.LocalAdvanceSellAmt)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Local_AdvanceSellAmt");
            entity.Property(e => e.LocalCostAmt)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Local_CostAmt");
            entity.Property(e => e.LocalSellAmt)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Local_SellAmt");
            entity.Property(e => e.MawbOblNo)
                .HasMaxLength(30)
                .HasColumnName("MAwbOblNo");
            entity.Property(e => e.ModuleCode).HasMaxLength(2);
            entity.Property(e => e.ModuleDescription)
                .HasMaxLength(13)
                .IsUnicode(false)
                .HasColumnName("Module Description");
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginDestCountryCode)
                .HasMaxLength(50)
                .HasColumnName("Origin/ Dest Country Code");
            entity.Property(e => e.OriginDestCountryName)
                .HasMaxLength(200)
                .HasColumnName("Origin/ Dest Country Name");
            entity.Property(e => e.OriginDestPortCode)
                .HasMaxLength(3)
                .HasColumnName("Origin/ Dest Port Code");
            entity.Property(e => e.OriginDestPortName)
                .HasMaxLength(45)
                .HasColumnName("Origin/ Dest Port Name");
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.PortPairCode)
                .HasMaxLength(9)
                .HasColumnName("Port-pair Code");
            entity.Property(e => e.PortPairName)
                .HasMaxLength(93)
                .HasColumnName("Port-pair Name");
            entity.Property(e => e.PostDate).HasColumnType("datetime");
            entity.Property(e => e.Profit).HasColumnType("decimal(38, 2)");
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.SalesmanName).HasMaxLength(50);
            entity.Property(e => e.Sbu)
                .HasMaxLength(5)
                .HasColumnName("SBU");
            entity.Property(e => e.SegmentName)
                .HasMaxLength(50)
                .HasColumnName("Segment_Name");
            entity.Property(e => e.SellAmtReferPLSheet)
                .HasColumnType("decimal(38, 6)")
                .HasColumnName("SellAmt refer P/L Sheet");
            entity.Property(e => e.ShipmentType).HasMaxLength(5);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperName).HasMaxLength(80);
            entity.Property(e => e.ShippinglineCodeAirlineCode)
                .HasMaxLength(12)
                .HasColumnName("ShippinglineCode/ AirlineCode");
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.SubAccDescription)
                .HasMaxLength(18)
                .IsUnicode(false)
                .HasColumnName("Sub_AccDescription");
            entity.Property(e => e.Team)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TotalTeus).HasColumnName("TotalTEUs");
            entity.Property(e => e.TotalVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TypeOfJob)
                .HasMaxLength(10)
                .HasColumnName("Type of job");
            entity.Property(e => e.VendorCode).HasMaxLength(10);
            entity.Property(e => e.VendorName).HasMaxLength(80);
        });

        modelBuilder.Entity<VAirExportAwb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAirExportAwb");

            entity.Property(e => e.AccountInfo1).HasMaxLength(50);
            entity.Property(e => e.AccountInfo2).HasMaxLength(50);
            entity.Property(e => e.AccountInfo3).HasMaxLength(50);
            entity.Property(e => e.AccountInfo4).HasMaxLength(50);
            entity.Property(e => e.AccountInfo5).HasMaxLength(50);
            entity.Property(e => e.AccountInfo6).HasMaxLength(50);
            entity.Property(e => e.AccountInfo7).HasMaxLength(50);
            entity.Property(e => e.ActualChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.AgentAccCode).HasMaxLength(15);
            entity.Property(e => e.AgentCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.AgentCode).HasMaxLength(10);
            entity.Property(e => e.AgentIataCode).HasMaxLength(25);
            entity.Property(e => e.AgentPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.AirportDeptCode).HasMaxLength(3);
            entity.Property(e => e.AirportDeptName).HasMaxLength(45);
            entity.Property(e => e.AirportDestCode).HasMaxLength(3);
            entity.Property(e => e.AirportDestName).HasMaxLength(45);
            entity.Property(e => e.ArrivalDateTime).HasColumnType("datetime");
            entity.Property(e => e.AsArrangeFlag).HasMaxLength(1);
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.AwbNo).HasMaxLength(20);
            entity.Property(e => e.AwbPrefix).HasMaxLength(10);
            entity.Property(e => e.AwbPrintFlag).HasMaxLength(1);
            entity.Property(e => e.BankFlag).HasMaxLength(1);
            entity.Property(e => e.BillMode).HasMaxLength(2);
            entity.Property(e => e.BillToCode).HasMaxLength(8);
            entity.Property(e => e.BillingInstruction).HasMaxLength(255);
            entity.Property(e => e.BookingNo).HasMaxLength(20);
            entity.Property(e => e.Branch)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("branch");
            entity.Property(e => e.BranchCode).HasMaxLength(10);
            entity.Property(e => e.BuyChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.BuyRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.BuyTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CargoClass).HasMaxLength(2);
            entity.Property(e => e.CargoReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.CarriageDeclareValue).HasMaxLength(20);
            entity.Property(e => e.CarrierCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CarrierPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CartageType).HasMaxLength(50);
            entity.Property(e => e.ChargeAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ChargeId).HasMaxLength(50);
            entity.Property(e => e.ChargeTableNo).HasMaxLength(5);
            entity.Property(e => e.CloseConsol).HasMaxLength(1);
            entity.Property(e => e.CollectCurrCode).HasMaxLength(3);
            entity.Property(e => e.CollectCurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.ColoaderCode).HasMaxLength(10);
            entity.Property(e => e.CommodityCode).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription01).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription02).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription03).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription04).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription05).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription06).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription07).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription08).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription09).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription10).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription11).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription12).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription13).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription14).HasMaxLength(50);
            entity.Property(e => e.ComputeFlag).HasMaxLength(1);
            entity.Property(e => e.ConfirmArrivalDate).HasColumnType("datetime");
            entity.Property(e => e.ConfirmDepartureDate).HasColumnType("datetime");
            entity.Property(e => e.ConfirmDraftHawbdate)
                .HasColumnType("datetime")
                .HasColumnName("ConfirmDraftHAWBDate");
            entity.Property(e => e.ConsigneeAccCode).HasMaxLength(15);
            entity.Property(e => e.ConsigneeAddress1).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress2).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress3).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress4).HasMaxLength(255);
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeName).HasMaxLength(80);
            entity.Property(e => e.ContrFlag).HasMaxLength(4);
            entity.Property(e => e.CopyTemplateName).HasMaxLength(50);
            entity.Property(e => e.CopyTemplateRemark).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrCode).HasMaxLength(3);
            entity.Property(e => e.CurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.CustomDeclareValue).HasMaxLength(20);
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.CustomerRefNo).HasMaxLength(50);
            entity.Property(e => e.CustomsClearDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveredDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.DeliveryType).HasMaxLength(5);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Description01).HasMaxLength(100);
            entity.Property(e => e.Description02).HasMaxLength(100);
            entity.Property(e => e.Description03).HasMaxLength(100);
            entity.Property(e => e.Description04).HasMaxLength(100);
            entity.Property(e => e.Description05).HasMaxLength(100);
            entity.Property(e => e.Description06).HasMaxLength(100);
            entity.Property(e => e.Description07).HasMaxLength(100);
            entity.Property(e => e.Description08).HasMaxLength(100);
            entity.Property(e => e.Description09).HasMaxLength(100);
            entity.Property(e => e.Description10).HasMaxLength(100);
            entity.Property(e => e.Description11).HasMaxLength(100);
            entity.Property(e => e.Description12).HasMaxLength(100);
            entity.Property(e => e.DestCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestCurrCode).HasMaxLength(3);
            entity.Property(e => e.DestCurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.DimType).HasMaxLength(2);
            entity.Property(e => e.Dimension).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DivisionCode).HasMaxLength(10);
            entity.Property(e => e.DocChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.DocRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.DocTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DraftAwbdate)
                .HasColumnType("datetime")
                .HasColumnName("DraftAWBDate");
            entity.Property(e => e.DueAgentAwbFlag01).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag02).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag03).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag04).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag05).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag06).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag07).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag08).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag09).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag10).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag11).HasMaxLength(1);
            entity.Property(e => e.DueAgentAwbFlag12).HasMaxLength(1);
            entity.Property(e => e.DueAgentChargeCode01).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode02).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode03).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode04).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode05).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode06).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode07).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode08).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode09).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode10).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode11).HasMaxLength(3);
            entity.Property(e => e.DueAgentChargeCode12).HasMaxLength(3);
            entity.Property(e => e.DueAgentPpCcFlag01).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag02).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag03).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag04).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag05).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag06).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag07).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag08).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag09).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag10).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag11).HasMaxLength(1);
            entity.Property(e => e.DueAgentPpCcFlag12).HasMaxLength(1);
            entity.Property(e => e.DueAgentRate01).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate02).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate03).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate04).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate05).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate06).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate07).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate08).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate09).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate10).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate11).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentRate12).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierAwbFlag01).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag02).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag03).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag04).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag05).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag06).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag07).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag08).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag09).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag10).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag11).HasMaxLength(1);
            entity.Property(e => e.DueCarrierAwbFlag12).HasMaxLength(1);
            entity.Property(e => e.DueCarrierChargeCode01).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode02).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode03).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode04).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode05).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode06).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode07).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode08).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode09).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode10).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode11).HasMaxLength(3);
            entity.Property(e => e.DueCarrierChargeCode12).HasMaxLength(3);
            entity.Property(e => e.DueCarrierPpCcFlag01).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag02).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag03).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag04).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag05).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag06).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag07).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag08).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag09).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag10).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag11).HasMaxLength(1);
            entity.Property(e => e.DueCarrierPpCcFlag12).HasMaxLength(1);
            entity.Property(e => e.DueCarrierRate01).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate02).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate03).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate04).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate05).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate06).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate07).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate08).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate09).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate10).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate11).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierRate12).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.EstimatedDeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.EtaDate1).HasColumnType("datetime");
            entity.Property(e => e.EtaDate2).HasColumnType("datetime");
            entity.Property(e => e.EtaDate3).HasColumnType("datetime");
            entity.Property(e => e.EtaDate4).HasColumnType("datetime");
            entity.Property(e => e.ExecuteBy).HasMaxLength(50);
            entity.Property(e => e.ExecuteDate).HasColumnType("datetime");
            entity.Property(e => e.ExecutePlace).HasMaxLength(50);
            entity.Property(e => e.FirstByAirlineId)
                .HasMaxLength(3)
                .HasColumnName("FirstByAirlineID");
            entity.Property(e => e.FirstFlightDate).HasColumnType("datetime");
            entity.Property(e => e.FirstFlightNo).HasMaxLength(6);
            entity.Property(e => e.FirstToDestCode).HasMaxLength(3);
            entity.Property(e => e.FlightConfirmDate).HasColumnType("datetime");
            entity.Property(e => e.FlightStatus).HasMaxLength(50);
            entity.Property(e => e.FourthByAirlineId)
                .HasMaxLength(3)
                .HasColumnName("FourthByAirlineID");
            entity.Property(e => e.FourthFlightDate).HasColumnType("datetime");
            entity.Property(e => e.FourthFlightNo).HasMaxLength(6);
            entity.Property(e => e.FourthToDestCode).HasMaxLength(3);
            entity.Property(e => e.FrtBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.GrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.HandlingInfo1).HasMaxLength(80);
            entity.Property(e => e.HandlingInfo2).HasMaxLength(80);
            entity.Property(e => e.HandlingInfo3).HasMaxLength(80);
            entity.Property(e => e.HawbNo)
                .HasMaxLength(20)
                .HasColumnName("HAwbNo");
            entity.Property(e => e.HouseJobNo).HasMaxLength(20);
            entity.Property(e => e.ImportCustomsDate).HasColumnType("datetime");
            entity.Property(e => e.ImportJobNo).HasMaxLength(20);
            entity.Property(e => e.InsuranceAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.InsureCurrCode).HasMaxLength(3);
            entity.Property(e => e.InsureLocalAmt).HasColumnType("decimal(11, 2)");
            entity.Property(e => e.JobDate).HasColumnType("datetime");
            entity.Property(e => e.JobMth).HasMaxLength(6);
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.KgLbFlag).HasMaxLength(1);
            entity.Property(e => e.KnownConsigneeFlag).HasMaxLength(10);
            entity.Property(e => e.LastFlightNo).HasMaxLength(10);
            entity.Property(e => e.LatestUpdate).HasColumnType("datetime");
            entity.Property(e => e.LatestUpdateBy).HasMaxLength(200);
            entity.Property(e => e.LicenseNo).HasMaxLength(50);
            entity.Property(e => e.LocalProfitPercent).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.LodgeDate).HasColumnType("datetime");
            entity.Property(e => e.ManifestConsigneeAddress1).HasMaxLength(45);
            entity.Property(e => e.ManifestConsigneeAddress2).HasMaxLength(45);
            entity.Property(e => e.ManifestConsigneeAddress3).HasMaxLength(45);
            entity.Property(e => e.ManifestConsigneeAddress4).HasMaxLength(45);
            entity.Property(e => e.ManifestConsigneeName).HasMaxLength(80);
            entity.Property(e => e.ManifestDescription1).HasMaxLength(50);
            entity.Property(e => e.ManifestDescription2).HasMaxLength(50);
            entity.Property(e => e.ManifestDescription3).HasMaxLength(50);
            entity.Property(e => e.ManifestDescription4).HasMaxLength(50);
            entity.Property(e => e.ManifestDescription5).HasMaxLength(50);
            entity.Property(e => e.ManifestDescription6).HasMaxLength(50);
            entity.Property(e => e.ManifestShipperAddress1).HasMaxLength(45);
            entity.Property(e => e.ManifestShipperAddress2).HasMaxLength(45);
            entity.Property(e => e.ManifestShipperAddress3).HasMaxLength(45);
            entity.Property(e => e.ManifestShipperAddress4).HasMaxLength(45);
            entity.Property(e => e.ManifestShipperName).HasMaxLength(80);
            entity.Property(e => e.MasterJobNo).HasMaxLength(20);
            entity.Property(e => e.MawbNo)
                .HasMaxLength(20)
                .HasColumnName("MAwbNo");
            entity.Property(e => e.NominationFlag).HasMaxLength(1);
            entity.Property(e => e.NominationRemark).HasMaxLength(50);
            entity.Property(e => e.NotifyAcctCode).HasMaxLength(15);
            entity.Property(e => e.NotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.NotifyAtaDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyAtdDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyCode).HasMaxLength(10);
            entity.Property(e => e.NotifyName).HasMaxLength(80);
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.OriginalBranchCode).HasMaxLength(10);
            entity.Property(e => e.OriginalDepartmentCode).HasMaxLength(10);
            entity.Property(e => e.OtherAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.OtherBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.OtherCharge1).HasMaxLength(60);
            entity.Property(e => e.OtherCharge2).HasMaxLength(60);
            entity.Property(e => e.OtherCharge3).HasMaxLength(60);
            entity.Property(e => e.OtherChargePpCcFlag).HasMaxLength(1);
            entity.Property(e => e.OtherFlag).HasMaxLength(1);
            entity.Property(e => e.OtherProfitPercent).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.OverseasProfitPercent).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.PermitNo).HasMaxLength(260);
            entity.Property(e => e.PickupDate).HasColumnType("datetime");
            entity.Property(e => e.PickupDateTime).HasColumnType("datetime");
            entity.Property(e => e.PickupFfDate).HasColumnType("datetime");
            entity.Property(e => e.PostFlag).HasMaxLength(1);
            entity.Property(e => e.PreAlertDestDate).HasColumnType("datetime");
            entity.Property(e => e.PrintDimFlag).HasMaxLength(1);
            entity.Property(e => e.ProductCode).HasMaxLength(10);
            entity.Property(e => e.QuoteNo).HasMaxLength(15);
            entity.Property(e => e.RateClassCode).HasMaxLength(1);
            entity.Property(e => e.RatePercent).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RecStatus).HasMaxLength(5);
            entity.Property(e => e.ReceiveFfDate).HasColumnType("datetime");
            entity.Property(e => e.ReleaseDoDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(255);
            entity.Property(e => e.RoundingFlag).HasMaxLength(1);
            entity.Property(e => e.SalesCoordinator1).HasMaxLength(20);
            entity.Property(e => e.SalesCoordinator2).HasMaxLength(20);
            entity.Property(e => e.SalesDescription1).HasMaxLength(80);
            entity.Property(e => e.SalesDescription2).HasMaxLength(80);
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.SecondByAirlineId)
                .HasMaxLength(3)
                .HasColumnName("SecondByAirlineID");
            entity.Property(e => e.SecondFlightDate).HasColumnType("datetime");
            entity.Property(e => e.SecondFlightNo).HasMaxLength(6);
            entity.Property(e => e.SecondToDestCode).HasMaxLength(3);
            entity.Property(e => e.SellChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.SellRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.SellTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ShipMode).HasMaxLength(2);
            entity.Property(e => e.ShipmentType).HasMaxLength(1);
            entity.Property(e => e.ShipperAccCode).HasMaxLength(15);
            entity.Property(e => e.ShipperAddress1).HasMaxLength(450);
            entity.Property(e => e.ShipperAddress2).HasMaxLength(450);
            entity.Property(e => e.ShipperAddress3).HasMaxLength(450);
            entity.Property(e => e.ShipperAddress4).HasMaxLength(450);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperName).HasMaxLength(80);
            entity.Property(e => e.SiteCode).HasMaxLength(20);
            entity.Property(e => e.Slacqty)
                .HasColumnType("decimal(10, 0)")
                .HasColumnName("SLACQty");
            entity.Property(e => e.SlacuomCode)
                .HasMaxLength(3)
                .HasColumnName("SLACuomCode");
            entity.Property(e => e.SmawbNo)
                .HasMaxLength(20)
                .HasColumnName("SMAwbNo");
            entity.Property(e => e.SourceJobCreateBy).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.SubmitEawbdate)
                .HasColumnType("datetime")
                .HasColumnName("SubmitEAWBDate");
            entity.Property(e => e.SubmitPreAlertDate).HasColumnType("datetime");
            entity.Property(e => e.SubmittedToTrackingApiDate)
                .HasColumnType("datetime")
                .HasColumnName("submittedToTrackingApiDate");
            entity.Property(e => e.SummaryDescription).HasMaxLength(4000);
            entity.Property(e => e.SupplierAmt).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.SupplierCurrCode).HasMaxLength(50);
            entity.Property(e => e.TactChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TactRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.TactTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TargetJobNo).HasMaxLength(20);
            entity.Property(e => e.TargetSiteCode).HasMaxLength(20);
            entity.Property(e => e.TaxChargeCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TaxChargePpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TemplateName).HasMaxLength(50);
            entity.Property(e => e.TerminalCode).HasMaxLength(10);
            entity.Property(e => e.ThirdByAirlineId)
                .HasMaxLength(3)
                .HasColumnName("ThirdByAirlineID");
            entity.Property(e => e.ThirdFlightDate).HasColumnType("datetime");
            entity.Property(e => e.ThirdFlightNo).HasMaxLength(6);
            entity.Property(e => e.ThirdToDestCode).HasMaxLength(3);
            entity.Property(e => e.TotalCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TotalPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TransferFlag).HasMaxLength(1);
            entity.Property(e => e.TrfDate).HasColumnType("datetime");
            entity.Property(e => e.TrfFlag).HasMaxLength(1);
            entity.Property(e => e.TrfFormNo).HasMaxLength(8);
            entity.Property(e => e.TruckNo).HasMaxLength(50);
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.UserDefine01).HasMaxLength(255);
            entity.Property(e => e.UserDefine02).HasMaxLength(255);
            entity.Property(e => e.UserDefine03).HasMaxLength(255);
            entity.Property(e => e.UserDefine04).HasMaxLength(255);
            entity.Property(e => e.UserDefine05).HasMaxLength(255);
            entity.Property(e => e.UserDefine06).HasMaxLength(255);
            entity.Property(e => e.UserDefine07).HasMaxLength(255);
            entity.Property(e => e.UserDefine08).HasMaxLength(255);
            entity.Property(e => e.UserDefine09).HasMaxLength(255);
            entity.Property(e => e.UserDefine10).HasMaxLength(255);
            entity.Property(e => e.UserDefine11).HasMaxLength(255);
            entity.Property(e => e.UserDefine12).HasMaxLength(255);
            entity.Property(e => e.UserDefine13).HasMaxLength(255);
            entity.Property(e => e.UserDefine14).HasMaxLength(255);
            entity.Property(e => e.UserDefine15).HasMaxLength(255);
            entity.Property(e => e.UserDefine16).HasMaxLength(255);
            entity.Property(e => e.UserDefine17).HasMaxLength(255);
            entity.Property(e => e.UserDefine18).HasMaxLength(255);
            entity.Property(e => e.UserDefine19).HasMaxLength(255);
            entity.Property(e => e.UserDefine20).HasMaxLength(255);
            entity.Property(e => e.ValueChargeCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ValueChargePpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.VolumetricWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.WeightChargeCcAmt).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.WeightChargePpAmt).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.WeightValueFlag).HasMaxLength(1);
            entity.Property(e => e.WorkStation).HasMaxLength(50);
        });

        modelBuilder.Entity<VAirImportAwb>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAirImportAwb");

            entity.Property(e => e.ActualDeliveryDateTime).HasColumnType("datetime");
            entity.Property(e => e.ActualGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.ActualOriginCode1).HasMaxLength(6);
            entity.Property(e => e.ActualOriginCode2).HasMaxLength(6);
            entity.Property(e => e.ActualOriginCode3).HasMaxLength(6);
            entity.Property(e => e.AirExportFlag).HasMaxLength(1);
            entity.Property(e => e.ApptAgentCode).HasMaxLength(10);
            entity.Property(e => e.ApptAgentContact).HasMaxLength(50);
            entity.Property(e => e.ApptAgentName).HasMaxLength(80);
            entity.Property(e => e.ApptAgentTelephone).HasMaxLength(30);
            entity.Property(e => e.ArrivalDateTime).HasColumnType("datetime");
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.AwbNo).HasMaxLength(20);
            entity.Property(e => e.BankDraftFlag).HasMaxLength(1);
            entity.Property(e => e.BankDraftNo).HasMaxLength(13);
            entity.Property(e => e.BankDraftStampFlag).HasMaxLength(1);
            entity.Property(e => e.BankEndorseFlag).HasMaxLength(1);
            entity.Property(e => e.BankEndorseStampFlag).HasMaxLength(1);
            entity.Property(e => e.BillMode).HasMaxLength(2);
            entity.Property(e => e.BillToCode).HasMaxLength(8);
            entity.Property(e => e.BillingInstruction).HasMaxLength(255);
            entity.Property(e => e.BillingParty01).HasMaxLength(10);
            entity.Property(e => e.BillingParty02).HasMaxLength(10);
            entity.Property(e => e.Branch)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("branch");
            entity.Property(e => e.BranchCode).HasMaxLength(10);
            entity.Property(e => e.BrandFlag).HasMaxLength(1);
            entity.Property(e => e.BreakBulkAgentCode).HasMaxLength(10);
            entity.Property(e => e.BreakBulkAgentName).HasMaxLength(80);
            entity.Property(e => e.BuyRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.BuyTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.BuyTotalLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CargoClass).HasMaxLength(2);
            entity.Property(e => e.CargoReadyDate).HasColumnType("datetime");
            entity.Property(e => e.CargoReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.CarriageDeclareValue).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CashStatusCode).HasMaxLength(8);
            entity.Property(e => e.CcfeePercent)
                .HasColumnType("decimal(13, 2)")
                .HasColumnName("CCFeePercent");
            entity.Property(e => e.ChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.CollectFlag).HasMaxLength(1);
            entity.Property(e => e.CollectFromAddress1).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress2).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress3).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress4).HasMaxLength(255);
            entity.Property(e => e.CollectFromCode).HasMaxLength(10);
            entity.Property(e => e.CollectFromName).HasMaxLength(255);
            entity.Property(e => e.CollectionDateTime).HasColumnType("datetime");
            entity.Property(e => e.CollectionFromPlace).HasMaxLength(10);
            entity.Property(e => e.CommodityCode).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription01).HasMaxLength(255);
            entity.Property(e => e.ComputerCode).HasMaxLength(3);
            entity.Property(e => e.ConsigneeAddress1).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress2).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress3).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress4).HasMaxLength(255);
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeContact).HasMaxLength(50);
            entity.Property(e => e.ConsigneeName).HasMaxLength(255);
            entity.Property(e => e.ConsigneePostalCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeTelephone).HasMaxLength(30);
            entity.Property(e => e.ContrFlag).HasMaxLength(4);
            entity.Property(e => e.CopyTemplateName).HasMaxLength(50);
            entity.Property(e => e.CopyTemplateRemark).HasMaxLength(255);
            entity.Property(e => e.CountryCode).HasMaxLength(2);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CreditFlag).HasMaxLength(1);
            entity.Property(e => e.CurrCode).HasMaxLength(3);
            entity.Property(e => e.CurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.CustomBondClearNo).HasMaxLength(13);
            entity.Property(e => e.CustomBondFlag).HasMaxLength(1);
            entity.Property(e => e.CustomBondReceiptNo).HasMaxLength(13);
            entity.Property(e => e.CustomBondStampFlag).HasMaxLength(1);
            entity.Property(e => e.CustomDeclareValue).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerContactName).HasMaxLength(50);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.CustomerRefNo).HasMaxLength(50);
            entity.Property(e => e.CustomsClearDate).HasColumnType("datetime");
            entity.Property(e => e.DateAdded).HasColumnType("datetime");
            entity.Property(e => e.DateChanged).HasColumnType("datetime");
            entity.Property(e => e.DeliveredDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.DeliveryBy).HasMaxLength(50);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryInstruction1).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction2).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction3).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction4).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction5).HasMaxLength(60);
            entity.Property(e => e.DeliveryNo).HasMaxLength(10);
            entity.Property(e => e.DeliveryOrderFlag).HasMaxLength(1);
            entity.Property(e => e.DeliveryTerm).HasMaxLength(5);
            entity.Property(e => e.DeliveryToAddress1).HasMaxLength(255);
            entity.Property(e => e.DeliveryToAddress2).HasMaxLength(255);
            entity.Property(e => e.DeliveryToAddress3).HasMaxLength(255);
            entity.Property(e => e.DeliveryToAddress4).HasMaxLength(255);
            entity.Property(e => e.DeliveryToCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryToName).HasMaxLength(255);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.DivisionCode).HasMaxLength(10);
            entity.Property(e => e.DocReleaseDate).HasColumnType("datetime");
            entity.Property(e => e.DocumentNoteFlag).HasMaxLength(1);
            entity.Property(e => e.DueAgentCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueAgentPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.DueCarrierPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.EnquiryStatus).HasMaxLength(5);
            entity.Property(e => e.EtaDate1).HasColumnType("datetime");
            entity.Property(e => e.EtaDate2).HasColumnType("datetime");
            entity.Property(e => e.EtaDate3).HasColumnType("datetime");
            entity.Property(e => e.EtdDate1).HasColumnType("datetime");
            entity.Property(e => e.EtdDate2).HasColumnType("datetime");
            entity.Property(e => e.EtdDate3).HasColumnType("datetime");
            entity.Property(e => e.ExportBookingNo).HasMaxLength(255);
            entity.Property(e => e.ExportJobNo).HasMaxLength(255);
            entity.Property(e => e.Factor).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.FinalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.FinalCurrCode).HasMaxLength(3);
            entity.Property(e => e.FinalRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.FirstFlightDate).HasColumnType("datetime");
            entity.Property(e => e.FlightNo).HasMaxLength(12);
            entity.Property(e => e.FlightNo1).HasMaxLength(12);
            entity.Property(e => e.FlightNo2).HasMaxLength(12);
            entity.Property(e => e.FlightNo3).HasMaxLength(12);
            entity.Property(e => e.Footer1).HasMaxLength(80);
            entity.Property(e => e.Footer2).HasMaxLength(80);
            entity.Property(e => e.Footer3).HasMaxLength(80);
            entity.Property(e => e.Footer4).HasMaxLength(80);
            entity.Property(e => e.FrtAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.GenerateApFlag).HasMaxLength(1);
            entity.Property(e => e.GenerateInvFlag).HasMaxLength(1);
            entity.Property(e => e.GrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.HasCustoms)
                .HasMaxLength(50)
                .HasColumnName("hasCustoms");
            entity.Property(e => e.HasTransport)
                .HasMaxLength(50)
                .HasColumnName("hasTransport");
            entity.Property(e => e.HawbNo)
                .HasMaxLength(20)
                .HasColumnName("HAwbNo");
            entity.Property(e => e.HouseJobNo).HasMaxLength(20);
            entity.Property(e => e.HsCode).HasMaxLength(9);
            entity.Property(e => e.IataRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.IataTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.IataTotalLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.InsuranceAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.InvoiceStatusCode).HasMaxLength(8);
            entity.Property(e => e.IssuerChanged).HasMaxLength(8);
            entity.Property(e => e.IssuerCode).HasMaxLength(8);
            entity.Property(e => e.JobDate).HasColumnType("datetime");
            entity.Property(e => e.JobMth).HasMaxLength(6);
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.KgLbFlag).HasMaxLength(1);
            entity.Property(e => e.LastSeqNo).HasMaxLength(2);
            entity.Property(e => e.LatestUpdate).HasColumnType("datetime");
            entity.Property(e => e.LatestUpdateBy).HasMaxLength(200);
            entity.Property(e => e.Marking).HasMaxLength(50);
            entity.Property(e => e.MasterJobNo).HasMaxLength(20);
            entity.Property(e => e.MawbNo)
                .HasMaxLength(20)
                .HasColumnName("MAwbNo");
            entity.Property(e => e.NominationFlag).HasMaxLength(1);
            entity.Property(e => e.NominationRemark).HasMaxLength(50);
            entity.Property(e => e.NotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.NotifyAtaDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyAtdDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyCode).HasMaxLength(10);
            entity.Property(e => e.NotifyName).HasMaxLength(80);
            entity.Property(e => e.OriginAwbNo).HasMaxLength(20);
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginCode1).HasMaxLength(12);
            entity.Property(e => e.OriginCode2).HasMaxLength(12);
            entity.Property(e => e.OriginCode3).HasMaxLength(12);
            entity.Property(e => e.OriginMawbNo)
                .HasMaxLength(20)
                .HasColumnName("OriginMAwbNo");
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.OriginalBranchCode).HasMaxLength(10);
            entity.Property(e => e.OriginalDepartmentCode).HasMaxLength(10);
            entity.Property(e => e.OtherFlag).HasMaxLength(1);
            entity.Property(e => e.PartialNo).HasMaxLength(1);
            entity.Property(e => e.PercentOfProfitShare).HasColumnType("decimal(6, 3)");
            entity.Property(e => e.PermitDate).HasColumnType("datetime");
            entity.Property(e => e.PermitNo).HasMaxLength(260);
            entity.Property(e => e.Place).HasMaxLength(10);
            entity.Property(e => e.PostFlag).HasMaxLength(1);
            entity.Property(e => e.PpCcFlag01).HasMaxLength(1);
            entity.Property(e => e.PpCcFlag02).HasMaxLength(1);
            entity.Property(e => e.Price).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.ProfitShareFlag).HasMaxLength(1);
            entity.Property(e => e.ProfitShareRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.ProofDeliverDateTime).HasColumnType("datetime");
            entity.Property(e => e.QuoteNo).HasMaxLength(15);
            entity.Property(e => e.RateClassCode).HasMaxLength(1);
            entity.Property(e => e.RateGroup).HasMaxLength(20);
            entity.Property(e => e.RecStatus).HasMaxLength(3);
            entity.Property(e => e.ReceiveCallDateTime).HasColumnType("datetime");
            entity.Property(e => e.RecipientName).HasMaxLength(80);
            entity.Property(e => e.RecoverableAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RegionCode).HasMaxLength(5);
            entity.Property(e => e.ReleaseDoDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(255);
            entity.Property(e => e.SalesAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.SalesCoordinator1).HasMaxLength(20);
            entity.Property(e => e.SalesCoordinator2).HasMaxLength(20);
            entity.Property(e => e.SalesDescription1).HasMaxLength(80);
            entity.Property(e => e.SalesDescription2).HasMaxLength(80);
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.SeaExportFlag).HasMaxLength(1);
            entity.Property(e => e.SellRate).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.SellTotalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.SellTotalLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.SeqNo).HasMaxLength(2);
            entity.Property(e => e.ServiceIndicator).HasMaxLength(2);
            entity.Property(e => e.ServiceLevel).HasMaxLength(10);
            entity.Property(e => e.ShipMode).HasMaxLength(50);
            entity.Property(e => e.ShipmentType).HasMaxLength(1);
            entity.Property(e => e.ShipperAccCode).HasMaxLength(15);
            entity.Property(e => e.ShipperAddress1).HasMaxLength(255);
            entity.Property(e => e.ShipperAddress2).HasMaxLength(255);
            entity.Property(e => e.ShipperAddress3).HasMaxLength(255);
            entity.Property(e => e.ShipperAddress4).HasMaxLength(255);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperName).HasMaxLength(255);
            entity.Property(e => e.ShortLandedFlag).HasMaxLength(1);
            entity.Property(e => e.SiteCode).HasMaxLength(20);
            entity.Property(e => e.SmawbNo)
                .HasMaxLength(20)
                .HasColumnName("SMawbNo");
            entity.Property(e => e.SourceCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobNo).HasMaxLength(20);
            entity.Property(e => e.SourceSiteCode).HasMaxLength(20);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.TaxCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TaxPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TotalCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TotalLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TotalPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TransferFlag).HasMaxLength(1);
            entity.Property(e => e.TranshipmentFlag).HasMaxLength(1);
            entity.Property(e => e.TransportCompanyAddress1).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress2).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress3).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress4).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyCode).HasMaxLength(10);
            entity.Property(e => e.TransportCompanyName).HasMaxLength(80);
            entity.Property(e => e.TrkReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.TruckNo).HasMaxLength(50);
            entity.Property(e => e.UlFlag).HasMaxLength(1);
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserDefine01).HasMaxLength(255);
            entity.Property(e => e.UserDefine02).HasMaxLength(255);
            entity.Property(e => e.UserDefine03).HasMaxLength(255);
            entity.Property(e => e.UserDefine04).HasMaxLength(255);
            entity.Property(e => e.UserDefine05).HasMaxLength(255);
            entity.Property(e => e.UserDefine06).HasMaxLength(255);
            entity.Property(e => e.UserDefine07).HasMaxLength(255);
            entity.Property(e => e.UserDefine08).HasMaxLength(255);
            entity.Property(e => e.UserDefine09).HasMaxLength(255);
            entity.Property(e => e.UserDefine10).HasMaxLength(255);
            entity.Property(e => e.UserDefine11).HasMaxLength(255);
            entity.Property(e => e.UserDefine12).HasMaxLength(255);
            entity.Property(e => e.UserDefine13).HasMaxLength(255);
            entity.Property(e => e.UserDefine14).HasMaxLength(255);
            entity.Property(e => e.UserDefine15).HasMaxLength(255);
            entity.Property(e => e.UserDefine16).HasMaxLength(255);
            entity.Property(e => e.UserDefine17).HasMaxLength(255);
            entity.Property(e => e.UserDefine18).HasMaxLength(255);
            entity.Property(e => e.UserDefine19).HasMaxLength(255);
            entity.Property(e => e.UserDefine20).HasMaxLength(255);
            entity.Property(e => e.ValueChargeCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ValueChargePpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.VehicleNo).HasMaxLength(30);
            entity.Property(e => e.ViaAgentCode).HasMaxLength(10);
            entity.Property(e => e.ViaAgentName).HasMaxLength(80);
            entity.Property(e => e.VolumetricWeight).HasColumnType("decimal(12, 4)");
            entity.Property(e => e.WeightChargeCcamt)
                .HasColumnType("decimal(13, 2)")
                .HasColumnName("WeightChargeCCAmt");
            entity.Property(e => e.WeightChargePpamt)
                .HasColumnType("decimal(13, 2)")
                .HasColumnName("WeightChargePPAmt");
            entity.Property(e => e.WeightValueFlag).HasMaxLength(1);
            entity.Property(e => e.WorkStation).HasMaxLength(50);
        });

        modelBuilder.Entity<VJob>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vJob");

            entity.Property(e => e.AirlineCode).HasMaxLength(3);
            entity.Property(e => e.AirportDeptCode).HasMaxLength(3);
            entity.Property(e => e.AirportDeptName).HasMaxLength(45);
            entity.Property(e => e.AirportDestCode).HasMaxLength(3);
            entity.Property(e => e.AirportDestName).HasMaxLength(45);
            entity.Property(e => e.Aju)
                .HasMaxLength(50)
                .HasColumnName("AJU");
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.AwbBlNo).HasMaxLength(30);
            entity.Property(e => e.AwbBlStatus).HasMaxLength(1);
            entity.Property(e => e.AwbBlType).HasMaxLength(50);
            entity.Property(e => e.Bc11)
                .HasMaxLength(50)
                .HasColumnName("BC11");
            entity.Property(e => e.Bc2023)
                .HasMaxLength(50)
                .HasColumnName("BC2023");
            entity.Property(e => e.BillingFlag).HasMaxLength(1);
            entity.Property(e => e.BillingInstruction).HasMaxLength(255);
            entity.Property(e => e.BillingRemark).HasMaxLength(255);
            entity.Property(e => e.Branch).HasMaxLength(20);
            entity.Property(e => e.BranchCode).HasMaxLength(10);
            entity.Property(e => e.CargoDesc).HasMaxLength(100);
            entity.Property(e => e.CargoType).HasMaxLength(5);
            entity.Property(e => e.ChargeRate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.CloseDateTime).HasColumnType("datetime");
            entity.Property(e => e.CollectFromAddress1).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress2).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress3).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress4).HasMaxLength(45);
            entity.Property(e => e.CollectFromCode).HasMaxLength(10);
            entity.Property(e => e.CollectFromName).HasMaxLength(80);
            entity.Property(e => e.CollectionDateTime).HasColumnType("datetime");
            entity.Property(e => e.CollectionFromPlace).HasMaxLength(10);
            entity.Property(e => e.ColoaderCode).HasMaxLength(10);
            entity.Property(e => e.CommodityCode).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription).HasMaxLength(50);
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeName).HasMaxLength(80);
            entity.Property(e => e.ContainerNo).HasMaxLength(500);
            entity.Property(e => e.CostAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CostingApproveFlag).HasMaxLength(1);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CustomApproveFlag).HasMaxLength(1);
            entity.Property(e => e.CustomBrokerageFlag).HasMaxLength(1);
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.CustomerRefNo).HasMaxLength(50);
            entity.Property(e => e.DeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.DeliveryDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeliveryInstruction1).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction2).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction3).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction4).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction5).HasMaxLength(60);
            entity.Property(e => e.DeliveryTerm).HasMaxLength(20);
            entity.Property(e => e.DeliveryToAddress1).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress2).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress3).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress4).HasMaxLength(45);
            entity.Property(e => e.DeliveryToCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryToName).HasMaxLength(80);
            entity.Property(e => e.DeliveryType).HasMaxLength(5);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.EdiRemark).HasMaxLength(50);
            entity.Property(e => e.Eta).HasColumnType("datetime");
            entity.Property(e => e.Etd).HasColumnType("datetime");
            entity.Property(e => e.FeederVesselName).HasMaxLength(50);
            entity.Property(e => e.FeederVoyage).HasMaxLength(20);
            entity.Property(e => e.FirstViaPortCode).HasMaxLength(5);
            entity.Property(e => e.Freetime).HasMaxLength(50);
            entity.Property(e => e.FrtPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.GeneralRemark).HasMaxLength(255);
            entity.Property(e => e.GeneratingBbfeeFlag)
                .HasMaxLength(1)
                .HasColumnName("GeneratingBBFeeFlag");
            entity.Property(e => e.GrossProfit).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.GrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.HawbHblNo)
                .HasMaxLength(30)
                .HasColumnName("HAwbHblNo");
            entity.Property(e => e.HouseSeqNo).HasMaxLength(10);
            entity.Property(e => e.InvoiceCompleteFlag).HasMaxLength(1);
            entity.Property(e => e.InvoiceLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.JobCostingRemark).HasMaxLength(255);
            entity.Property(e => e.JobDate).HasColumnType("datetime");
            entity.Property(e => e.JobMth).HasMaxLength(6);
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.LinkingToAutoJob).HasMaxLength(1);
            entity.Property(e => e.LocalJobFlag).HasMaxLength(1);
            entity.Property(e => e.LockDocumentFlag).HasMaxLength(1);
            entity.Property(e => e.MasterJobNo).HasMaxLength(20);
            entity.Property(e => e.MawbOblNo)
                .HasMaxLength(30)
                .HasColumnName("MAwbOblNo");
            entity.Property(e => e.MiscFlag).HasMaxLength(1);
            entity.Property(e => e.ModuleCode).HasMaxLength(2);
            entity.Property(e => e.MotherVesselName).HasMaxLength(50);
            entity.Property(e => e.MotherVoyage).HasMaxLength(20);
            entity.Property(e => e.MultiModalFlag).HasMaxLength(1);
            entity.Property(e => e.MultiModalJobNo).HasMaxLength(20);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.OriginalBranchCode).HasMaxLength(10);
            entity.Property(e => e.OriginalDepartmentCode).HasMaxLength(10);
            entity.Property(e => e.OtherPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.Payment).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.PaymentInstruction).HasMaxLength(255);
            entity.Property(e => e.PaymentRemark).HasMaxLength(255);
            entity.Property(e => e.PermitNo).HasMaxLength(260);
            entity.Property(e => e.Place).HasMaxLength(10);
            entity.Property(e => e.PlexisOnHandNo).HasMaxLength(30);
            entity.Property(e => e.PortOfDischargeCode).HasMaxLength(5);
            entity.Property(e => e.PortOfDischargeName).HasMaxLength(45);
            entity.Property(e => e.PortOfLoading).HasMaxLength(5);
            entity.Property(e => e.PortOfLoadingName).HasMaxLength(45);
            entity.Property(e => e.PostFlag).HasMaxLength(1);
            entity.Property(e => e.PpCcFlag).HasMaxLength(1);
            entity.Property(e => e.ProductCode).HasMaxLength(10);
            entity.Property(e => e.ProvisionCostAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.PurchaseAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ReceiptAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.Remark).HasMaxLength(255);
            entity.Property(e => e.SalesAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.ShipmentType).HasMaxLength(2);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperName).HasMaxLength(80);
            entity.Property(e => e.ShippinglineCode).HasMaxLength(12);
            entity.Property(e => e.SourceJobNo).HasMaxLength(20);
            entity.Property(e => e.SourceSiteCode).HasMaxLength(20);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.SubMasterFlag).HasMaxLength(1);
            entity.Property(e => e.TemplateName).HasMaxLength(50);
            entity.Property(e => e.Termcode).HasMaxLength(3);
            entity.Property(e => e.TotalPackages).HasMaxLength(50);
            entity.Property(e => e.TransportCompanyAddress1).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress2).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress3).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress4).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyCode).HasMaxLength(10);
            entity.Property(e => e.TransportCompanyName).HasMaxLength(80);
            entity.Property(e => e.TransportJobNo).HasMaxLength(20);
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserDefine01).HasMaxLength(255);
            entity.Property(e => e.UserDefine02).HasMaxLength(255);
            entity.Property(e => e.UserDefine03).HasMaxLength(255);
            entity.Property(e => e.UserDefine04).HasMaxLength(255);
            entity.Property(e => e.UserDefine05).HasMaxLength(255);
            entity.Property(e => e.UserDefine06).HasMaxLength(255);
            entity.Property(e => e.UserDefine07).HasMaxLength(255);
            entity.Property(e => e.UserDefine08).HasMaxLength(255);
            entity.Property(e => e.UserDefine09).HasMaxLength(255);
            entity.Property(e => e.UserDefine10).HasMaxLength(255);
            entity.Property(e => e.UserDefine11).HasMaxLength(255);
            entity.Property(e => e.UserDefine12).HasMaxLength(255);
            entity.Property(e => e.UserDefine13).HasMaxLength(255);
            entity.Property(e => e.UserDefine14).HasMaxLength(255);
            entity.Property(e => e.UserDefine15).HasMaxLength(255);
            entity.Property(e => e.UserDefine16).HasMaxLength(255);
            entity.Property(e => e.UserDefine17).HasMaxLength(255);
            entity.Property(e => e.UserDefine18).HasMaxLength(255);
            entity.Property(e => e.UserDefine19).HasMaxLength(255);
            entity.Property(e => e.UserDefine20).HasMaxLength(255);
            entity.Property(e => e.UserDefine21).HasMaxLength(255);
            entity.Property(e => e.UserDefine22).HasMaxLength(255);
            entity.Property(e => e.UserDefine23).HasMaxLength(255);
            entity.Property(e => e.UserDefine24).HasMaxLength(255);
            entity.Property(e => e.UserDefine25).HasMaxLength(255);
            entity.Property(e => e.UserDefine26).HasMaxLength(255);
            entity.Property(e => e.UserDefine27).HasMaxLength(255);
            entity.Property(e => e.UserDefine28).HasMaxLength(255);
            entity.Property(e => e.UserDefine29).HasMaxLength(255);
            entity.Property(e => e.UserDefine30).HasMaxLength(255);
            entity.Property(e => e.UserDefine31).HasMaxLength(255);
            entity.Property(e => e.UserDefine32).HasMaxLength(255);
            entity.Property(e => e.UserDefine33).HasMaxLength(255);
            entity.Property(e => e.UserDefine34).HasMaxLength(255);
            entity.Property(e => e.UserDefine35).HasMaxLength(255);
            entity.Property(e => e.UserDefine36).HasMaxLength(255);
            entity.Property(e => e.UserDefine37).HasMaxLength(255);
            entity.Property(e => e.UserDefine38).HasMaxLength(255);
            entity.Property(e => e.UserDefine39).HasMaxLength(255);
            entity.Property(e => e.UserDefine40).HasMaxLength(255);
            entity.Property(e => e.UserDefine41).HasMaxLength(255);
            entity.Property(e => e.UserDefine42).HasMaxLength(255);
            entity.Property(e => e.UserDefine43).HasMaxLength(255);
            entity.Property(e => e.UserDefine44).HasMaxLength(255);
            entity.Property(e => e.UserDefine45).HasMaxLength(255);
            entity.Property(e => e.UserDefine46).HasMaxLength(255);
            entity.Property(e => e.UserDefine47).HasMaxLength(255);
            entity.Property(e => e.UserDefine48).HasMaxLength(255);
            entity.Property(e => e.UserDefine49).HasMaxLength(255);
            entity.Property(e => e.UserDefine50).HasMaxLength(255);
            entity.Property(e => e.UserGroup).HasMaxLength(10);
            entity.Property(e => e.VesselCode).HasMaxLength(50);
            entity.Property(e => e.VesselName).HasMaxLength(50);
            entity.Property(e => e.Volume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.VoyageNo).HasMaxLength(20);
            entity.Property(e => e.WorkStation).HasMaxLength(50);
        });

        modelBuilder.Entity<VSeaExportBillofLadding>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vSeaExportBillofLaddings");

            entity.Property(e => e.AgentCode).HasMaxLength(10);
            entity.Property(e => e.AlsoNotifyAcctCode).HasMaxLength(15);
            entity.Property(e => e.AlsoNotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyCode).HasMaxLength(10);
            entity.Property(e => e.AlsoNotifyName).HasMaxLength(80);
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.AtaDate).HasColumnType("datetime");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.BarCode).HasMaxLength(50);
            entity.Property(e => e.BillMode).HasMaxLength(50);
            entity.Property(e => e.BillToCode).HasMaxLength(8);
            entity.Property(e => e.BillingDate).HasColumnType("datetime");
            entity.Property(e => e.BillingInstruction).HasMaxLength(255);
            entity.Property(e => e.BlAttachFlag).HasMaxLength(1);
            entity.Property(e => e.BlChargeApproveFlag).HasMaxLength(1);
            entity.Property(e => e.BlIssueDate).HasColumnType("datetime");
            entity.Property(e => e.BlIssuePlace).HasMaxLength(45);
            entity.Property(e => e.BlNo).HasMaxLength(30);
            entity.Property(e => e.BlReadyDate).HasColumnType("datetime");
            entity.Property(e => e.BlSurrenderFlag).HasMaxLength(1);
            entity.Property(e => e.BlType).HasMaxLength(50);
            entity.Property(e => e.BookingContainer).HasMaxLength(50);
            entity.Property(e => e.BookingNo).HasMaxLength(50);
            entity.Property(e => e.Branch)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("branch");
            entity.Property(e => e.BranchCode).HasMaxLength(10);
            entity.Property(e => e.ByWhom).HasMaxLength(50);
            entity.Property(e => e.CargoClass).HasMaxLength(10);
            entity.Property(e => e.CargoCollectionDate).HasColumnType("datetime");
            entity.Property(e => e.CargoReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.CargoType).HasMaxLength(5);
            entity.Property(e => e.ClearingRemark).HasMaxLength(255);
            entity.Property(e => e.CloseConsol).HasMaxLength(1);
            entity.Property(e => e.CloseDateTime).HasColumnType("datetime");
            entity.Property(e => e.CollectFromAddress1).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress2).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress3).HasMaxLength(255);
            entity.Property(e => e.CollectFromAddress4).HasMaxLength(255);
            entity.Property(e => e.CollectFromCode).HasMaxLength(10);
            entity.Property(e => e.CollectFromContactName).HasMaxLength(50);
            entity.Property(e => e.CollectFromName).HasMaxLength(255);
            entity.Property(e => e.ColoaderCode).HasMaxLength(10);
            entity.Property(e => e.ColoaderName).HasMaxLength(80);
            entity.Property(e => e.ColoaderRefNo).HasMaxLength(20);
            entity.Property(e => e.CommodityCode).HasMaxLength(10);
            entity.Property(e => e.CommodityDescription).HasMaxLength(50);
            entity.Property(e => e.ConfirmArrivalDate).HasColumnType("datetime");
            entity.Property(e => e.ConfirmDepartureDate).HasColumnType("datetime");
            entity.Property(e => e.ConfirmDrafBldate)
                .HasColumnType("datetime")
                .HasColumnName("ConfirmDrafBLDate");
            entity.Property(e => e.ConsigneeAccCode).HasMaxLength(255);
            entity.Property(e => e.ConsigneeAddress1).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress2).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress3).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress4).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress5).HasMaxLength(45);
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeName).HasMaxLength(255);
            entity.Property(e => e.ContainerNo).HasMaxLength(500);
            entity.Property(e => e.ContainerNoType).HasMaxLength(1000);
            entity.Property(e => e.ContainerSealNo).HasMaxLength(1000);
            entity.Property(e => e.ContainerSealNoType).HasMaxLength(1000);
            entity.Property(e => e.ContainerType1).HasMaxLength(5);
            entity.Property(e => e.ContainerType2).HasMaxLength(5);
            entity.Property(e => e.ContainerType3).HasMaxLength(5);
            entity.Property(e => e.ContainerType4).HasMaxLength(5);
            entity.Property(e => e.ContrFlag).HasMaxLength(4);
            entity.Property(e => e.CopyTemplateName).HasMaxLength(50);
            entity.Property(e => e.CopyTemplateRemark).HasMaxLength(255);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrCode).HasMaxLength(3);
            entity.Property(e => e.CurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.CustomValue).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerContactName).HasMaxLength(50);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.CustomerRefNo).HasMaxLength(50);
            entity.Property(e => e.CustomsClearDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress5).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.DeliveryInstruction1).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction2).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction3).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction4).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction5).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction6).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction7).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction8).HasMaxLength(60);
            entity.Property(e => e.DeliveryOrderReleaseDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryOrderReleaseTo).HasMaxLength(80);
            entity.Property(e => e.DeliveryToAddress1).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress2).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress3).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress4).HasMaxLength(45);
            entity.Property(e => e.DeliveryToCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryToContactName).HasMaxLength(50);
            entity.Property(e => e.DeliveryToName).HasMaxLength(80);
            entity.Property(e => e.DeliveryType).HasMaxLength(5);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.DepotAddress1).HasMaxLength(45);
            entity.Property(e => e.DepotAddress2).HasMaxLength(45);
            entity.Property(e => e.DepotAddress3).HasMaxLength(45);
            entity.Property(e => e.DepotAddress4).HasMaxLength(45);
            entity.Property(e => e.DepotCode).HasMaxLength(10);
            entity.Property(e => e.DepotName).HasMaxLength(80);
            entity.Property(e => e.DestCargoType).HasMaxLength(5);
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestEta).HasColumnType("datetime");
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.DivisionCode).HasMaxLength(10);
            entity.Property(e => e.DraftBldate)
                .HasColumnType("datetime")
                .HasColumnName("DraftBLDate");
            entity.Property(e => e.EtaDate).HasColumnType("datetime");
            entity.Property(e => e.EtdDate).HasColumnType("datetime");
            entity.Property(e => e.ExportReference1).HasMaxLength(50);
            entity.Property(e => e.ExportReference2).HasMaxLength(50);
            entity.Property(e => e.ExportReference3).HasMaxLength(50);
            entity.Property(e => e.FeederVesselName).HasMaxLength(50);
            entity.Property(e => e.FeederVoyage).HasMaxLength(20);
            entity.Property(e => e.FfReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.FifthViaPortCode).HasMaxLength(5);
            entity.Property(e => e.FirstViaAtaDate).HasColumnType("datetime");
            entity.Property(e => e.FirstViaEtaDate).HasColumnType("datetime");
            entity.Property(e => e.FirstViaEtdDate).HasColumnType("datetime");
            entity.Property(e => e.FirstViaPortCode).HasMaxLength(5);
            entity.Property(e => e.Footer1).HasMaxLength(80);
            entity.Property(e => e.Footer2).HasMaxLength(80);
            entity.Property(e => e.Footer3).HasMaxLength(80);
            entity.Property(e => e.Footer4).HasMaxLength(80);
            entity.Property(e => e.Footer5).HasMaxLength(80);
            entity.Property(e => e.FourthViaPortCode).HasMaxLength(5);
            entity.Property(e => e.FreeHouseFlag).HasMaxLength(50);
            entity.Property(e => e.FreightTerm).HasMaxLength(80);
            entity.Property(e => e.FrtBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.FrtPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.HaulierRemark).HasMaxLength(255);
            entity.Property(e => e.HouseJobNo).HasMaxLength(20);
            entity.Property(e => e.ImportJobNo).HasMaxLength(20);
            entity.Property(e => e.ImportRate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.InsuranceAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.IsInvoiced).HasMaxLength(50);
            entity.Property(e => e.IssueBy).HasMaxLength(50);
            entity.Property(e => e.JobDate).HasColumnType("datetime");
            entity.Property(e => e.JobMth).HasMaxLength(6);
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.LadenDate).HasColumnType("datetime");
            entity.Property(e => e.LetterOfCreditNo).HasMaxLength(50);
            entity.Property(e => e.LocalProfitPercent).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.LodgeDate).HasColumnType("datetime");
            entity.Property(e => e.LotNo).HasMaxLength(50);
            entity.Property(e => e.MasterJobNo).HasMaxLength(20);
            entity.Property(e => e.MaxGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.MaxVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.MotherVesselName).HasMaxLength(50);
            entity.Property(e => e.MotherVoyage).HasMaxLength(20);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.NotifyAcctCode).HasMaxLength(15);
            entity.Property(e => e.NotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress5).HasMaxLength(45);
            entity.Property(e => e.NotifyAtaDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyAtdDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyCode).HasMaxLength(10);
            entity.Property(e => e.NotifyName).HasMaxLength(80);
            entity.Property(e => e.OblFrtPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.OblRemark).HasMaxLength(255);
            entity.Property(e => e.OblSurrenderFlag).HasMaxLength(1);
            entity.Property(e => e.Oblno)
                .HasMaxLength(30)
                .HasColumnName("OBLNo");
            entity.Property(e => e.OnCarriageCharges).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.OriginalBlNo).HasMaxLength(30);
            entity.Property(e => e.OriginalBookingNo).HasMaxLength(20);
            entity.Property(e => e.OriginalBranchCode).HasMaxLength(10);
            entity.Property(e => e.OriginalDepartmentCode).HasMaxLength(10);
            entity.Property(e => e.OtherBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.OtherPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.OverseasProfitPercent).HasColumnType("decimal(13, 3)");
            entity.Property(e => e.PayableAt).HasMaxLength(45);
            entity.Property(e => e.PermitNo).HasMaxLength(260);
            entity.Property(e => e.PickUpDate).HasColumnType("datetime");
            entity.Property(e => e.PickupDateTime).HasColumnType("datetime");
            entity.Property(e => e.PlaceOfDelivery).HasMaxLength(45);
            entity.Property(e => e.PlaceOfReceipt).HasMaxLength(45);
            entity.Property(e => e.PortOfDischargeCode).HasMaxLength(5);
            entity.Property(e => e.PortOfDischargeName).HasMaxLength(45);
            entity.Property(e => e.PortOfLoadingCode).HasMaxLength(5);
            entity.Property(e => e.PortOfLoadingName).HasMaxLength(45);
            entity.Property(e => e.PpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.PpAt).HasMaxLength(45);
            entity.Property(e => e.PreAlertDestDate).HasColumnType("datetime");
            entity.Property(e => e.PreCarriage).HasMaxLength(80);
            entity.Property(e => e.PrincipleAgentCode).HasMaxLength(12);
            entity.Property(e => e.PrintFlag).HasMaxLength(1);
            entity.Property(e => e.QuotationNo).HasMaxLength(15);
            entity.Property(e => e.Rebate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RebateFlag).HasMaxLength(1);
            entity.Property(e => e.RebatePerShp).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RecStatus).HasMaxLength(5);
            entity.Property(e => e.Remark).HasMaxLength(255);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.SaidToContain).HasMaxLength(255);
            entity.Property(e => e.SalesCoordinator1).HasMaxLength(20);
            entity.Property(e => e.SalesCoordinator2).HasMaxLength(20);
            entity.Property(e => e.SalesDescription1).HasMaxLength(80);
            entity.Property(e => e.SalesDescription2).HasMaxLength(80);
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.ScnCode).HasMaxLength(10);
            entity.Property(e => e.SecondViaPortCode).HasMaxLength(5);
            entity.Property(e => e.Sector).HasMaxLength(50);
            entity.Property(e => e.SendOn).HasColumnType("datetime");
            entity.Property(e => e.ServiceIndicator).HasMaxLength(50);
            entity.Property(e => e.ServiceLevel).HasMaxLength(10);
            entity.Property(e => e.ShipDate).HasColumnType("datetime");
            entity.Property(e => e.ShipMode).HasMaxLength(50);
            entity.Property(e => e.ShipmentType).HasMaxLength(1);
            entity.Property(e => e.ShipperAccCode).HasMaxLength(16);
            entity.Property(e => e.ShipperAddress1).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress2).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress3).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress4).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress5).HasMaxLength(45);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperCountFlag).HasMaxLength(1);
            entity.Property(e => e.ShipperName).HasMaxLength(80);
            entity.Property(e => e.ShippingDescription).HasMaxLength(2000);
            entity.Property(e => e.ShippingMarkNo).HasMaxLength(1000);
            entity.Property(e => e.ShippingPkg).HasMaxLength(255);
            entity.Property(e => e.ShippinglineCode).HasMaxLength(12);
            entity.Property(e => e.SignBy).HasMaxLength(50);
            entity.Property(e => e.SiteCode).HasMaxLength(20);
            entity.Property(e => e.SmkShipAgentCode).HasMaxLength(12);
            entity.Property(e => e.SourceCompanyCode).HasMaxLength(5);
            entity.Property(e => e.SourceCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobNo).HasMaxLength(20);
            entity.Property(e => e.SourceSiteCode).HasMaxLength(20);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.StuffAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.StuffAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.StuffAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.StuffAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.StuffAgentCode).HasMaxLength(10);
            entity.Property(e => e.StuffAgentName).HasMaxLength(80);
            entity.Property(e => e.StuffDate).HasColumnType("datetime");
            entity.Property(e => e.SubMasterFlag).HasMaxLength(1);
            entity.Property(e => e.SubmitPreAlertDate).HasColumnType("datetime");
            entity.Property(e => e.SubmitSidate).HasColumnType("datetime");
            entity.Property(e => e.SubmitVgmdate).HasColumnType("datetime");
            entity.Property(e => e.SubmittedToTrackingApiDate).HasColumnType("datetime");
            entity.Property(e => e.SupplierAmt).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.SupplierCurrCode).HasMaxLength(50);
            entity.Property(e => e.SupplierLocalAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.SwitchBlNo).HasMaxLength(30);
            entity.Property(e => e.SwitchConsigneeAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.SwitchConsigneeName).HasMaxLength(80);
            entity.Property(e => e.SwitchDeliveryAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.SwitchDeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.SwitchNotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyCode).HasMaxLength(10);
            entity.Property(e => e.SwitchNotifyName).HasMaxLength(80);
            entity.Property(e => e.SwitchShipperAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperCode).HasMaxLength(10);
            entity.Property(e => e.SwitchShipperName).HasMaxLength(80);
            entity.Property(e => e.TableName).HasMaxLength(10);
            entity.Property(e => e.TallyBy).HasMaxLength(50);
            entity.Property(e => e.TargetCompanyCode).HasMaxLength(5);
            entity.Property(e => e.TargetJobNo).HasMaxLength(20);
            entity.Property(e => e.TargetSiteCode).HasMaxLength(20);
            entity.Property(e => e.TaxCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TaxPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TaxRefundCompanyCode).HasMaxLength(10);
            entity.Property(e => e.TaxRefundCompanyName).HasMaxLength(80);
            entity.Property(e => e.TaxRefundIssueDate).HasColumnType("datetime");
            entity.Property(e => e.TaxRefundNo).HasMaxLength(20);
            entity.Property(e => e.TaxRefundReturnDate).HasColumnType("datetime");
            entity.Property(e => e.TelexReleaseFlag).HasMaxLength(1);
            entity.Property(e => e.TemplateName).HasMaxLength(50);
            entity.Property(e => e.Terminal).HasMaxLength(20);
            entity.Property(e => e.ThirdViaPortCode).HasMaxLength(5);
            entity.Property(e => e.TotalBookingGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalBookingVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalContainer).HasMaxLength(50);
            entity.Property(e => e.TotalGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalPcsInWord).HasMaxLength(254);
            entity.Property(e => e.TotalVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TransportCompanyCode).HasMaxLength(10);
            entity.Property(e => e.TransportCompanyName).HasMaxLength(80);
            entity.Property(e => e.TruckNo).HasMaxLength(50);
            entity.Property(e => e.TruckingDate).HasColumnType("datetime");
            entity.Property(e => e.TruckingDateRemark).HasMaxLength(50);
            entity.Property(e => e.UcrNo).HasMaxLength(250);
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UomDescription).HasMaxLength(50);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserDefine01).HasMaxLength(255);
            entity.Property(e => e.UserDefine02).HasMaxLength(255);
            entity.Property(e => e.UserDefine03).HasMaxLength(255);
            entity.Property(e => e.UserDefine04).HasMaxLength(255);
            entity.Property(e => e.UserDefine05).HasMaxLength(255);
            entity.Property(e => e.UserDefine06).HasMaxLength(255);
            entity.Property(e => e.UserDefine07).HasMaxLength(255);
            entity.Property(e => e.UserDefine08).HasMaxLength(255);
            entity.Property(e => e.UserDefine09).HasMaxLength(255);
            entity.Property(e => e.UserDefine10).HasMaxLength(255);
            entity.Property(e => e.UserDefine11).HasMaxLength(255);
            entity.Property(e => e.UserDefine12).HasMaxLength(255);
            entity.Property(e => e.UserDefine13).HasMaxLength(255);
            entity.Property(e => e.UserDefine14).HasMaxLength(255);
            entity.Property(e => e.UserDefine15).HasMaxLength(255);
            entity.Property(e => e.UserDefine16).HasMaxLength(255);
            entity.Property(e => e.UserDefine17).HasMaxLength(255);
            entity.Property(e => e.UserDefine18).HasMaxLength(255);
            entity.Property(e => e.UserDefine19).HasMaxLength(255);
            entity.Property(e => e.UserDefine20).HasMaxLength(255);
            entity.Property(e => e.UserDefine21).HasMaxLength(255);
            entity.Property(e => e.UserDefine22).HasMaxLength(255);
            entity.Property(e => e.UserDefine23).HasMaxLength(255);
            entity.Property(e => e.UserDefine24).HasMaxLength(255);
            entity.Property(e => e.UserDefine25).HasMaxLength(255);
            entity.Property(e => e.UserDefine26).HasMaxLength(255);
            entity.Property(e => e.UserDefine27).HasMaxLength(255);
            entity.Property(e => e.UserDefine28).HasMaxLength(255);
            entity.Property(e => e.UserDefine29).HasMaxLength(255);
            entity.Property(e => e.UserDefine30).HasMaxLength(255);
            entity.Property(e => e.UserDefine31).HasMaxLength(255);
            entity.Property(e => e.UserDefine32).HasMaxLength(255);
            entity.Property(e => e.UserDefine33).HasMaxLength(255);
            entity.Property(e => e.UserDefine34).HasMaxLength(255);
            entity.Property(e => e.UserDefine35).HasMaxLength(255);
            entity.Property(e => e.UserDefine36).HasMaxLength(255);
            entity.Property(e => e.UserDefine37).HasMaxLength(255);
            entity.Property(e => e.UserDefine38).HasMaxLength(255);
            entity.Property(e => e.UserDefine39).HasMaxLength(255);
            entity.Property(e => e.UserDefine40).HasMaxLength(255);
            entity.Property(e => e.UserGroup).HasMaxLength(10);
            entity.Property(e => e.VesselCode).HasMaxLength(50);
            entity.Property(e => e.VesselName).HasMaxLength(50);
            entity.Property(e => e.VesselRemark).HasMaxLength(50);
            entity.Property(e => e.VoyageId).HasMaxLength(10);
            entity.Property(e => e.VoyageNo).HasMaxLength(20);
            entity.Property(e => e.WorkStation).HasMaxLength(50);
            entity.Property(e => e.YardAddress1).HasMaxLength(45);
            entity.Property(e => e.YardAddress2).HasMaxLength(45);
            entity.Property(e => e.YardAddress3).HasMaxLength(45);
            entity.Property(e => e.YardAddress4).HasMaxLength(45);
            entity.Property(e => e.YardCode).HasMaxLength(10);
            entity.Property(e => e.YardName).HasMaxLength(80);
        });

        modelBuilder.Entity<VSeaImportBillofLadding>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vSeaImportBillofLaddings");

            entity.Property(e => e.AgentCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.AgentCode).HasMaxLength(10);
            entity.Property(e => e.AgentPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.AirExportFlag).HasMaxLength(1);
            entity.Property(e => e.AlsoNotifyAcctCode).HasMaxLength(15);
            entity.Property(e => e.AlsoNotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.AlsoNotifyCode).HasMaxLength(10);
            entity.Property(e => e.AlsoNotifyName).HasMaxLength(80);
            entity.Property(e => e.AlternateBlNo).HasMaxLength(30);
            entity.Property(e => e.AppointAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.AppointAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.AppointAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.AppointAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.AppointAgentCode).HasMaxLength(10);
            entity.Property(e => e.AppointAgentContactName).HasMaxLength(50);
            entity.Property(e => e.AppointAgentFax).HasMaxLength(30);
            entity.Property(e => e.AppointAgentName).HasMaxLength(80);
            entity.Property(e => e.AppointAgentTelephone).HasMaxLength(30);
            entity.Property(e => e.ArrivalDateTime).HasColumnType("datetime");
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.AttachmentFlag).HasMaxLength(1);
            entity.Property(e => e.BarCode).HasMaxLength(50);
            entity.Property(e => e.BillMode).HasMaxLength(2);
            entity.Property(e => e.BillToCode).HasMaxLength(8);
            entity.Property(e => e.BillingDate).HasColumnType("datetime");
            entity.Property(e => e.BillingInstruction).HasMaxLength(255);
            entity.Property(e => e.BlIssueDate).HasColumnType("datetime");
            entity.Property(e => e.BlIssuePlace).HasMaxLength(45);
            entity.Property(e => e.BlNo).HasMaxLength(30);
            entity.Property(e => e.BlType).HasMaxLength(1);
            entity.Property(e => e.BookingNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Branch)
                .HasMaxLength(2)
                .IsUnicode(false)
                .HasColumnName("branch");
            entity.Property(e => e.BranchCode).HasMaxLength(10);
            entity.Property(e => e.BreakBulkAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.BreakBulkAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.BreakBulkAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.BreakBulkAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.BreakBulkAgentCode).HasMaxLength(10);
            entity.Property(e => e.BreakBulkAgentName).HasMaxLength(80);
            entity.Property(e => e.ByWhom).HasMaxLength(50);
            entity.Property(e => e.CargoClass).HasMaxLength(10);
            entity.Property(e => e.CargoCollectionDate).HasColumnType("datetime");
            entity.Property(e => e.CargoRcvDate).HasColumnType("datetime");
            entity.Property(e => e.CargoReadyDate).HasColumnType("datetime");
            entity.Property(e => e.CargoReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.CargoType).HasMaxLength(5);
            entity.Property(e => e.CarrierCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CarrierPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CfsChargeInstruction).HasMaxLength(255);
            entity.Property(e => e.ChargeCollectAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.ChargeCollectRemark).HasMaxLength(80);
            entity.Property(e => e.ClearBy).HasMaxLength(50);
            entity.Property(e => e.ClearDateTime).HasColumnType("datetime");
            entity.Property(e => e.ClearingRemark).HasMaxLength(255);
            entity.Property(e => e.ClientCode).HasMaxLength(8);
            entity.Property(e => e.CollectCashAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CollectDateTime).HasColumnType("datetime");
            entity.Property(e => e.CollectFromAddress1).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress2).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress3).HasMaxLength(45);
            entity.Property(e => e.CollectFromAddress4).HasMaxLength(45);
            entity.Property(e => e.CollectFromCode).HasMaxLength(10);
            entity.Property(e => e.CollectFromContactName).HasMaxLength(50);
            entity.Property(e => e.CollectFromName).HasMaxLength(80);
            entity.Property(e => e.CollectionFromPlace).HasMaxLength(10);
            entity.Property(e => e.ColoaderCode).HasMaxLength(10);
            entity.Property(e => e.ColoaderName).HasMaxLength(80);
            entity.Property(e => e.ColoaderRefNo).HasMaxLength(20);
            entity.Property(e => e.CommodityCode).HasMaxLength(10);
            entity.Property(e => e.CommodityDescription).HasMaxLength(50);
            entity.Property(e => e.CommodityDescription01).HasMaxLength(255);
            entity.Property(e => e.ConfirmDraftHbldate)
                .HasColumnType("datetime")
                .HasColumnName("ConfirmDraftHBLDate");
            entity.Property(e => e.ConsigneeAccCode).HasMaxLength(16);
            entity.Property(e => e.ConsigneeAddress1).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress2).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress3).HasMaxLength(45);
            entity.Property(e => e.ConsigneeAddress4).HasMaxLength(45);
            entity.Property(e => e.ConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeContact).HasMaxLength(50);
            entity.Property(e => e.ConsigneeName).HasMaxLength(80);
            entity.Property(e => e.ConsigneePostalCode).HasMaxLength(10);
            entity.Property(e => e.ConsigneeTelephone).HasMaxLength(30);
            entity.Property(e => e.ContainerNo).HasMaxLength(500);
            entity.Property(e => e.ContainerNoType).HasMaxLength(1000);
            entity.Property(e => e.ContainerSealNo).HasMaxLength(1000);
            entity.Property(e => e.ContainerSealNoType).HasMaxLength(1000);
            entity.Property(e => e.ContrFlag).HasMaxLength(4);
            entity.Property(e => e.CopyTemplateName).HasMaxLength(50);
            entity.Property(e => e.CopyTemplateRemark).HasMaxLength(255);
            entity.Property(e => e.CrNo).HasMaxLength(15);
            entity.Property(e => e.CreateBy).HasMaxLength(50);
            entity.Property(e => e.CreateDateTime).HasColumnType("datetime");
            entity.Property(e => e.CurrCode).HasMaxLength(3);
            entity.Property(e => e.CurrRate).HasColumnType("decimal(17, 10)");
            entity.Property(e => e.CustomDeclareValue).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.CustomerCode).HasMaxLength(10);
            entity.Property(e => e.CustomerContactName).HasMaxLength(50);
            entity.Property(e => e.CustomerName).HasMaxLength(80);
            entity.Property(e => e.CustomerRefNo).HasMaxLength(50);
            entity.Property(e => e.CustomsClearDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.DeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.DeliveryDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryDateTime).HasColumnType("datetime");
            entity.Property(e => e.DeliveryInstruction1).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction2).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction3).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction4).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction5).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction6).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction7).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstruction8).HasMaxLength(60);
            entity.Property(e => e.DeliveryInstructionTemplateName).HasMaxLength(50);
            entity.Property(e => e.DeliveryNo).HasMaxLength(10);
            entity.Property(e => e.DeliveryOrderNo).HasMaxLength(20);
            entity.Property(e => e.DeliveryOrderReadyFlag).HasMaxLength(1);
            entity.Property(e => e.DeliveryOrderReadyRemark).HasMaxLength(50);
            entity.Property(e => e.DeliveryOrderReleaseDate).HasColumnType("datetime");
            entity.Property(e => e.DeliveryOrderReleaseTo).HasMaxLength(80);
            entity.Property(e => e.DeliveryToAddress1).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress2).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress3).HasMaxLength(45);
            entity.Property(e => e.DeliveryToAddress4).HasMaxLength(45);
            entity.Property(e => e.DeliveryToCode).HasMaxLength(10);
            entity.Property(e => e.DeliveryToContactName).HasMaxLength(50);
            entity.Property(e => e.DeliveryToName).HasMaxLength(80);
            entity.Property(e => e.DeliveryType).HasMaxLength(5);
            entity.Property(e => e.DepartmentCode).HasMaxLength(10);
            entity.Property(e => e.DepotAddress1).HasMaxLength(45);
            entity.Property(e => e.DepotAddress2).HasMaxLength(45);
            entity.Property(e => e.DepotAddress3).HasMaxLength(45);
            entity.Property(e => e.DepotAddress4).HasMaxLength(45);
            entity.Property(e => e.DepotCode).HasMaxLength(10);
            entity.Property(e => e.DepotInstruction1).HasMaxLength(60);
            entity.Property(e => e.DepotInstruction2).HasMaxLength(60);
            entity.Property(e => e.DepotInstruction3).HasMaxLength(60);
            entity.Property(e => e.DepotInstruction4).HasMaxLength(60);
            entity.Property(e => e.DepotName).HasMaxLength(80);
            entity.Property(e => e.DescrepancyDesc).HasMaxLength(100);
            entity.Property(e => e.DestCargoType).HasMaxLength(5);
            entity.Property(e => e.DestCode).HasMaxLength(3);
            entity.Property(e => e.DestEta).HasColumnType("datetime");
            entity.Property(e => e.DestName).HasMaxLength(45);
            entity.Property(e => e.DgFlag).HasMaxLength(1);
            entity.Property(e => e.DivisionCode).HasMaxLength(10);
            entity.Property(e => e.DocRcvDate).HasColumnType("datetime");
            entity.Property(e => e.DraftBldate)
                .HasColumnType("datetime")
                .HasColumnName("DraftBLDate");
            entity.Property(e => e.EmptyContainerDateTime).HasColumnType("datetime");
            entity.Property(e => e.EtaDate).HasColumnType("datetime");
            entity.Property(e => e.EtdDate).HasColumnType("datetime");
            entity.Property(e => e.ExportBookingNo).HasMaxLength(255);
            entity.Property(e => e.ExportColoaderCode).HasMaxLength(10);
            entity.Property(e => e.ExportColoaderName).HasMaxLength(80);
            entity.Property(e => e.ExportColoaderRefNo).HasMaxLength(20);
            entity.Property(e => e.ExportEta).HasColumnType("datetime");
            entity.Property(e => e.ExportEtd).HasColumnType("datetime");
            entity.Property(e => e.ExportJobNo).HasMaxLength(255);
            entity.Property(e => e.ExportNote).HasMaxLength(255);
            entity.Property(e => e.ExportPortOfDischargeCode).HasMaxLength(5);
            entity.Property(e => e.ExportVesselCode).HasMaxLength(50);
            entity.Property(e => e.ExportVesselName).HasMaxLength(80);
            entity.Property(e => e.ExportVoyage).HasMaxLength(20);
            entity.Property(e => e.FeederVesselName).HasMaxLength(50);
            entity.Property(e => e.FeederVoyage).HasMaxLength(20);
            entity.Property(e => e.FifthViaPortCode).HasMaxLength(5);
            entity.Property(e => e.FirstViaEtaDate).HasColumnType("datetime");
            entity.Property(e => e.FirstViaPortCode).HasMaxLength(5);
            entity.Property(e => e.FlashPoint).HasMaxLength(20);
            entity.Property(e => e.FlightStatus).HasMaxLength(50);
            entity.Property(e => e.Footer1).HasMaxLength(80);
            entity.Property(e => e.Footer2).HasMaxLength(80);
            entity.Property(e => e.Footer3).HasMaxLength(80);
            entity.Property(e => e.Footer4).HasMaxLength(80);
            entity.Property(e => e.Footer5).HasMaxLength(80);
            entity.Property(e => e.FooterTemplateName).HasMaxLength(50);
            entity.Property(e => e.FourthViaPortCode).HasMaxLength(5);
            entity.Property(e => e.FrtBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.FrtPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.HaulierRemark).HasMaxLength(255);
            entity.Property(e => e.HblNo)
                .HasMaxLength(30)
                .HasColumnName("HBlNo");
            entity.Property(e => e.HouseJobNo).HasMaxLength(20);
            entity.Property(e => e.Imco).HasMaxLength(20);
            entity.Property(e => e.ImportCurrCode).HasMaxLength(3);
            entity.Property(e => e.ImportRate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.InsuranceAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.IssueBy).HasMaxLength(50);
            entity.Property(e => e.JobDate).HasColumnType("datetime");
            entity.Property(e => e.JobMth).HasMaxLength(6);
            entity.Property(e => e.JobNo).HasMaxLength(20);
            entity.Property(e => e.JobType).HasMaxLength(10);
            entity.Property(e => e.LadenDate).HasColumnType("datetime");
            entity.Property(e => e.LetterOfCreditNo).HasMaxLength(50);
            entity.Property(e => e.Marking).HasMaxLength(50);
            entity.Property(e => e.MasterGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.MasterJobNo).HasMaxLength(20);
            entity.Property(e => e.MasterVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.MotherVesselName).HasMaxLength(50);
            entity.Property(e => e.MotherVoyage).HasMaxLength(20);
            entity.Property(e => e.NblNo)
                .HasMaxLength(30)
                .HasColumnName("NBlNo");
            entity.Property(e => e.NominationFlag).HasMaxLength(1);
            entity.Property(e => e.NominationRemark).HasMaxLength(50);
            entity.Property(e => e.Note).HasMaxLength(255);
            entity.Property(e => e.NotifyAcctCode).HasMaxLength(15);
            entity.Property(e => e.NotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.NotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.NotifyAtaDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyAtdDateTime).HasColumnType("datetime");
            entity.Property(e => e.NotifyCode).HasMaxLength(10);
            entity.Property(e => e.NotifyName).HasMaxLength(80);
            entity.Property(e => e.NvoccCode).HasMaxLength(10);
            entity.Property(e => e.OblNo)
                .HasMaxLength(30)
                .HasColumnName("OBlNo");
            entity.Property(e => e.OriginBlNo).HasMaxLength(30);
            entity.Property(e => e.OriginCode).HasMaxLength(3);
            entity.Property(e => e.OriginName).HasMaxLength(45);
            entity.Property(e => e.OriginalBranchCode).HasMaxLength(10);
            entity.Property(e => e.OriginalDepartmentCode).HasMaxLength(10);
            entity.Property(e => e.OtherBillPartyCode).HasMaxLength(10);
            entity.Property(e => e.OtherPpCcFlag).HasMaxLength(1);
            entity.Property(e => e.PayableAmt).HasMaxLength(45);
            entity.Property(e => e.PermitFlag).HasMaxLength(1);
            entity.Property(e => e.PermitNo).HasMaxLength(260);
            entity.Property(e => e.PhoneNo).HasMaxLength(20);
            entity.Property(e => e.PickupDate).HasColumnType("datetime");
            entity.Property(e => e.Place).HasMaxLength(10);
            entity.Property(e => e.PlaceOfDelivery).HasMaxLength(45);
            entity.Property(e => e.PlaceOfReceipt).HasMaxLength(45);
            entity.Property(e => e.PortOfDischargeCode).HasMaxLength(5);
            entity.Property(e => e.PortOfDischargeName).HasMaxLength(45);
            entity.Property(e => e.PortOfLoadingCode).HasMaxLength(5);
            entity.Property(e => e.PortOfLoadingName).HasMaxLength(45);
            entity.Property(e => e.PpAt).HasMaxLength(45);
            entity.Property(e => e.PreAlertDestDate).HasColumnType("datetime");
            entity.Property(e => e.PrincipleAgentCode).HasMaxLength(12);
            entity.Property(e => e.Psn).HasMaxLength(80);
            entity.Property(e => e.QuotationNo).HasMaxLength(15);
            entity.Property(e => e.RateGroup).HasMaxLength(20);
            entity.Property(e => e.Rebate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RebateFlag).HasMaxLength(1);
            entity.Property(e => e.RebatePerShp).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.RecStatus).HasMaxLength(5);
            entity.Property(e => e.ReleaseDoDate).HasColumnType("datetime");
            entity.Property(e => e.Remark).HasMaxLength(1000);
            entity.Property(e => e.SalesCoordinator1).HasMaxLength(20);
            entity.Property(e => e.SalesCoordinator2).HasMaxLength(20);
            entity.Property(e => e.SalesDescription1).HasMaxLength(80);
            entity.Property(e => e.SalesDescription2).HasMaxLength(80);
            entity.Property(e => e.SalesmanCode).HasMaxLength(10);
            entity.Property(e => e.SblNo)
                .HasMaxLength(20)
                .HasColumnName("SBlNo");
            entity.Property(e => e.ScnCode).HasMaxLength(10);
            entity.Property(e => e.SeaExportFlag).HasMaxLength(1);
            entity.Property(e => e.SecondViaPortCode).HasMaxLength(5);
            entity.Property(e => e.ServiceLevel).HasMaxLength(10);
            entity.Property(e => e.ShipDate).HasColumnType("datetime");
            entity.Property(e => e.ShipMode).HasMaxLength(50);
            entity.Property(e => e.ShipmentId).HasMaxLength(16);
            entity.Property(e => e.ShipmentType).HasMaxLength(1);
            entity.Property(e => e.ShipperAccCode).HasMaxLength(16);
            entity.Property(e => e.ShipperAddress1).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress2).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress3).HasMaxLength(45);
            entity.Property(e => e.ShipperAddress4).HasMaxLength(45);
            entity.Property(e => e.ShipperCode).HasMaxLength(10);
            entity.Property(e => e.ShipperName).HasMaxLength(80);
            entity.Property(e => e.ShippinglineCode).HasMaxLength(12);
            entity.Property(e => e.SiteCode).HasMaxLength(20);
            entity.Property(e => e.SmkShipAgentCode).HasMaxLength(12);
            entity.Property(e => e.SourceCompanyCode).HasMaxLength(5);
            entity.Property(e => e.SourceCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobCreateBy).HasMaxLength(50);
            entity.Property(e => e.SourceJobNo).HasMaxLength(20);
            entity.Property(e => e.SourceSiteCode).HasMaxLength(20);
            entity.Property(e => e.StatusCode).HasMaxLength(3);
            entity.Property(e => e.SubMasterFlag).HasMaxLength(1);
            entity.Property(e => e.SubmitAmsdate)
                .HasColumnType("datetime")
                .HasColumnName("SubmitAMSDate");
            entity.Property(e => e.SubmitEawbdate)
                .HasColumnType("datetime")
                .HasColumnName("SubmitEAWBDate");
            entity.Property(e => e.SubmitSidate)
                .HasColumnType("datetime")
                .HasColumnName("submitSIDate");
            entity.Property(e => e.SubmitVgmdate)
                .HasColumnType("datetime")
                .HasColumnName("SubmitVGMDate");
            entity.Property(e => e.SubmittedToTrackingApiDate)
                .HasColumnType("datetime")
                .HasColumnName("submittedToTrackingApiDate");
            entity.Property(e => e.SupplierCurrCode).HasMaxLength(3);
            entity.Property(e => e.SwitchBlIssueDate).HasColumnType("datetime");
            entity.Property(e => e.SwitchBlIssuePlace).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchConsigneeCode).HasMaxLength(10);
            entity.Property(e => e.SwitchConsigneeName).HasMaxLength(80);
            entity.Property(e => e.SwitchDeliveryAgentAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchDeliveryAgentCode).HasMaxLength(10);
            entity.Property(e => e.SwitchDeliveryAgentName).HasMaxLength(80);
            entity.Property(e => e.SwitchLadenDate).HasColumnType("datetime");
            entity.Property(e => e.SwitchNotifyAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchNotifyCode).HasMaxLength(10);
            entity.Property(e => e.SwitchNotifyName).HasMaxLength(80);
            entity.Property(e => e.SwitchShipperAddress1).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress2).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress3).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperAddress4).HasMaxLength(45);
            entity.Property(e => e.SwitchShipperCode).HasMaxLength(10);
            entity.Property(e => e.SwitchShipperName).HasMaxLength(80);
            entity.Property(e => e.SwitchVesselName).HasMaxLength(50);
            entity.Property(e => e.SwitchVoyageNo).HasMaxLength(20);
            entity.Property(e => e.TableName).HasMaxLength(10);
            entity.Property(e => e.TallyBy).HasMaxLength(50);
            entity.Property(e => e.TargetCompanyCode).HasMaxLength(5);
            entity.Property(e => e.TargetJobNo).HasMaxLength(20);
            entity.Property(e => e.TargetSiteCode).HasMaxLength(20);
            entity.Property(e => e.TaxCcAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TaxPpAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TelexReleaseFlag).HasMaxLength(1);
            entity.Property(e => e.TemplateName).HasMaxLength(50);
            entity.Property(e => e.Terminal).HasMaxLength(20);
            entity.Property(e => e.ThirdViaPortCode).HasMaxLength(5);
            entity.Property(e => e.TotalActualVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalChargeWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalContainer).HasMaxLength(50);
            entity.Property(e => e.TotalGrossWeight).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TotalVolume).HasColumnType("decimal(13, 4)");
            entity.Property(e => e.TranshipmentAmt).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TranshipmentCurrCode).HasMaxLength(3);
            entity.Property(e => e.TranshipmentFlag).HasMaxLength(2);
            entity.Property(e => e.TranshipmentRate).HasColumnType("decimal(13, 2)");
            entity.Property(e => e.TranshipmentRateRemark).HasMaxLength(50);
            entity.Property(e => e.TransportCompanyAddress1).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress2).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress3).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyAddress4).HasMaxLength(45);
            entity.Property(e => e.TransportCompanyCode).HasMaxLength(10);
            entity.Property(e => e.TransportCompanyContactName).HasMaxLength(50);
            entity.Property(e => e.TransportCompanyFax).HasMaxLength(30);
            entity.Property(e => e.TransportCompanyName).HasMaxLength(80);
            entity.Property(e => e.TransportCompanyTelephone).HasMaxLength(30);
            entity.Property(e => e.TrkRcvDate).HasColumnType("datetime");
            entity.Property(e => e.TrkReceiptDate).HasColumnType("datetime");
            entity.Property(e => e.TruckInDateTime).HasColumnType("datetime");
            entity.Property(e => e.TruckNo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TruckOutDateTime).HasColumnType("datetime");
            entity.Property(e => e.TruckerCode).HasMaxLength(8);
            entity.Property(e => e.TruckerName).HasMaxLength(50);
            entity.Property(e => e.TruckingDate).HasColumnType("datetime");
            entity.Property(e => e.UcrNo).HasMaxLength(50);
            entity.Property(e => e.UnNo).HasMaxLength(20);
            entity.Property(e => e.UnstuffDate).HasColumnType("datetime");
            entity.Property(e => e.UomCode).HasMaxLength(3);
            entity.Property(e => e.UpdateBy).HasMaxLength(50);
            entity.Property(e => e.UpdateDateTime).HasColumnType("datetime");
            entity.Property(e => e.UserDefine01).HasMaxLength(255);
            entity.Property(e => e.UserDefine02).HasMaxLength(255);
            entity.Property(e => e.UserDefine03).HasMaxLength(255);
            entity.Property(e => e.UserDefine04).HasMaxLength(255);
            entity.Property(e => e.UserDefine05).HasMaxLength(255);
            entity.Property(e => e.UserDefine06).HasMaxLength(255);
            entity.Property(e => e.UserDefine07).HasMaxLength(255);
            entity.Property(e => e.UserDefine08).HasMaxLength(255);
            entity.Property(e => e.UserDefine09).HasMaxLength(255);
            entity.Property(e => e.UserDefine10).HasMaxLength(255);
            entity.Property(e => e.UserDefine11).HasMaxLength(255);
            entity.Property(e => e.UserDefine12).HasMaxLength(255);
            entity.Property(e => e.UserDefine13).HasMaxLength(255);
            entity.Property(e => e.UserDefine14).HasMaxLength(255);
            entity.Property(e => e.UserDefine15).HasMaxLength(255);
            entity.Property(e => e.UserDefine16).HasMaxLength(255);
            entity.Property(e => e.UserDefine17).HasMaxLength(255);
            entity.Property(e => e.UserDefine18).HasMaxLength(255);
            entity.Property(e => e.UserDefine19).HasMaxLength(255);
            entity.Property(e => e.UserDefine20).HasMaxLength(255);
            entity.Property(e => e.UserDefine21).HasMaxLength(255);
            entity.Property(e => e.UserDefine22).HasMaxLength(255);
            entity.Property(e => e.UserDefine23).HasMaxLength(255);
            entity.Property(e => e.UserDefine24).HasMaxLength(255);
            entity.Property(e => e.UserDefine25).HasMaxLength(255);
            entity.Property(e => e.UserDefine26).HasMaxLength(255);
            entity.Property(e => e.UserDefine27).HasMaxLength(255);
            entity.Property(e => e.UserDefine28).HasMaxLength(255);
            entity.Property(e => e.UserDefine29).HasMaxLength(255);
            entity.Property(e => e.UserDefine30).HasMaxLength(255);
            entity.Property(e => e.UserDefine31).HasMaxLength(255);
            entity.Property(e => e.UserDefine32).HasMaxLength(255);
            entity.Property(e => e.UserDefine33).HasMaxLength(255);
            entity.Property(e => e.UserDefine34).HasMaxLength(255);
            entity.Property(e => e.UserDefine35).HasMaxLength(255);
            entity.Property(e => e.UserGroup).HasMaxLength(10);
            entity.Property(e => e.VesselCode).HasMaxLength(50);
            entity.Property(e => e.VesselName).HasMaxLength(50);
            entity.Property(e => e.VoyageNo).HasMaxLength(20);
            entity.Property(e => e.WarehouseChargeTemplateName).HasMaxLength(50);
            entity.Property(e => e.WorkStation).HasMaxLength(50);
            entity.Property(e => e.YardAddress1).HasMaxLength(45);
            entity.Property(e => e.YardAddress2).HasMaxLength(45);
            entity.Property(e => e.YardAddress3).HasMaxLength(45);
            entity.Property(e => e.YardAddress4).HasMaxLength(45);
            entity.Property(e => e.YardCode).HasMaxLength(10);
            entity.Property(e => e.YardName).HasMaxLength(80);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
