using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class QuizAttempt
{
    public long AttemptId { get; set; }

    public long QuizId { get; set; }

    public long StudentId { get; set; }

    public int? AttemptNumber { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? SubmitTime { get; set; }

    public decimal? TotalScore { get; set; }

    public string? Status { get; set; }

    public virtual Quiz Quiz { get; set; } = null!;

    public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();

    public virtual User Student { get; set; } = null!;
}
