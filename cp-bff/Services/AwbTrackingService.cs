using System.Text.Json.Serialization;
using cp_data.ViewModels;

namespace cp_bff.Services;

public interface IAwbTrackingService
{
    Task<(List<AwbTrackingDto> Results, List<string> Rejected)> GetTrackingInfoAsync(
        List<string> awbNumbers, CancellationToken ct = default);
}

public class AwbTrackingService(IHttpClientFactory httpClientFactory) : IAwbTrackingService
{
    public async Task<(List<AwbTrackingDto> Results, List<string> Rejected)> GetTrackingInfoAsync(
        List<string> awbNumbers, CancellationToken ct = default)
    {
        var client = httpClientFactory.CreateClient("TrackInfoClient");

        // 17track expects the AWB in "NNN-XXXXXXXX" format (dash after prefix digits).
        // Only insert the dash if it is not already present.
        var body = awbNumbers
            .Select(awb => new { number = awb.Contains('-') ? awb : awb.Insert(3, "-") })
            .ToArray();

        var response = await client.PostAsJsonAsync("", body, ct);
        response.EnsureSuccessStatusCode();

        var root = await response.Content.ReadFromJsonAsync<TrackRoot>(ct)
            ?? throw new InvalidOperationException("Empty response from 17track API.");

        var rejected = root.Data?.Rejected?
            .Select(r => r.Number ?? string.Empty)
            .Where(n => !string.IsNullOrEmpty(n))
            .ToList() ?? [];

        var results = root.Data?.Accepted?
            .Select(MapToDto)
            .ToList() ?? [];

        return (results, rejected);
    }

    // ── Mapping ───────────────────────────────────────────────────────────────

    private static AwbTrackingDto MapToDto(TrackAccepted item)
    {
        var shipment = item.TrackInfo?.Shipment;

        var events = shipment?.AwbTrackingInfos?
            .Where(e => !string.IsNullOrEmpty(e.Description))
            .Select(e => new AwbTrackingEventDto
            {
                Date        = e.Date,
                Location    = e.Station,
                Description = string.IsNullOrEmpty(e.StatusCode)
                    ? e.Description
                    : $"[{e.StatusCode}] {e.Description}",
                CountryCode = null,
            })
            .OrderByDescending(e => e.Date)
            .ToList() ?? [];

        var latest = events.FirstOrDefault();

        return new AwbTrackingDto
        {
            Number          = item.Number ?? string.Empty,
            LatestStatus    = shipment?.LatestStatus?.Status ?? latest?.Description,
            LatestLocation  = latest?.Location,
            LatestEventDate = latest?.Date,
            Events          = events,
        };
    }

    // ── 17track AWB API v2 response models ────────────────────────────────────

    private sealed class TrackRoot
    {
        [JsonPropertyName("data")]
        public TrackData? Data { get; set; }
    }

    private sealed class TrackData
    {
        [JsonPropertyName("accepted")]
        public List<TrackAccepted>? Accepted { get; set; }

        [JsonPropertyName("rejected")]
        public List<TrackRejected>? Rejected { get; set; }
    }

    private sealed class TrackAccepted
    {
        [JsonPropertyName("number")]
        public string? Number { get; set; }

        [JsonPropertyName("track_info")]
        public AwbTrackInfo? TrackInfo { get; set; }
    }

    private sealed class TrackRejected
    {
        [JsonPropertyName("number")]
        public string? Number { get; set; }
    }

    private sealed class AwbTrackInfo
    {
        [JsonPropertyName("shipment")]
        public AwbShipment? Shipment { get; set; }
    }

    private sealed class AwbShipment
    {
        [JsonPropertyName("latest_status")]
        public AwbLatestStatus? LatestStatus { get; set; }

        [JsonPropertyName("awb_tracking_infos")]
        public List<AwbTrackingInfo>? AwbTrackingInfos { get; set; }
    }

    private sealed class AwbLatestStatus
    {
        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }

    private sealed class AwbTrackingInfo
    {
        [JsonPropertyName("flight_no")]
        public string? FlightNo { get; set; }

        [JsonPropertyName("status_code")]
        public string? StatusCode { get; set; }

        [JsonPropertyName("description")]
        public string? Description { get; set; }

        [JsonPropertyName("date")]
        public DateTime? Date { get; set; }

        [JsonPropertyName("station")]
        public string? Station { get; set; }

        [JsonPropertyName("pieces")]
        public int? Pieces { get; set; }

        [JsonPropertyName("weight")]
        public string? Weight { get; set; }

        [JsonPropertyName("weight_unit")]
        public string? WeightUnit { get; set; }
    }
}
