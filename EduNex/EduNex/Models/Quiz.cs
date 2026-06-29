using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Quiz
{
    public long QuizId { get; set; }

    public long AssignmentId { get; set; }

    public string QuizTitle { get; set; } = null!;

    public string? Description { get; set; }

    public int Duration { get; set; }

    public decimal? PassingScore { get; set; }

    public bool? ShuffleQuestion { get; set; }

    public bool? ShuffleAnswer { get; set; }

    public long CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Assignment Assignment { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual ICollection<QuizQuestion> QuizQuestions { get; set; } = new List<QuizQuestion>();
}
