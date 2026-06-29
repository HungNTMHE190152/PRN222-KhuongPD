using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class AssignmentQuestion
{
    public long AssignmentQuestionId { get; set; }

    public long AssignmentId { get; set; }

    public long QuestionId { get; set; }

    public decimal? Score { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual Question Question { get; set; } = null!;
}
