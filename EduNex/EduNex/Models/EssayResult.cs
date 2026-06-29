using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class EssayResult
{
    public long ResultId { get; set; }

    public long SubmissionId { get; set; }

    public long TeacherId { get; set; }

    public decimal? TotalScore { get; set; }

    public string? Feedback { get; set; }

    public bool? IsPublished { get; set; }

    public DateTime? GradedAt { get; set; }

    public virtual ICollection<RubricScore> RubricScores { get; set; } = new List<RubricScore>();

    public virtual EssaySubmission Submission { get; set; } = null!;

    public virtual User Teacher { get; set; } = null!;
}
