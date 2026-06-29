using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Assignment
{
    public long AssignmentId { get; set; }

    public long ClassId { get; set; }

    public long CreatedBy { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string AssignmentType { get; set; } = null!;

    public decimal? TotalScore { get; set; }

    public DateTime? OpenDate { get; set; }

    public DateTime? DueDate { get; set; }

    public bool? AllowLateSubmission { get; set; }

    public bool? IsAigenerated { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<AssignmentQuestion> AssignmentQuestions { get; set; } = new List<AssignmentQuestion>();

    public virtual Class Class { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<EssaySubmission> EssaySubmissions { get; set; } = new List<EssaySubmission>();

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    public virtual ICollection<Rubric> Rubrics { get; set; } = new List<Rubric>();
}
