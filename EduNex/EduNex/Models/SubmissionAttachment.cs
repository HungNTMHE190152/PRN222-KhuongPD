using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class SubmissionAttachment
{
    public long AttachmentId { get; set; }

    public long SubmissionId { get; set; }

    public string FileName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public DateTime? UploadedAt { get; set; }

    public virtual EssaySubmission Submission { get; set; } = null!;
}
