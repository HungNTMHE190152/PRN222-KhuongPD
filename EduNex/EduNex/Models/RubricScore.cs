using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class RubricScore
{
    public long RubricScoreId { get; set; }

    public long ResultId { get; set; }

    public long CriterionId { get; set; }

    public decimal Score { get; set; }

    public string? Comment { get; set; }

    public virtual RubricCriterion Criterion { get; set; } = null!;

    public virtual EssayResult Result { get; set; } = null!;
}
