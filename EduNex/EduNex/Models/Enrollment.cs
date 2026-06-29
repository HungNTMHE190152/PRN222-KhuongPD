using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Enrollment
{
    public long EnrollmentId { get; set; }

    public long CourseId { get; set; }

    public long StudentId { get; set; }

    public DateTime? EnrollDate { get; set; }

    public string? Status { get; set; }

    public decimal? Progress { get; set; }

    public DateTime? CompletedDate { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();

    public virtual User Student { get; set; } = null!;
}
