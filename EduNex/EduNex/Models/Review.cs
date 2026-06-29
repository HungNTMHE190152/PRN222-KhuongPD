using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Review
{
    public long ReviewId { get; set; }

    public long CourseId { get; set; }

    public long StudentId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
