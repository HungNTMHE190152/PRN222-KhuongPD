using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class ClassSession
{
    public long SessionId { get; set; }

    public long ClassId { get; set; }

    public string SessionTitle { get; set; } = null!;

    public DateOnly SessionDate { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public string? Room { get; set; }

    public string? MeetingLink { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual Class Class { get; set; } = null!;
}
