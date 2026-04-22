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
}
