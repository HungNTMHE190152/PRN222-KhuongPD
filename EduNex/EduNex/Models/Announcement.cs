using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Announcement
{
    public long AnnouncementId { get; set; }

    public long ClassId { get; set; }

    public long TeacherId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Class Class { get; set; } = null!;

    public virtual User Teacher { get; set; } = null!;
}
