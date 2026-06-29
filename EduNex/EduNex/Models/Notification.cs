using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Notification
{
    public long NotificationId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string? NotificationType { get; set; }

    public long? SenderId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<NotificationRecipient> NotificationRecipients { get; set; } = new List<NotificationRecipient>();

    public virtual User? Sender { get; set; }
}
