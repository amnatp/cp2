using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class ProjectTask
{
    public int? Year { get; set; }

    public int? Month { get; set; }

    public string? Project { get; set; }

    public string? Task { get; set; }

    public string? ResponsibleEmail { get; set; }

    public string? Departments { get; set; }

    public DateOnly? StartDate { get; set; }

    public int? DaysRequired { get; set; }

    public DateOnly? EndDate { get; set; }

    public double? Progress { get; set; }

    public string? Description { get; set; }
}
