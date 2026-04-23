namespace cp_data.ViewModels;

/// <summary>
/// Flat DTO consumed by the Shipments page in the frontend.
/// </summary>
public class ShipmentDto
{
    /// <summary>Primary display identifier (Job number).</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>AWB number (air) or BL number (sea/cross-border).</summary>
    public string? AwbBlNo { get; set; }

    /// <summary>Master AWB number (air shipments only). Used for 17track lookups.</summary>
    public string? MawbNo { get; set; }

    /// <summary>"AIR" | "SEA"</summary>
    public string Service { get; set; } = string.Empty;

    /// <summary>"Import" | "Export"</summary>
    public string ImportOrExport { get; set; } = string.Empty;

    /// <summary>"In Transit" | "In Customs" | "Delayed" | "Delivered"</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>e.g. "Bangkok (BKK)"</summary>
    public string Origin { get; set; } = string.Empty;

    /// <summary>e.g. "Singapore (SIN)"</summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>ISO date string of ETA (nullable).</summary>
    public string? Eta { get; set; }

    /// <summary>ISO date string of the record creation date (yyyy-MM-dd).</summary>
    public string? CreatedDateTime { get; set; }

    /// <summary>ISO date string of ETD — Estimated Time of Departure (yyyy-MM-dd, nullable).</summary>
    public string? Etd { get; set; }

    // ── Milestone activity dates (air shipments) ────────────────────────────

    /// <summary>Actual pickup date/time.</summary>
    public string? PickupDate { get; set; }

    /// <summary>Export customs clearance date/time.</summary>
    public string? CustomsClearDate { get; set; }

    /// <summary>Actual Time of Departure.</summary>
    public string? Atd { get; set; }

    /// <summary>Actual Time of Arrival.</summary>
    public string? Ata { get; set; }

    /// <summary>Release delivery order date/time.</summary>
    public string? ReleaseDoDate { get; set; }

    /// <summary>Import customs clearance date/time.</summary>
    public string? ImportCustomsDate { get; set; }

    /// <summary>Delivered date/time.</summary>
    public string? DeliveredDate { get; set; }

    /// <summary>Human-readable references shown as pills (AWB, BL, PO, container…).</summary>
    public List<string> Refs { get; set; } = [];

    /// <summary>"N/A" | "Cleared" | "Pending Docs" | "Hold"</summary>
    public string CustomsStatus { get; set; } = "N/A";

    /// <summary>Customer reference number.</summary>
    public string? CustomerRef { get; set; }

    /// <summary>Shipper name.</summary>
    public string? ShipperName { get; set; }

    /// <summary>Consignee name.</summary>
    public string? ConsigneeName { get; set; }

    /// <summary>Commodity description.</summary>
    public string? Commodity { get; set; }

    /// <summary>Raw job type code from the source system (e.g. "AE", "PAE", "AI", "PAI", "SE", "SI", "IC", …).</summary>
    public string JobType { get; set; } = string.Empty;

    /// <summary>Total number of containers (sea shipments only; null for other services).</summary>
    public int? TotalContainers { get; set; }

    /// <summary>Carrier SCAC / sealine code (sea shipments only, e.g. "MAEU", "ONEY").</summary>
    public string? Sealine { get; set; }

    /// <summary>Original BL number (OBL) for ocean tracking (sea shipments only).</summary>
    public string? OblNo { get; set; }
}
