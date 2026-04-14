using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using cp_data.Models;

namespace cp_data.Data;

public partial class IamContext : DbContext
{
    public IamContext()
    {
    }

    public IamContext(DbContextOptions<IamContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CarAttachment> CarAttachments { get; set; }

    public virtual DbSet<CarFishbone> CarFishbones { get; set; }

    public virtual DbSet<CarMain> CarMains { get; set; }

    public virtual DbSet<CarStatusHistory> CarStatusHistories { get; set; }

    public virtual DbSet<CarTimeline> CarTimelines { get; set; }

    public virtual DbSet<CustomerUser> CustomerUsers { get; set; }

    public virtual DbSet<DeliveryRider> DeliveryRiders { get; set; }

    public virtual DbSet<DistrictsTh> DistrictsThs { get; set; }

    public virtual DbSet<Event> Events { get; set; }

    public virtual DbSet<HarmonizedSystem> HarmonizedSystems { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectTask> ProjectTasks { get; set; }

    public virtual DbSet<ProvincesTh> ProvincesThs { get; set; }

    public virtual DbSet<RiderLocation> RiderLocations { get; set; }

    public virtual DbSet<RiderTask> RiderTasks { get; set; }

    public virtual DbSet<ScacCarrier> ScacCarriers { get; set; }

    public virtual DbSet<Section> Sections { get; set; }

    public virtual DbSet<SubdistrictsTh> SubdistrictsThs { get; set; }

    public virtual DbSet<TrackingBooking> TrackingBookings { get; set; }

    public virtual DbSet<TrackingContainer> TrackingContainers { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VEvent> VEvents { get; set; }

    public virtual DbSet<Wish> Wishes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=wicelogistics.database.windows.net;database=iam;user id=manager;password=a[7WoPAhGYo7GA{");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CarAttachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PK__CAR_Atta__97E4BED754585BCE");

            entity.ToTable("CAR_Attachments");

            entity.Property(e => e.AttachmentId).HasColumnName("Attachment_ID");
            entity.Property(e => e.CarId)
                .HasMaxLength(20)
                .HasColumnName("CAR_ID");
            entity.Property(e => e.FileName)
                .HasMaxLength(255)
                .HasColumnName("File_Name");
            entity.Property(e => e.FilePath)
                .HasMaxLength(500)
                .HasColumnName("File_Path");
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Uploaded_At");
            entity.Property(e => e.UploadedBy)
                .HasMaxLength(100)
                .HasColumnName("Uploaded_By");

            entity.HasOne(d => d.Car).WithMany(p => p.CarAttachments)
                .HasForeignKey(d => d.CarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CAR_Attac__CAR_I__2759D01A");
        });

        modelBuilder.Entity<CarFishbone>(entity =>
        {
            entity.HasKey(e => e.FishboneId).HasName("PK__CAR_Fish__F92FA386EEC7F680");

            entity.ToTable("CAR_Fishbone");

            entity.Property(e => e.FishboneId).HasColumnName("Fishbone_ID");
            entity.Property(e => e.CarId)
                .HasMaxLength(20)
                .HasColumnName("CAR_ID");
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_At");
            entity.Property(e => e.MainCause)
                .HasMaxLength(255)
                .HasColumnName("Main_Cause");
            entity.Property(e => e.RootCauseType)
                .HasMaxLength(100)
                .HasColumnName("Root_Cause_Type");
            entity.Property(e => e.SubCause1)
                .HasMaxLength(255)
                .HasColumnName("Sub_Cause_1");
            entity.Property(e => e.SubCause2)
                .HasMaxLength(255)
                .HasColumnName("Sub_Cause_2");

            entity.HasOne(d => d.Car).WithMany(p => p.CarFishbones)
                .HasForeignKey(d => d.CarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CAR_Fishb__CAR_I__23893F36");
        });

        modelBuilder.Entity<CarMain>(entity =>
        {
            entity.HasKey(e => e.CarId).HasName("PK__CAR_Main__7D16AF24F40E51DF");

            entity.ToTable("CAR_Main");

            entity.Property(e => e.CarId)
                .HasMaxLength(20)
                .HasColumnName("CAR_ID");
            entity.Property(e => e.ClosingDate).HasColumnName("Closing_Date");
            entity.Property(e => e.Cost).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_At");
            entity.Property(e => e.DateIssued).HasColumnName("Date_Issued");
            entity.Property(e => e.IssuerDepartment)
                .HasMaxLength(100)
                .HasColumnName("Issuer_Department");
            entity.Property(e => e.IssuerEmail)
                .HasMaxLength(255)
                .HasColumnName("Issuer_Email");
            entity.Property(e => e.JobNo)
                .HasMaxLength(50)
                .HasColumnName("Job_No");
            entity.Property(e => e.ProblemDescription).HasColumnName("Problem_Description");
            entity.Property(e => e.ReceiverDepartment)
                .HasMaxLength(100)
                .HasColumnName("Receiver_Department");
            entity.Property(e => e.ReceiverEmail)
                .HasMaxLength(255)
                .HasColumnName("Receiver_Email");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Open");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Updated_At");
        });

        modelBuilder.Entity<CarStatusHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__CAR_Stat__A6BABA37CC6BCD72");

            entity.ToTable("CAR_Status_History");

            entity.Property(e => e.HistoryId).HasColumnName("History_ID");
            entity.Property(e => e.CarId)
                .HasMaxLength(20)
                .HasColumnName("CAR_ID");
            entity.Property(e => e.ChangedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Changed_At");
            entity.Property(e => e.ChangedBy)
                .HasMaxLength(100)
                .HasColumnName("Changed_By");
            entity.Property(e => e.Status).HasMaxLength(50);

            entity.HasOne(d => d.Car).WithMany(p => p.CarStatusHistories)
                .HasForeignKey(d => d.CarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CAR_Statu__CAR_I__2B2A60FE");
        });

        modelBuilder.Entity<CarTimeline>(entity =>
        {
            entity.HasKey(e => e.TimelineId).HasName("PK__CAR_Time__FAA5CFD42C5E05BE");

            entity.ToTable("CAR_Timeline");

            entity.Property(e => e.TimelineId).HasColumnName("Timeline_ID");
            entity.Property(e => e.ActionBy)
                .HasMaxLength(100)
                .HasColumnName("Action_By");
            entity.Property(e => e.CarId)
                .HasMaxLength(20)
                .HasColumnName("CAR_ID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("Created_At");
            entity.Property(e => e.EventDate).HasColumnName("Event_Date");
            entity.Property(e => e.EventTime).HasColumnName("Event_Time");

            entity.HasOne(d => d.Car).WithMany(p => p.CarTimelines)
                .HasForeignKey(d => d.CarId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__CAR_Timel__CAR_I__1FB8AE52");
        });

        modelBuilder.Entity<CustomerUser>(entity =>
        {
            entity.HasIndex(e => e.Id, "Index_CustomerUsers_1");

            entity.Property(e => e.Id).HasMaxLength(100);
            entity.Property(e => e.CustomerCode).HasMaxLength(250);
        });

        modelBuilder.Entity<DeliveryRider>(entity =>
        {
            entity.HasKey(e => e.RiderId).HasName("PK__delivery__7D726C006D10B2B4");

            entity.ToTable("deliveryRiders");

            entity.HasIndex(e => e.Email, "UQ__delivery__A9D1053492A5FBC7").IsUnique();

            entity.Property(e => e.RiderId).HasColumnName("RiderID");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CurrentLatitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.CurrentLongitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.PhoneNumber).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("ACTIVE");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<DistrictsTh>(entity =>
        {
            entity.HasKey(e => e.DistrictCode).HasName("PK__district__B215AD10E116AD41");

            entity.ToTable("districts_th");

            entity.Property(e => e.DistrictCode)
                .ValueGeneratedNever()
                .HasColumnName("districtCode");
            entity.Property(e => e.DistrictNameEn)
                .HasMaxLength(255)
                .HasColumnName("districtNameEn");
            entity.Property(e => e.DistrictNameTh)
                .HasMaxLength(255)
                .HasColumnName("districtNameTh");
            entity.Property(e => e.PostalCode).HasColumnName("postalCode");
            entity.Property(e => e.ProvinceCode).HasColumnName("provinceCode");

            entity.HasOne(d => d.ProvinceCodeNavigation).WithMany(p => p.DistrictsThs)
                .HasForeignKey(d => d.ProvinceCode)
                .HasConstraintName("FK__districts__provi__0B91BA14");
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.ToTable("Event");

            entity.Property(e => e.EventType).HasMaxLength(100);
            entity.Property(e => e.InsertedDate)
                .HasDefaultValueSql("(getutcdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedDate).HasColumnType("datetime");
            entity.Property(e => e.User).HasMaxLength(200);
        });

        modelBuilder.Entity<HarmonizedSystem>(entity =>
        {
            entity.HasKey(e => e.Hscode).HasName("PK__Harmoniz__5A7D1515AC01D2DF");

            entity.ToTable("harmonizedSystem");

            entity.Property(e => e.Hscode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("hscode");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Level).HasColumnName("level");
            entity.Property(e => e.Parent)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("parent");
            entity.Property(e => e.Section)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("section");

            entity.HasOne(d => d.SectionNavigation).WithMany(p => p.HarmonizedSystems)
                .HasForeignKey(d => d.Section)
                .HasConstraintName("FK__Harmonize__secti__1DB06A4F");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Projects__3214EC2728EC7485");

            entity.Property(e => e.Id)
                .HasMaxLength(50)
                .HasColumnName("ID");
            entity.Property(e => e.CreateDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Department).HasMaxLength(255);
            entity.Property(e => e.ProjectManagerEmail).HasMaxLength(255);
            entity.Property(e => e.ProjectName).HasMaxLength(255);
        });

        modelBuilder.Entity<ProjectTask>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Departments).HasMaxLength(255);
            entity.Property(e => e.Project).HasMaxLength(255);
            entity.Property(e => e.ResponsibleEmail).HasMaxLength(255);
            entity.Property(e => e.Task).HasMaxLength(255);
        });

        modelBuilder.Entity<ProvincesTh>(entity =>
        {
            entity.HasKey(e => e.ProvinceCode).HasName("PK__province__ACC2E214ACDB6A53");

            entity.ToTable("provinces_th");

            entity.Property(e => e.ProvinceCode)
                .ValueGeneratedNever()
                .HasColumnName("provinceCode");
            entity.Property(e => e.ProvinceNameEn)
                .HasMaxLength(255)
                .HasColumnName("provinceNameEn");
            entity.Property(e => e.ProvinceNameTh)
                .HasMaxLength(255)
                .HasColumnName("provinceNameTh");
        });

        modelBuilder.Entity<RiderLocation>(entity =>
        {
            entity.HasKey(e => e.RiderLocationId).HasName("PK__riderLoc__E7FEA4779EF745EE");

            entity.ToTable("riderLocations");

            entity.Property(e => e.RiderLocationId).HasColumnName("RiderLocationID");
            entity.Property(e => e.AddressLine1).HasMaxLength(255);
            entity.Property(e => e.AddressLine2).HasMaxLength(255);
            entity.Property(e => e.ContactPerson).HasMaxLength(100);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Distance).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.District).HasMaxLength(100);
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_riderLocations_IsActive");
            entity.Property(e => e.IsRemote).HasDefaultValue(false, "DF_riderLocations_IsRemote");
            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PostalCode).HasMaxLength(20);
            entity.Property(e => e.Province).HasMaxLength(100);
            entity.Property(e => e.RiderLocationName).HasMaxLength(100);
            entity.Property(e => e.Subdistrict).HasMaxLength(100);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<RiderTask>(entity =>
        {
            entity.HasKey(e => e.TaskId).HasName("PK__RiderTas__7C6949D1DECE1042");

            entity.ToTable("riderTasks");

            entity.HasIndex(e => e.JobId, "UQ__RiderTas__056690E3FDAC98AD").IsUnique();

            entity.Property(e => e.TaskId).HasColumnName("TaskID");
            entity.Property(e => e.AssignedDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.AssignedRiderId).HasColumnName("AssignedRiderID");
            entity.Property(e => e.CompletedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.CreatedByUserId).HasColumnName("CreatedByUserID");
            entity.Property(e => e.DeliveryLocationId).HasColumnName("DeliveryLocationID");
            entity.Property(e => e.JobId)
                .HasMaxLength(20)
                .HasColumnName("JobID");
            entity.Property(e => e.PickupLocationId).HasColumnName("PickupLocationID");
            entity.Property(e => e.ShiftPeriod)
                .HasMaxLength(10)
                .HasDefaultValue("MORNING");
            entity.Property(e => e.TaskStatus)
                .HasMaxLength(50)
                .HasDefaultValue("PENDING");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.AssignedRider).WithMany(p => p.RiderTasks)
                .HasForeignKey(d => d.AssignedRiderId)
                .HasConstraintName("FK__RiderTask__Assig__7E57BA87");

            entity.HasOne(d => d.DeliveryLocation).WithMany(p => p.RiderTaskDeliveryLocations)
                .HasForeignKey(d => d.DeliveryLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RiderTask__Deliv__7D63964E");

            entity.HasOne(d => d.PickupLocation).WithMany(p => p.RiderTaskPickupLocations)
                .HasForeignKey(d => d.PickupLocationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__RiderTask__Picku__7C6F7215");
        });

        modelBuilder.Entity<ScacCarrier>(entity =>
        {
            entity.HasKey(e => e.Scaccode).HasName("PK__scac_car__1DB768429CBB2FA7");

            entity.ToTable("scac_carrier");

            entity.Property(e => e.Scaccode)
                .HasMaxLength(20)
                .HasColumnName("SCACCode");
            entity.Property(e => e.CarrierName).HasMaxLength(255);
            entity.Property(e => e.CarrierNameAbbr).HasMaxLength(255);
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.Section1).HasName("PK__Sections__6A2D6D969B0ADBD9");

            entity.ToTable("sections");

            entity.Property(e => e.Section1)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("section");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<SubdistrictsTh>(entity =>
        {
            entity.HasKey(e => e.SubdistrictCode).HasName("PK__subdistr__B211DC115D01AA8B");

            entity.ToTable("subdistricts_th");

            entity.Property(e => e.SubdistrictCode)
                .ValueGeneratedNever()
                .HasColumnName("subdistrictCode");
            entity.Property(e => e.DistrictCode).HasColumnName("districtCode");
            entity.Property(e => e.PostalCode).HasColumnName("postalCode");
            entity.Property(e => e.ProvinceCode).HasColumnName("provinceCode");
            entity.Property(e => e.SubdistrictNameEn)
                .HasMaxLength(255)
                .HasColumnName("subdistrictNameEn");
            entity.Property(e => e.SubdistrictNameTh)
                .HasMaxLength(255)
                .HasColumnName("subdistrictNameTh");

            entity.HasOne(d => d.DistrictCodeNavigation).WithMany(p => p.SubdistrictsThs)
                .HasForeignKey(d => d.DistrictCode)
                .HasConstraintName("FK__subdistri__distr__0E6E26BF");

            entity.HasOne(d => d.ProvinceCodeNavigation).WithMany(p => p.SubdistrictsThs)
                .HasForeignKey(d => d.ProvinceCode)
                .HasConstraintName("FK__subdistri__provi__0F624AF8");
        });

        modelBuilder.Entity<TrackingBooking>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tracking__3213E83FCA0724F0");

            entity.ToTable("tracking_booking");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ata)
                .HasColumnType("datetime")
                .HasColumnName("ATA");
            entity.Property(e => e.Atc)
                .HasColumnType("datetime")
                .HasColumnName("ATC");
            entity.Property(e => e.Atd)
                .HasColumnType("datetime")
                .HasColumnName("ATD");
            entity.Property(e => e.BookingNumber)
                .HasMaxLength(100)
                .HasColumnName("bookingNumber");
            entity.Property(e => e.CarrierScaccode)
                .HasMaxLength(50)
                .HasColumnName("carrierSCACCode");
            entity.Property(e => e.CustomerCode)
                .HasMaxLength(100)
                .HasColumnName("customerCode");
            entity.Property(e => e.CustomerRef)
                .HasMaxLength(100)
                .HasColumnName("customerRef");
            entity.Property(e => e.LastUpdated)
                .HasColumnType("datetime")
                .HasColumnName("lastUpdated");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasColumnName("status");
            entity.Property(e => e.TrackingData).HasColumnName("trackingData");
            entity.Property(e => e.TrackingNote)
                .HasMaxLength(1000)
                .HasColumnName("trackingNote");
        });

        modelBuilder.Entity<TrackingContainer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__tracking__3213E83F810C284A");

            entity.ToTable("tracking_containers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BookingId)
                .HasMaxLength(100)
                .HasColumnName("booking_id");
            entity.Property(e => e.ContainerReference)
                .HasMaxLength(255)
                .HasColumnName("containerReference");
            entity.Property(e => e.ContainerType)
                .HasMaxLength(50)
                .HasColumnName("containerType");
            entity.Property(e => e.EmptyReceivedAtCy)
                .HasColumnType("datetime")
                .HasColumnName("emptyReceivedAtCY");
            entity.Property(e => e.EmptyReceivedAtCyLocation)
                .HasMaxLength(255)
                .HasColumnName("emptyReceivedAtCY_Location");
            entity.Property(e => e.EmptyToShipper)
                .HasColumnType("datetime")
                .HasColumnName("emptyToShipper");
            entity.Property(e => e.EmptyToShipperLocation)
                .HasMaxLength(255)
                .HasColumnName("emptyToShipper_Location");
            entity.Property(e => e.ExportLoadedOnVessel)
                .HasColumnType("datetime")
                .HasColumnName("exportLoadedOnVessel");
            entity.Property(e => e.ExportLoadedOnVesselLocation)
                .HasMaxLength(255)
                .HasColumnName("exportLoadedOnVessel_Location");
            entity.Property(e => e.ExportReceivedAtCy)
                .HasColumnType("datetime")
                .HasColumnName("exportReceivedAtCY");
            entity.Property(e => e.ExportReceivedAtCyLocation)
                .HasMaxLength(255)
                .HasColumnName("exportReceivedAtCY_Location");
            entity.Property(e => e.FirstExportVoyageNumber)
                .HasMaxLength(50)
                .HasColumnName("firstExportVoyageNumber");
            entity.Property(e => e.FirstVesselImonumber)
                .HasMaxLength(50)
                .HasColumnName("firstVesselIMONumber");
            entity.Property(e => e.FirstVesselName)
                .HasMaxLength(255)
                .HasColumnName("firstVesselName");
            entity.Property(e => e.FullTransshipmentLoaded)
                .HasColumnType("datetime")
                .HasColumnName("fullTransshipmentLoaded");
            entity.Property(e => e.FullTransshipmentLoadedLocation)
                .HasMaxLength(255)
                .HasColumnName("fullTransshipmentLoaded_Location");
            entity.Property(e => e.ImportDischargedFromVessel)
                .HasColumnType("datetime")
                .HasColumnName("importDischargedFromVessel");
            entity.Property(e => e.ImportDischargedFromVesselLocation)
                .HasMaxLength(255)
                .HasColumnName("importDischargedFromVessel_Location");
            entity.Property(e => e.ImportToConsignee)
                .HasColumnType("datetime")
                .HasColumnName("importToConsignee");
            entity.Property(e => e.ImportToConsigneeLocation)
                .HasMaxLength(255)
                .HasColumnName("importToConsignee_Location");
            entity.Property(e => e.SecondExportVoyageNumber)
                .HasMaxLength(50)
                .HasColumnName("secondExportVoyageNumber");
            entity.Property(e => e.SecondVesselImonumber)
                .HasMaxLength(50)
                .HasColumnName("secondVesselIMONumber");
            entity.Property(e => e.SecondVesselName)
                .HasMaxLength(255)
                .HasColumnName("secondVesselName");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__user");

            entity.ToTable("user");

            entity.Property(e => e.Id)
                .HasMaxLength(100)
                .HasColumnName("id");
            entity.Property(e => e.AgentCode).HasMaxLength(50);
            entity.Property(e => e.AssignedToBranch).HasColumnName("assigned_to_branch");
            entity.Property(e => e.BusinessCode)
                .HasMaxLength(50)
                .HasColumnName("business_code");
            entity.Property(e => e.CreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.EmailVerifiedAt)
                .HasColumnType("datetime")
                .HasColumnName("email_verified_at");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(false, "DF_user_IsActive")
                .HasColumnName("isActive");
            entity.Property(e => e.IsAdmin).HasColumnName("is_admin");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .HasColumnName("phone");
            entity.Property(e => e.PhoneExtension)
                .HasMaxLength(10)
                .HasColumnName("phone_extension");
            entity.Property(e => e.RememberToken)
                .HasMaxLength(100)
                .HasColumnName("remember_token");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("Visitor", "DF_user_role")
                .HasColumnName("role");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .HasColumnName("username");
        });

        modelBuilder.Entity<VEvent>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_Event");

            entity.Property(e => e.EventId).ValueGeneratedOnAdd();
            entity.Property(e => e.EventType).HasMaxLength(255);
            entity.Property(e => e.InsertedDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceId).HasMaxLength(255);
            entity.Property(e => e.TargetType).HasMaxLength(4000);
        });

        modelBuilder.Entity<Wish>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Wishes__3213E83FBE81F183");

            entity.ToTable("wishes");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
            entity.Property(e => e.WishText)
                .HasMaxLength(100)
                .HasColumnName("wish_text");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
