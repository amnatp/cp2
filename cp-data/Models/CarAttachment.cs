using System;
using System.Collections.Generic;

namespace cp_data.Models;

public partial class CarAttachment
{
    public int AttachmentId { get; set; }

    public string CarId { get; set; } = null!;

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public string? UploadedBy { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual CarMain Car { get; set; } = null!;
}
