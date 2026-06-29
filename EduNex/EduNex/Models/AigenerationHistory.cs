using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class AigenerationHistory
{
    public long HistoryId { get; set; }

    public long PromptId { get; set; }

    public long UserId { get; set; }

    public string? FeatureName { get; set; }

    public int? TokenUsed { get; set; }

    public double? ResponseTime { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Aiprompt Prompt { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
