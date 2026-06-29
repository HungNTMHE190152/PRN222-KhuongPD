using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class AuditLog
{
    public long AuditLogId { get; set; }

    public long? UserId { get; set; }

    public string? Action { get; set; }

    public string? EntityName { get; set; }

    public long? EntityId { get; set; }

    public DateTime? LogTime { get; set; }

    public virtual User? User { get; set; }
}
