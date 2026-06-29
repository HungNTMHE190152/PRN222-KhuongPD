using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class QuestionBank
{
    public long BankId { get; set; }

    public long CourseId { get; set; }

    public long CreatedBy { get; set; }

    public string BankName { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsPublic { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
}
