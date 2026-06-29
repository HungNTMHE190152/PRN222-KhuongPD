using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class NotificationRecipient
{
    public long RecipientId { get; set; }

    public long NotificationId { get; set; }

    public long UserId { get; set; }

    public bool? IsRead { get; set; }

    public DateTime? ReadAt { get; set; }

    public virtual Notification Notification { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
