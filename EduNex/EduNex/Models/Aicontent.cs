using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Aicontent
{
    public long AicontentId { get; set; }

    public long PromptId { get; set; }

    public string? ContentType { get; set; }

    public string? GeneratedContent { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Aiprompt Prompt { get; set; } = null!;
}
