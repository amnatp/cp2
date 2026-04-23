using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace cp_bff.Services;

public interface IEtlTrackingService
{
    Task<EtlTrackDto?> GetBookingDetailsAsync(string bookingCode, CancellationToken ct = default);
}

public class EtlTrackingService(
    IHttpClientFactory httpClientFactory,
    IMemoryCache cache,
    ILogger<EtlTrackingService> logger) : IEtlTrackingService
{
    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    public async Task<EtlTrackDto?> GetBookingDetailsAsync(string bookingCode, CancellationToken ct = default)
    {
        bookingCode = bookingCode.Trim();
        if (string.IsNullOrWhiteSpace(bookingCode)) return null;

        var cacheKey = $"etl:booking:{bookingCode.ToUpperInvariant()}";
        if (cache.TryGetValue<EtlTrackDto>(cacheKey, out var cached) && cached is not null)
            return cached;

        var client = httpClientFactory.CreateClient("EtlApi");

        var content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Key"]          = client.DefaultRequestHeaders.TryGetValues("X-ETL-Key", out var keys)
                                   ? keys.First()
                                   : string.Empty,
            ["Booking_Code"] = bookingCode,
        });

        logger.LogDebug("ETL BookingDetails request for {BookingCode}", bookingCode);

        using var response = await client.PostAsync("BookingDetails", content, ct);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogWarning("ETL API {Status} for {Code}: {Body}", (int)response.StatusCode, bookingCode, body);
            response.EnsureSuccessStatusCode();
        }

        EtlApiResponse? apiResponse;
        try
        {
            apiResponse = await JsonSerializer.DeserializeAsync<EtlApiResponse>(
                await response.Content.ReadAsStreamAsync(ct), _jsonOpts, ct);
        }
        catch (JsonException ex)
        {
            var raw = await response.Content.ReadAsStringAsync(ct);
            logger.LogError(ex, "ETL JSON parse failed for {Code}. Body: {Body}", bookingCode, raw);
            return null;
        }

        if (apiResponse is null || apiResponse.StatusCode != "100")
        {
            logger.LogWarning("ETL returned STATUS_CODE {Code} for {Booking}: {Msg}",
                apiResponse?.StatusCode, bookingCode, apiResponse?.Message);
            return null;
        }

        var info = apiResponse.BookingInfo;
        if (info is null) return null;

        var milestone = info.MilestoneDetail;

        var dto = new EtlTrackDto
        {
            BookingCode   = info.BookingCode,
            Container     = info.Container,
            From          = info.From,
            To            = info.To,
            Stage         = info.Stage,
            Status        = info.Status,
            ConfirmDate   = info.ConfirmDate,
            InTransitDate = info.InTransitDate,
            DeliveryDate  = info.DeliveredDate,
            PodDate       = info.PodDate,
            BillingDate   = info.BillingDate,
            ArrivePicKUp  = milestone?.ArrivePickUp,
            DepartPickUp  = milestone?.DepartPickUp,
            BorderLolos   = (milestone?.BorderLolo ?? [])
                .Select(b => new EtlBorderLoloDto
                {
                    Type        = b.Type,
                    Description = b.Description,
                    Arrive      = b.Arrive,
                    Depart      = b.Depart,
                }).ToList(),
            TripDetails   = (info.TripDetail ?? [])
                .Select(t => new EtlTripDetailDto
                {
                    TruckNumber   = t.TruckNumber,
                    Country       = t.Country,
                    PickUpArrival = t.PickUpArrival,
                    PickUpDepart  = t.PickUpDepart,
                    SentToArrival = t.SentToArrival,
                    SentToDepart  = t.SentToDepart,
                    GpsLocation   = t.GpsLocation,
                    GpsDatetime   = t.GpsDatetime,
                }).ToList(),
        };

        cache.Set(cacheKey, dto, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2),
        });

        return dto;
    }
}

// ── Internal API deserialization models ───────────────────────────────────────

internal class EtlApiResponse
{
    [JsonPropertyName("STATUS_CODE")]  public string?        StatusCode  { get; set; }
    [JsonPropertyName("MESSAGE")]      public string?        Message     { get; set; }
    [JsonPropertyName("DATE")]         public string?        Date        { get; set; }
    [JsonPropertyName("BOOKING_INFO")] public EtlApiBooking? BookingInfo { get; set; }
}

internal class EtlApiBooking
{
    [JsonPropertyName("BOOKING_CODE")]     public string? BookingCode   { get; set; }
    [JsonPropertyName("CONTAINER")]        public string? Container     { get; set; }
    [JsonPropertyName("FROM")]             public string? From          { get; set; }
    [JsonPropertyName("TO")]               public string? To            { get; set; }
    [JsonPropertyName("STAGE")]            public string? Stage         { get; set; }
    [JsonPropertyName("STATUS")]           public string? Status        { get; set; }
    [JsonPropertyName("COMFIRM_DATE")]     public string? ConfirmDate   { get; set; }
    [JsonPropertyName("INTRANSIT_DATE")]   public string? InTransitDate { get; set; }
    [JsonPropertyName("DELIVERED_DATE")]   public string? DeliveredDate { get; set; }
    [JsonPropertyName("POD_DATE")]         public string? PodDate       { get; set; }
    [JsonPropertyName("BILLING_DATE")]     public string? BillingDate   { get; set; }
    [JsonPropertyName("MILESTONE_DETAIL")] public EtlApiMilestone?      MilestoneDetail { get; set; }
    [JsonPropertyName("TRIP_DETAIL")]      public List<EtlApiTrip>?     TripDetail      { get; set; }
}

internal class EtlApiMilestone
{
    [JsonPropertyName("ARRIVE_PICK_UP")] public string?                ArrivePickUp { get; set; }
    [JsonPropertyName("DEPART_PICK_UP")] public string?                DepartPickUp { get; set; }
    [JsonPropertyName("BORDER_LOLO")]    public List<EtlApiBorderLolo>? BorderLolo   { get; set; }
}

internal class EtlApiBorderLolo
{
    [JsonPropertyName("TYPE")]        public string? Type        { get; set; }
    [JsonPropertyName("DESCRIPTION")] public string? Description { get; set; }
    [JsonPropertyName("ARRIVE")]      public string? Arrive      { get; set; }
    [JsonPropertyName("DEPART")]      public string? Depart      { get; set; }
}

internal class EtlApiTrip
{
    [JsonPropertyName("TRUCK_NUMBER")]    public string? TruckNumber   { get; set; }
    [JsonPropertyName("COUNTRY")]         public string? Country       { get; set; }
    [JsonPropertyName("PICK_UP_ARRIVAL")] public string? PickUpArrival { get; set; }
    [JsonPropertyName("PICK_UP_DEPART")]  public string? PickUpDepart  { get; set; }
    [JsonPropertyName("SENT_TO_ARRIVAL")] public string? SentToArrival { get; set; }
    [JsonPropertyName("SENT_TO_DEPART")]  public string? SentToDepart  { get; set; }
    [JsonPropertyName("GPS_LOCATION")]    public string? GpsLocation   { get; set; }
    [JsonPropertyName("GPS_DATETIME")]    public string? GpsDatetime   { get; set; }
}

// ── Public DTOs returned to frontend ─────────────────────────────────────────

public class EtlTrackDto
{
    public string? BookingCode   { get; set; }
    public string? Container     { get; set; }
    public string? From          { get; set; }
    public string? To            { get; set; }
    /// <summary>N/A | Pending | Confirm Order | In Transit | Delivered | POD | Billed</summary>
    public string? Stage         { get; set; }
    /// <summary>Cancel | Active | Complete</summary>
    public string? Status        { get; set; }
    public string? ConfirmDate   { get; set; }
    public string? InTransitDate { get; set; }
    public string? DeliveryDate  { get; set; }
    public string? PodDate       { get; set; }
    public string? BillingDate   { get; set; }
    public string? ArrivePicKUp  { get; set; }
    public string? DepartPickUp  { get; set; }
    public List<EtlBorderLoloDto> BorderLolos { get; set; } = [];
    public List<EtlTripDetailDto> TripDetails { get; set; } = [];
}

public class EtlBorderLoloDto
{
    public string? Type        { get; set; }
    public string? Description { get; set; }
    public string? Arrive      { get; set; }
    public string? Depart      { get; set; }
}

public class EtlTripDetailDto
{
    public string? TruckNumber   { get; set; }
    public string? Country       { get; set; }
    public string? PickUpArrival { get; set; }
    public string? PickUpDepart  { get; set; }
    public string? SentToArrival { get; set; }
    public string? SentToDepart  { get; set; }
    public string? GpsLocation   { get; set; }
    public string? GpsDatetime   { get; set; }
}
