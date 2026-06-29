using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Rubric
{
    public long RubricId { get; set; }

    public long AssignmentId { get; set; }

    public string RubricName { get; set; } = null!;

    public string? Description { get; set; }

    public decimal? TotalWeight { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual ICollection<RubricCriterion> RubricCriteria { get; set; } = new List<RubricCriterion>();
}
