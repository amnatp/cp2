namespace cp_data.ViewModels;

public class KpiEntryDto
{
    public int Id { get; set; }
    public string Service { get; set; } = string.Empty;
    public string Month { get; set; } = string.Empty;
    public short Year { get; set; }
    public string SubmittedBy { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public List<KpiEntryItemDto> Items { get; set; } = [];
}

public class KpiEntryItemDto
{
    public int CriterionId { get; set; }
    public int? Total { get; set; }
    public int? Missed { get; set; }
    public decimal? Pct { get; set; }
}

public class KpiEntryCreateDto
{
    public string Service { get; set; } = string.Empty;
    public byte Month { get; set; }
    public short Year { get; set; }
    public List<KpiEntryItemCreateDto> Items { get; set; } = [];
}

public class KpiEntryItemCreateDto
{
    public int CriterionId { get; set; }
    public int? Total { get; set; }
    public int? Missed { get; set; }
    public decimal? Pct { get; set; }
}
