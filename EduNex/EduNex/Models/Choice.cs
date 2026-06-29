using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Choice
{
    public long ChoiceId { get; set; }

    public long QuestionId { get; set; }

    public string ChoiceContent { get; set; } = null!;

    public bool? IsCorrect { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();
}
