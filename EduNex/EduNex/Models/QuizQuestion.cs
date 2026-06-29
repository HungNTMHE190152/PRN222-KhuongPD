using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class QuizQuestion
{
    public long QuizQuestionId { get; set; }

    public long QuizId { get; set; }

    public long QuestionId { get; set; }

    public decimal? Score { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual Quiz Quiz { get; set; } = null!;
}
