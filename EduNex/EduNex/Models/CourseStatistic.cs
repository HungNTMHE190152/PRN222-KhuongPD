using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class CourseStatistic
{
    public long CourseId { get; set; }

    public int? TotalEnrollment { get; set; }

    public decimal? CompletionRate { get; set; }

    public decimal? AverageScore { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;
}
