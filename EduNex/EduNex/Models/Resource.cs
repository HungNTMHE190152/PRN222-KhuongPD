using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Resource
{
    public long ResourceId { get; set; }

    public long LessonId { get; set; }

    public string ResourceName { get; set; } = null!;

    public string FileUrl { get; set; } = null!;

    public string? FileType { get; set; }

    public long? FileSize { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Lesson Lesson { get; set; } = null!;
}
