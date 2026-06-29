using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class EssaySubmission
{
    public long SubmissionId { get; set; }

    public long AssignmentId { get; set; }

    public long StudentId { get; set; }

    public string? SubmissionText { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<Aifeedback> Aifeedbacks { get; set; } = new List<Aifeedback>();

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual EssayResult? EssayResult { get; set; }

    public virtual User Student { get; set; } = null!;

    public virtual ICollection<SubmissionAttachment> SubmissionAttachments { get; set; } = new List<SubmissionAttachment>();
}
