using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class RubricCriterion
{
    public long CriterionId { get; set; }

    public long RubricId { get; set; }

    public string CriterionName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Weight { get; set; }

    public decimal MaxScore { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual Rubric Rubric { get; set; } = null!;

    public virtual ICollection<RubricScore> RubricScores { get; set; } = new List<RubricScore>();
}
