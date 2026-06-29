using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class ClassStudent
{
    public long ClassStudentId { get; set; }

    public long ClassId { get; set; }

    public long StudentId { get; set; }

    public DateTime? JoinedDate { get; set; }

    public string? Status { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
