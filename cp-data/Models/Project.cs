using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class Project
{
    public int? Year { get; set; }

    public int? Month { get; set; }

    public string? Department { get; set; }

    public string Id { get; set; } = null!;

    public string? ProjectName { get; set; }

    public int? Tasks { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? Days { get; set; }

    public double? Progress { get; set; }

    public double? Remaining { get; set; }

    public string? ProjectManagerEmail { get; set; }

    public string? ProjectBackground { get; set; }

    public DateTime? CreateDate { get; set; }
}
