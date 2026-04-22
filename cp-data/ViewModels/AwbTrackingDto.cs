namespace cp_data.ViewModels;

/// <summary>Tracking result for a single AWB returned from the 17track API.</summary>
public class AwbTrackingDto
{
    public string Number { get; set; } = string.Empty;
    public string? LatestStatus { get; set; }
    public string? LatestLocation { get; set; }
    public DateTime? LatestEventDate { get; set; }
    public List<AwbTrackingEventDto> Events { get; set; } = [];
}

public class AwbTrackingEventDto
{
    public DateTime? Date { get; set; }
    public string? Location { get; set; }
    public string? Description { get; set; }
    public string? CountryCode { get; set; }
}
