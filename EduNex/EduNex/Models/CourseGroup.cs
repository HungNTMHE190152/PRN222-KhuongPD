using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class CourseGroup
{
    public long CourseGroupId { get; set; }

    public string GroupName { get; set; } = null!;

    public string? Description { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
