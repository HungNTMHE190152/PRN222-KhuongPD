using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class QuizAnswer
{
    public long QuizAnswerId { get; set; }

    public long AttemptId { get; set; }

    public long QuestionId { get; set; }

    public long? ChoiceId { get; set; }

    public string? AnswerText { get; set; }

    public bool? IsCorrect { get; set; }

    public decimal? Score { get; set; }

    public virtual QuizAttempt Attempt { get; set; } = null!;

    public virtual Choice? Choice { get; set; }

    public virtual Question Question { get; set; } = null!;
}
