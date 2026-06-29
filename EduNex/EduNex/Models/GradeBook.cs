using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class GradeBook
{
    public long GradeBookId { get; set; }

    public long StudentId { get; set; }

    public long ClassId { get; set; }

    public decimal? AverageScore { get; set; }

    public decimal? Gpa { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
