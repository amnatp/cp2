using cp_data.Data;
using cp_data.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace cp_data.Repositories;

public interface IShipmentRepository
{
    Task<IEnumerable<ShipmentDto>> GetShipmentsAsync(
        string customerCode, int page = 1, int pageSize = 200, CancellationToken ct = default);
}

public class ShipmentRepository(OneDatabaseContext db) : IShipmentRepository
{
    private static readonly DateTime CutoffDate = new(2024, 1, 1);

    public async Task<IEnumerable<ShipmentDto>> GetShipmentsAsync(
        string customerCode, int page = 1, int pageSize = 200, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new ArgumentException("Customer code is required.", nameof(customerCode));

        if (page < 1)     page = 1;
        if (pageSize < 1) pageSize = 200;
        if (pageSize > 5000) pageSize = 5000;

        var codes = customerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (codes.Length == 0)
            return Enumerable.Empty<ShipmentDto>();

        var airExport = (await db.VAirExportAwbs
            .Where(a => a.CreateDateTime >= CutoffDate
                     && new[] { "AE", "PAE", "JAE", "KAE" }.Contains(a.JobType)
                     && a.ShipmentType != "M"
                     && a.StatusCode != "DEL"
                     && codes.Contains(a.CustomerCode))
            .OrderByDescending(a => a.CreateDateTime)
            .ToListAsync(ct))
            .Select(a => MapAirExport(a))
            .ToList();

        var airImport = (await db.VAirImportAwbs
            .Where(a => a.CreateDateTime >= CutoffDate
                     && new[] { "AI", "PAI", "JAI", "KAI" }.Contains(a.JobType)
                     && a.StatusCode != "DEL"
                     && a.ShipmentType != "M"
                     && codes.Contains(a.CustomerCode))
            .OrderByDescending(a => a.CreateDateTime)
            .ToListAsync(ct))
            .Select(a => MapAirImport(a))
            .ToList();

        // SysFreightCode → CarrierCode (SCAC) lookup used for Sinay sealine param
        var carrierMap = await db.CarrierCodeMappings
            .ToDictionaryAsync(m => m.SysFreightCode.Trim(), m => m.CarrierCode.Trim(), StringComparer.OrdinalIgnoreCase, ct);

        var seaExport = (await db.VSeaExportBillofLaddings
            .Where(b => b.CreateDateTime >= CutoffDate
                     && new[] { "SE", "PSE", "JSE", "KSE", "GP", "LC", "FC" }.Contains(b.JobType)
                     && b.ShipmentType != "M"
                     && b.StatusCode != "DEL"
                     && codes.Contains(b.CustomerCode))
            .OrderByDescending(b => b.CreateDateTime)
            .ToListAsync(ct))
            .Select(b => MapSeaExport(b, carrierMap))
            .ToList();

        var seaImport = (await db.VSeaImportBillofLaddings
            .Where(b => b.CreateDateTime >= CutoffDate
                     && new[] { "SI", "PSI", "JSI", "KSI", "GI", "IL", "IF" }.Contains(b.JobType)
                     && b.ShipmentType != "M"
                     && b.StatusCode != "DEL"
                     && codes.Contains(b.CustomerCode))
            .OrderByDescending(b => b.CreateDateTime)
            .ToListAsync(ct))
            .Select(b => MapSeaImport(b, carrierMap))
            .ToList();

        var crossBorder = (await db.VJobs
            .Where(j => j.CreateDateTime >= CutoffDate
                     && new[] { "DE", "DI" }.Contains(j.JobType)
                     && j.StatusCode != "DEL"
                     && codes.Contains(j.CustomerCode))
            .OrderByDescending(j => j.CreateDateTime)
            .ToListAsync(ct))
            .Select(j => MapCrossBorder(j))
            .ToList();

        var transport = (await db.VJobs
            .Where(j => j.CreateDateTime >= CutoffDate
                     && new[] { "TE", "TI" }.Contains(j.JobType)
                     && j.StatusCode != "DEL"
                     && codes.Contains(j.CustomerCode))
            .OrderByDescending(j => j.CreateDateTime)
            .ToListAsync(ct))
            .Select(j => MapTransport(j))
            .ToList();

        var customs = (await db.VJobs
            .Where(j => j.CreateDateTime >= CutoffDate
                     && new[] { "IC", "EC", "CE", "CI" }.Contains(j.JobType)
                     && j.StatusCode != "DEL"
                     && codes.Contains(j.CustomerCode))
            .OrderByDescending(j => j.CreateDateTime)
            .ToListAsync(ct))
            .Select(j => MapCustoms(j))
            .ToList();

        return airExport
            .Concat(airImport)
            .Concat(seaExport)
            .Concat(seaImport)
            .Concat(crossBorder)
            .Concat(transport)
            .Concat(customs)
            .OrderByDescending(r => r.CreatedDateTime)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);
    }

    // ── Mapping ─────────────────────────────────────────────────────────────

    private static ShipmentDto MapAirExport(Models.VAirExportAwb a) => new()
    {
        Id               = a.JobNo ?? a.AwbNo ?? string.Empty,
        AwbBlNo          = a.AwbNo,
        MawbNo           = a.MawbNo,
        Service          = "AIR",
        ImportOrExport   = "Export",
        JobType          = a.JobType ?? string.Empty,
        Status           = MapStatus(a.StatusCode, a.CustomsClearDate),
        Origin           = a.AirportDeptName ?? a.AirportDeptCode ?? string.Empty,
        Destination      = a.AirportDestName ?? a.AirportDestCode ?? string.Empty,
        Eta              = (a.EtaDate4 ?? a.EtaDate3 ?? a.EtaDate2 ?? a.EtaDate1)?.ToString("yyyy-MM-dd"),
        Etd              = a.FirstFlightDate?.ToString("yyyy-MM-dd"),
        CreatedDateTime  = a.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs             = BuildAirRefs(a.AwbNo, a.MawbNo, a.BookingNo),
        CustomsStatus    = MapCustomsStatus(a.StatusCode, a.CustomsClearDate),
        CustomerRef      = a.CustomerRefNo,
        ShipperName      = a.ShipperName,
        ConsigneeName    = a.ConsigneeName,
        Commodity        = a.CommodityDescription,
        PickupDate       = a.PickupDate?.ToString("o"),
        CustomsClearDate = a.CustomsClearDate?.ToString("o"),
        Atd              = a.Atd?.ToString("o"),
        Ata              = a.Ata?.ToString("o"),
        ReleaseDoDate    = a.ReleaseDoDate?.ToString("o"),
        ImportCustomsDate = a.ImportCustomsDate?.ToString("o"),
        DeliveredDate    = a.DeliveredDate?.ToString("o"),
    };

    private static ShipmentDto MapAirImport(Models.VAirImportAwb a) => new()
    {
        Id                = a.JobNo ?? a.AwbNo ?? string.Empty,
        AwbBlNo           = a.AwbNo,
        MawbNo            = a.MawbNo,
        Service           = "AIR",
        ImportOrExport    = "Import",
        Status            = MapStatus(a.StatusCode, a.CustomsClearDate),
        JobType           = a.JobType ?? string.Empty,
        Origin            = a.OriginName ?? a.OriginCode ?? string.Empty,
        Destination       = a.DestName ?? a.DestCode ?? string.Empty,
        Eta               = (a.EtaDate3 ?? a.EtaDate2 ?? a.EtaDate1)?.ToString("yyyy-MM-dd"),
        Etd               = a.EtdDate1?.ToString("yyyy-MM-dd"),
        CreatedDateTime   = a.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs              = BuildAirRefs(a.AwbNo, a.MawbNo, a.ExportBookingNo),
        CustomsStatus     = MapCustomsStatus(a.StatusCode, a.CustomsClearDate),
        CustomerRef       = a.CustomerRefNo,
        ShipperName       = a.ShipperName,
        ConsigneeName     = a.ConsigneeName,
        Commodity         = a.CommodityDescription,
        // For import: CustomsClearDate is the import customs date
        Atd               = a.Atd?.ToString("o"),
        Ata               = a.Ata?.ToString("o"),
        ReleaseDoDate     = a.ReleaseDoDate?.ToString("o"),
        ImportCustomsDate = a.CustomsClearDate?.ToString("o"),
        DeliveredDate     = a.DeliveredDate?.ToString("o"),
    };

    private static ShipmentDto MapSeaExport(Models.VSeaExportBillofLadding b, Dictionary<string, string> carrierMap) => new()
    {
        Id             = b.JobNo ?? b.BlNo ?? string.Empty,
        AwbBlNo        = b.BlNo,
        Service        = "SEA",
        ImportOrExport = "Export",
        JobType        = b.JobType ?? string.Empty,
        Status         = MapStatus(b.StatusCode, b.CustomsClearDate),
        Origin         = b.OriginName ?? b.OriginCode ?? string.Empty,
        Destination    = b.DestName ?? b.DestCode ?? string.Empty,
        Eta             = b.EtaDate?.ToString("yyyy-MM-dd"),
        Etd             = b.EtdDate?.ToString("yyyy-MM-dd"),
        CreatedDateTime = b.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs            = BuildSeaRefs(b.BlNo, null, b.BookingNo),
        CustomsStatus   = MapCustomsStatus(b.StatusCode, b.CustomsClearDate),
        CustomerRef     = b.CustomerRefNo,
        ShipperName     = b.ShipperName,
        ConsigneeName   = b.ConsigneeName,
        Commodity       = b.CommodityDescription,
        TotalContainers = (b.NoOf20ftContainer ?? 0) + (b.NoOf40ftContainer ?? 0) + (b.NoOf45ftContainer ?? 0),
        Sealine         = ResolveCarrierCode(b.ShippinglineCode, carrierMap),
        OblNo           = b.Oblno,
    };

    private static ShipmentDto MapSeaImport(Models.VSeaImportBillofLadding b, Dictionary<string, string> carrierMap) => new()
    {
        Id             = b.JobNo ?? b.BlNo ?? string.Empty,
        AwbBlNo        = b.BlNo,
        Service        = "SEA",
        ImportOrExport = "Import",
        JobType        = b.JobType ?? string.Empty,
        Status         = MapStatus(b.StatusCode, b.CustomsClearDate),
        Origin         = b.OriginName ?? b.OriginCode ?? string.Empty,
        Destination    = b.DestName ?? b.DestCode ?? string.Empty,
        Eta             = b.EtaDate?.ToString("yyyy-MM-dd"),
        Etd             = b.EtdDate?.ToString("yyyy-MM-dd"),
        CreatedDateTime = b.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs            = BuildSeaRefs(b.BlNo, b.HblNo, b.BookingNo),
        CustomsStatus   = MapCustomsStatus(b.StatusCode, b.CustomsClearDate),
        CustomerRef     = b.CustomerRefNo,
        ShipperName     = b.ShipperName,
        ConsigneeName   = b.ConsigneeName,
        Commodity       = b.CommodityDescription,
        TotalContainers = (b.NoOf20ftContainer ?? 0) + (b.NoOf40ftContainer ?? 0) + (b.NoOf45ftContainer ?? 0),
        Sealine         = ResolveCarrierCode(b.ShippinglineCode, carrierMap),
        OblNo           = b.OblNo,
    };

    private static ShipmentDto MapCrossBorder(Models.VJob j) => new()
    {
        Id             = j.JobNo,
        AwbBlNo        = j.AwbBlNo,
        Service        = "CROSS_BORDER",
        ImportOrExport = j.JobType == "DE" ? "Export" : "Import",
        JobType        = j.JobType ?? string.Empty,
        Status         = MapStatus(j.StatusCode, null),
        Origin         = j.OriginName ?? j.OriginCode ?? string.Empty,
        Destination    = j.DestName ?? j.DestCode ?? string.Empty,
        Eta             = j.Eta?.ToString("yyyy-MM-dd"),
        Etd             = j.Etd?.ToString("yyyy-MM-dd"),
        CreatedDateTime = j.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs            = BuildCrossBorderRefs(j.AwbBlNo, j.HawbHblNo, j.CustomerRefNo),
        CustomsStatus  = "N/A",
        CustomerRef    = j.CustomerRefNo,
        ShipperName    = j.ShipperName,
        ConsigneeName  = j.ConsigneeName,
        Commodity      = j.CommodityDescription,
    };

    private static ShipmentDto MapTransport(Models.VJob j) => new()
    {
        Id             = j.JobNo,
        AwbBlNo        = j.AwbBlNo,
        Service        = "INLAND",
        ImportOrExport = j.JobType == "TE" ? "Export" : "Import",
        JobType        = j.JobType ?? string.Empty,
        Status         = MapStatus(j.StatusCode, null),
        Origin         = j.OriginName ?? j.OriginCode ?? string.Empty,
        Destination    = j.DestName ?? j.DestCode ?? string.Empty,
        Eta             = j.Eta?.ToString("yyyy-MM-dd"),
        Etd             = j.Etd?.ToString("yyyy-MM-dd"),
        CreatedDateTime = j.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs            = BuildCrossBorderRefs(j.AwbBlNo, j.HawbHblNo, j.CustomerRefNo),
        CustomsStatus  = "N/A",
        CustomerRef    = j.CustomerRefNo,
        ShipperName    = j.ShipperName,
        ConsigneeName  = j.ConsigneeName,
        Commodity      = j.CommodityDescription,
    };

    private static ShipmentDto MapCustoms(Models.VJob j) => new()
    {
        Id             = j.JobNo,
        AwbBlNo        = j.AwbBlNo,
        Service        = "CUSTOMS",
        ImportOrExport = j.JobType is "IC" or "CI" ? "Import" : "Export",
        JobType        = j.JobType ?? string.Empty,
        Status         = "In Customs",
        Origin         = j.OriginName ?? j.OriginCode ?? string.Empty,
        Destination    = j.DestName ?? j.DestCode ?? string.Empty,
        Eta             = j.Eta?.ToString("yyyy-MM-dd"),
        Etd             = j.Etd?.ToString("yyyy-MM-dd"),
        CreatedDateTime = j.CreateDateTime.ToString("yyyy-MM-dd"),
        Refs            = BuildCrossBorderRefs(j.AwbBlNo, j.HawbHblNo, j.CustomerRefNo),
        CustomsStatus  = "Pending Docs",
        CustomerRef    = j.CustomerRefNo,
        ShipperName    = j.ShipperName,
        ConsigneeName  = j.ConsigneeName,
        Commodity      = j.CommodityDescription,
    };

    /// <summary>
    /// Translates the internal SysFreightCode (e.g. "HMM") to the standard SCAC carrier code
    /// expected by Sinay (e.g. "HDMU"). Falls back to the raw value when not found.
    /// </summary>
    private static string? ResolveCarrierCode(string? sysFreightCode, Dictionary<string, string> carrierMap)
    {
        if (string.IsNullOrWhiteSpace(sysFreightCode)) return null;
        return carrierMap.TryGetValue(sysFreightCode.Trim(), out var code) ? code : sysFreightCode.Trim();
    }

    private static List<string> BuildAirRefs(string? awb, string? mawb, string? booking)
    {
        var refs = new List<string>();
        if (!string.IsNullOrWhiteSpace(awb))     refs.Add($"AWB {awb}");
        if (!string.IsNullOrWhiteSpace(mawb))    refs.Add($"MAWB {mawb}");
        if (!string.IsNullOrWhiteSpace(booking)) refs.Add($"Booking {booking}");
        return refs;
    }

    private static List<string> BuildCrossBorderRefs(string? awbBl, string? hawbHbl, string? customerRef)
    {
        var refs = new List<string>();
        if (!string.IsNullOrWhiteSpace(awbBl))     refs.Add($"BL {awbBl}");
        if (!string.IsNullOrWhiteSpace(hawbHbl))   refs.Add($"HBL {hawbHbl}");
        if (!string.IsNullOrWhiteSpace(customerRef)) refs.Add($"Ref {customerRef}");
        return refs;
    }

    private static List<string> BuildSeaRefs(string? bl, string? hbl, string? booking)
    {
        var refs = new List<string>();
        if (!string.IsNullOrWhiteSpace(bl))      refs.Add($"BL {bl}");
        if (!string.IsNullOrWhiteSpace(hbl))     refs.Add($"HBL {hbl}");
        if (!string.IsNullOrWhiteSpace(booking)) refs.Add($"Booking {booking}");
        return refs;
    }

    private static string FormatAirport(string? code, string? name)
    {
        if (string.IsNullOrWhiteSpace(code)) return name ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name)) return code;
        return $"{name} ({code})";
    }

    private static string MapStatus(string? statusCode, DateTime? customsClearDate)
    {
        return statusCode?.ToUpperInvariant() switch
        {
            "DLV" or "DLVD" or "COMP" or "CLS" or "INV" => "Delivered",
            "CUS" or "CUST"           => "In Customs",
            "HLD" or "HOLD"           => "Delayed",
            _                         => customsClearDate.HasValue ? "In Customs" : "In Transit",
        };
    }

    private static string MapCustomsStatus(string? statusCode, DateTime? customsClearDate)
    {
        if (customsClearDate.HasValue) return "Cleared";
        return statusCode?.ToUpperInvariant() switch
        {
            "HLD" or "HOLD" => "Hold",
            "CUS" or "CUST" => "Pending Docs",
            _               => "N/A",
        };
    }
}
