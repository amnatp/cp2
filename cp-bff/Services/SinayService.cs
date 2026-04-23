using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace cp_bff.Services;

public interface ISinayService
{
    Task<SinayApiResponse> GetStatusAsync(
        string shipmentNumber, string sealine, string shipmentType, CancellationToken ct = default);
}

public class SinayService(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache,
    ILogger<SinayService> logger) : ISinayService
{
    // BL number prefix → SCAC lookup (infer carrier when sealine not provided)
    private static readonly Dictionary<string, string> PrefixToScac = new(StringComparer.OrdinalIgnoreCase)
    {
        ["MEDU"] = "MSCU", // MSC
        ["MSCU"] = "MSCU",
        ["MAEU"] = "MAEU", // Maersk
        ["ONEY"] = "ONEY", // ONE
        ["CMDU"] = "CMDU", // CMA CGM
        ["HLCU"] = "HLCU", // Hapag-Lloyd
        ["COSU"] = "COSU", // COSCO
        ["EGLV"] = "EGLV", // Evergreen
        ["YMLU"] = "YMLU", // Yang Ming
        ["OOLU"] = "OOLU", // OOCL
        ["ZIMU"] = "ZIMU", // ZIM
        ["HSDU"] = "HSDU", // Hamburg Süd
    };

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    public async Task<SinayApiResponse> GetStatusAsync(
        string shipmentNumber, string sealine, string shipmentType, CancellationToken ct = default)
    {
        shipmentNumber = shipmentNumber.Trim();
        shipmentType   = shipmentType.Trim().ToUpperInvariant();
        sealine        = sealine.Trim();

        // Infer sealine from BL prefix when not supplied
        if (string.IsNullOrWhiteSpace(sealine))
        {
            var letters = new string(shipmentNumber.Where(char.IsLetter).Take(4).ToArray());
            if (letters.Length == 4 && PrefixToScac.TryGetValue(letters, out var inferred))
            {
                sealine = inferred;
                logger.LogInformation("Inferred sealine {Sealine} from {ShipmentNumber}", sealine, shipmentNumber);
            }
        }

        if (string.IsNullOrWhiteSpace(sealine))
            throw new ArgumentException("sealine is required and could not be inferred.");

        var cacheKey = $"sinay:{shipmentType}:{sealine.ToUpperInvariant()}:{shipmentNumber.ToUpperInvariant()}";
        if (cache.TryGetValue<SinayApiResponse>(cacheKey, out var cached) && cached is not null)
            return cached;

        var client = httpClientFactory.CreateClient("SinayApi");
        var url    = $"shipment?shipmentNumber={Uri.EscapeDataString(shipmentNumber)}" +
                     $"&sealine={Uri.EscapeDataString(sealine)}" +
                     $"&shipmentType={Uri.EscapeDataString(shipmentType)}" +
                     $"&route=false&ais=false";

        logger.LogDebug("Sinay GET {BaseAddress}{Url}", client.BaseAddress, url);

        using var response = await client.GetAsync(url, ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogWarning("Sinay {Status} for {Num}: {Body}", (int)response.StatusCode, shipmentNumber, body);
            response.EnsureSuccessStatusCode();
        }

        var json = await response.Content.ReadAsStringAsync(ct);
        var model = Deserialize(json, shipmentNumber);

        cache.Set(cacheKey, model, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(8),
        });

        return model;
    }

    private SinayApiResponse Deserialize(string json, string shipmentNumber)
    {
        try
        {
            SinayApiResponse? model = null;
            using (var doc = JsonDocument.Parse(json))
            {
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data))
                    model = JsonSerializer.Deserialize<SinayApiResponse>(data.GetRawText(), JsonOpts);
            }
            model ??= JsonSerializer.Deserialize<SinayApiResponse>(json, JsonOpts);
            return model ?? new SinayApiResponse();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to deserialize Sinay response for {Num}", shipmentNumber);
            return new SinayApiResponse();
        }
    }
}

// ── Raw API response models (match Sinay JSON exactly) ───────────────────────

public class SinayApiResponse
{
    [JsonPropertyName("metadata")]
    public SinayMetadata? Metadata { get; set; }

    [JsonPropertyName("route")]
    public SinayRoute? Route { get; set; }

    [JsonPropertyName("vessels")]
    public List<SinayVessel>? Vessels { get; set; }

    [JsonPropertyName("containers")]
    public List<SinayContainer>? Containers { get; set; }
}

public class SinayMetadata
{
    [JsonPropertyName("shipmentNumber")]
    public string? ShipmentNumber { get; set; }

    [JsonPropertyName("sealine")]
    public string? Sealine { get; set; }

    [JsonPropertyName("sealineName")]
    public string? SealineName { get; set; }

    [JsonPropertyName("shippingStatus")]
    public string? ShippingStatus { get; set; }

    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; set; }
}

public class SinayRoute
{
    [JsonPropertyName("prepol")]
    public SinayRoutePoint? Prepol { get; set; }

    [JsonPropertyName("pol")]
    public SinayRoutePoint? Pol { get; set; }

    [JsonPropertyName("pod")]
    public SinayRoutePoint? Pod { get; set; }

    [JsonPropertyName("postpod")]
    public SinayRoutePoint? Postpod { get; set; }
}

public class SinayRoutePoint
{
    [JsonPropertyName("location")]
    public SinayLocation? Location { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("actual")]
    public bool Actual { get; set; }

    [JsonPropertyName("predictiveEta")]
    public string? PredictiveEta { get; set; }
}

public class SinayLocation
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("country")]
    public string? Country { get; set; }

    [JsonPropertyName("countryCode")]
    public string? CountryCode { get; set; }

    [JsonPropertyName("locode")]
    public string? Locode { get; set; }
}

public class SinayVessel
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("imo")]
    public long? Imo { get; set; }

    [JsonPropertyName("callSign")]
    public string? CallSign { get; set; }

    [JsonPropertyName("mmsi")]
    public long? Mmsi { get; set; }

    [JsonPropertyName("flag")]
    public string? Flag { get; set; }
}

public class SinayContainer
{
    /// <summary>Container number — field is "number" in Sinay response.</summary>
    [JsonPropertyName("number")]
    public string? Number { get; set; }

    [JsonPropertyName("isoCode")]
    public string? IsoCode { get; set; }

    [JsonPropertyName("sizeType")]
    public string? SizeType { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("events")]
    public List<SinayContainerEvent>? Events { get; set; }
}

public class SinayContainerEvent
{
    [JsonPropertyName("location")]
    public SinayLocation? Location { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("eventType")]
    public string? EventType { get; set; }

    [JsonPropertyName("eventCode")]
    public string? EventCode { get; set; }

    [JsonPropertyName("status")]
    public string? Status { get; set; }

    [JsonPropertyName("date")]
    public string? Date { get; set; }

    [JsonPropertyName("isActual")]
    public bool IsActual { get; set; }

    [JsonPropertyName("vessel")]
    public SinayEventVessel? Vessel { get; set; }

    [JsonPropertyName("voyage")]
    public string? Voyage { get; set; }
}

public class SinayEventVessel
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("imo")]
    public long? Imo { get; set; }
}

// ── Frontend-stable DTO (what /api/shipments/sea-track returns) ───────────────

public class SeaTrackDto
{
    public string? Status { get; set; }
    public string? Eta { get; set; }
    public string? Atd { get; set; }
    public string? Ata { get; set; }
    /// <summary>Gate-out date from route.postpod (container exited terminal).</summary>
    public string? GateOutDate { get; set; }
    /// <summary>Final delivery date — postpod actual date or last container event.</summary>
    public string? DeliveredDate { get; set; }
    public SeaTrackVesselDto? Vessel { get; set; }
    public List<SeaTrackContainerDto> Containers { get; set; } = [];
}

public class SeaTrackVesselDto
{
    public string? Name { get; set; }
    public string? Voyage { get; set; }
}

public class SeaTrackContainerDto
{
    public string? ContainerNumber { get; set; }
    public string? Status { get; set; }
    public List<SeaTrackEventDto> Events { get; set; } = [];
}

public class SeaTrackEventDto
{
    public string? EventType { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? Date { get; set; }
    public string? Vessel { get; set; }
    public string? Voyage { get; set; }
}
