using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Attendance
{
    public long AttendanceId { get; set; }

    public long SessionId { get; set; }

    public long StudentId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? CheckInTime { get; set; }

    public string? Note { get; set; }

    public virtual ClassSession Session { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
