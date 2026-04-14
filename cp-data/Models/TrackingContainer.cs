using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class TrackingContainer
{
    public int Id { get; set; }

    public string? ContainerReference { get; set; }

    public string? BookingId { get; set; }

    public string? ContainerType { get; set; }

    public DateTime? EmptyToShipper { get; set; }

    public string? EmptyToShipperLocation { get; set; }

    public DateTime? ExportReceivedAtCy { get; set; }

    public string? ExportReceivedAtCyLocation { get; set; }

    public DateTime? ExportLoadedOnVessel { get; set; }

    public string? ExportLoadedOnVesselLocation { get; set; }

    public string? FirstVesselImonumber { get; set; }

    public string? FirstVesselName { get; set; }

    public string? FirstExportVoyageNumber { get; set; }

    public DateTime? FullTransshipmentLoaded { get; set; }

    public string? FullTransshipmentLoadedLocation { get; set; }

    public string? SecondVesselImonumber { get; set; }

    public string? SecondVesselName { get; set; }

    public string? SecondExportVoyageNumber { get; set; }

    public DateTime? ImportDischargedFromVessel { get; set; }

    public string? ImportDischargedFromVesselLocation { get; set; }

    public DateTime? ImportToConsignee { get; set; }

    public string? ImportToConsigneeLocation { get; set; }

    public DateTime? EmptyReceivedAtCy { get; set; }

    public string? EmptyReceivedAtCyLocation { get; set; }
}
