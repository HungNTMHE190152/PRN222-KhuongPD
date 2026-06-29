using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Module
{
    public long ModuleId { get; set; }

    public long CourseId { get; set; }

    public string ModuleName { get; set; } = null!;

    public string? Description { get; set; }

    public int DisplayOrder { get; set; }

    public bool? IsPublished { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
