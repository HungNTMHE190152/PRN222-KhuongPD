using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Question
{
    public long QuestionId { get; set; }

    public long BankId { get; set; }

    public long CreatedBy { get; set; }

    public string QuestionContent { get; set; } = null!;

    public string QuestionType { get; set; } = null!;

    public string? Difficulty { get; set; }

    public string? Explanation { get; set; }

    public bool? IsAigenerated { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<AssignmentQuestion> AssignmentQuestions { get; set; } = new List<AssignmentQuestion>();

    public virtual QuestionBank Bank { get; set; } = null!;

    public virtual ICollection<Choice> Choices { get; set; } = new List<Choice>();

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<QuizAnswer> QuizAnswers { get; set; } = new List<QuizAnswer>();

    public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
}
