namespace cp_data.ViewModels;

public class ValueSpendingRowDto
{
    public string Category { get; set; } = string.Empty;
    public string ChargeGroup { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Amount { get; set; }
    public decimal Outlay { get; set; }
}

public class MonthlyAmountDto
{
    public int Month { get; set; }
    public decimal Amount { get; set; }
}

public class ValueSpendingResponseDto
{
    public List<ValueSpendingRowDto> Rows { get; set; } = [];
    public List<MonthlyAmountDto> Demurrage { get; set; } = [];
    public List<MonthlyAmountDto> Detention { get; set; } = [];
    public List<MonthlyAmountDto> LaborTransport { get; set; } = [];
    public List<MonthlyAmountDto> LaborCustoms { get; set; } = [];
}
