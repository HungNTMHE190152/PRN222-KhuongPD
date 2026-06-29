using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Aifeedback
{
    public long FeedbackId { get; set; }

    public long SubmissionId { get; set; }

    public long PromptId { get; set; }

    public decimal? SuggestedScore { get; set; }

    public string? SuggestedFeedback { get; set; }

    public decimal? ConfidenceScore { get; set; }

    public DateTime? GeneratedAt { get; set; }

    public virtual Aiprompt Prompt { get; set; } = null!;

    public virtual EssaySubmission Submission { get; set; } = null!;
}
