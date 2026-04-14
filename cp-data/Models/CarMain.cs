using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarMain
{
    public string CarId { get; set; } = null!;

    public DateOnly DateIssued { get; set; }

    public string? IssuerDepartment { get; set; }

    public string IssuerEmail { get; set; } = null!;

    public string? ReceiverDepartment { get; set; }

    public string ReceiverEmail { get; set; } = null!;

    public string? ProblemDescription { get; set; }

    public string? JobNo { get; set; }

    public decimal? Cost { get; set; }

    public string? Status { get; set; }

    public DateOnly? ClosingDate { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<CarAttachment> CarAttachments { get; set; } = new List<CarAttachment>();

    public virtual ICollection<CarFishbone> CarFishbones { get; set; } = new List<CarFishbone>();

    public virtual ICollection<CarStatusHistory> CarStatusHistories { get; set; } = new List<CarStatusHistory>();

    public virtual ICollection<CarTimeline> CarTimelines { get; set; } = new List<CarTimeline>();
}
