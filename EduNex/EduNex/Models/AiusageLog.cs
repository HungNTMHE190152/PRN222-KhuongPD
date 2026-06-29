using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class AiusageLog
{
    public long LogId { get; set; }

    public long UserId { get; set; }

    public long? PromptId { get; set; }

    public string? FeatureName { get; set; }

    public int? TokenInput { get; set; }

    public int? TokenOutput { get; set; }

    public decimal? EstimatedCost { get; set; }

    public double? ResponseTime { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Aiprompt? Prompt { get; set; }

    public virtual User User { get; set; } = null!;
}
