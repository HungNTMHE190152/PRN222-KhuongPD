using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Class
{
    public long ClassId { get; set; }

    public long CourseId { get; set; }

    public long TeacherId { get; set; }

    public string ClassCode { get; set; } = null!;

    public string ClassName { get; set; } = null!;

    public string? Semester { get; set; }

    public int? MaxStudent { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<ClassSession> ClassSessions { get; set; } = new List<ClassSession>();

    public virtual ClassStatistic? ClassStatistic { get; set; }

    public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();

    public virtual Course Course { get; set; } = null!;

    public virtual ICollection<GradeBook> GradeBooks { get; set; } = new List<GradeBook>();

    public virtual User Teacher { get; set; } = null!;
}
