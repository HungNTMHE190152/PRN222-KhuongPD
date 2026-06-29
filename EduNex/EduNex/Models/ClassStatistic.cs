using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class ClassStatistic
{
    public long ClassId { get; set; }

    public decimal? AverageScore { get; set; }

    public decimal? CompletionRate { get; set; }

    public decimal? SubmissionRate { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Class Class { get; set; } = null!;
}
