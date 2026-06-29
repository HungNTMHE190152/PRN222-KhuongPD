using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Progress
{
    public long ProgressId { get; set; }

    public long EnrollmentId { get; set; }

    public long LessonId { get; set; }

    public bool? IsCompleted { get; set; }

    public decimal? CompletionPercentage { get; set; }

    public DateTime? LastAccess { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Enrollment Enrollment { get; set; } = null!;

    public virtual Lesson Lesson { get; set; } = null!;
}
