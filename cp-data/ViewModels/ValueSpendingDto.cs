namespace cp_data.ViewModels;

public class ValueSpendingRowDto
{
    public string Category { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Amount { get; set; }
    public decimal Outlay { get; set; }
}
