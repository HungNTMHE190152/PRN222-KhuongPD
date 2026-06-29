using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Lesson
{
    public long LessonId { get; set; }

    public long ModuleId { get; set; }

    public string LessonName { get; set; } = null!;

    public string LessonType { get; set; } = null!;

    public string? Content { get; set; }

    public string? VideoUrl { get; set; }

    public int? Duration { get; set; }

    public int DisplayOrder { get; set; }

    public bool? IsPublished { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Module Module { get; set; } = null!;

    public virtual ICollection<Progress> Progresses { get; set; } = new List<Progress>();

    public virtual ICollection<Resource> Resources { get; set; } = new List<Resource>();
}
