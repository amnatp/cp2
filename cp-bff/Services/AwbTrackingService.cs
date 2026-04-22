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
        var z1 = item.Track?.Z1;

        var events = z1?.Events?
            .Select(e => new AwbTrackingEventDto
            {
                Date        = e.Timestamp,
                Location    = e.Location,
                Description = e.Description,
                CountryCode = e.CountryCode,
            })
            .OrderByDescending(e => e.Date)
            .ToList() ?? [];

        var latest = events.FirstOrDefault();

        return new AwbTrackingDto
        {
            Number          = item.Number ?? string.Empty,
            LatestStatus    = z1?.LatestNote ?? latest?.Description,
            LatestLocation  = latest?.Location,
            LatestEventDate = latest?.Date,
            Events          = events,
        };
    }

    // ── 17track API response models ───────────────────────────────────────────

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

        [JsonPropertyName("track")]
        public TrackInfo? Track { get; set; }
    }

    private sealed class TrackRejected
    {
        [JsonPropertyName("number")]
        public string? Number { get; set; }
    }

    private sealed class TrackInfo
    {
        [JsonPropertyName("z1")]
        public TrackSegment? Z1 { get; set; }
    }

    private sealed class TrackSegment
    {
        [JsonPropertyName("a")]
        public string? AirlineCode { get; set; }

        [JsonPropertyName("d")]
        public List<TrackEvent>? Events { get; set; }

        [JsonPropertyName("ln")]
        public string? LatestNote { get; set; }
    }

    private sealed class TrackEvent
    {
        [JsonPropertyName("a")]
        public string? Location { get; set; }

        [JsonPropertyName("z")]
        public DateTime? Timestamp { get; set; }

        [JsonPropertyName("d")]
        public string? Description { get; set; }

        [JsonPropertyName("c")]
        public string? CountryCode { get; set; }
    }
}
