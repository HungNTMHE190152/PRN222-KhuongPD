using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Aiprompt
{
    public long PromptId { get; set; }

    public long UserId { get; set; }

    public string PromptType { get; set; } = null!;

    public string PromptContent { get; set; } = null!;

    public string? Aimodel { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Aicontent> Aicontents { get; set; } = new List<Aicontent>();

    public virtual ICollection<Aifeedback> Aifeedbacks { get; set; } = new List<Aifeedback>();

    public virtual ICollection<AigenerationHistory> AigenerationHistories { get; set; } = new List<AigenerationHistory>();

    public virtual ICollection<AiusageLog> AiusageLogs { get; set; } = new List<AiusageLog>();

    public virtual User User { get; set; } = null!;
}
