using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Course
{
    public long CourseId { get; set; }

    public int CategoryId { get; set; }

    public long CreatedBy { get; set; }

    public string CourseCode { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string? Thumbnail { get; set; }

    public decimal? Price { get; set; }

    public string? Level { get; set; }

    public string? Language { get; set; }

    public int? Duration { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? PublishedAt { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual CourseStatistic? CourseStatistic { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<FlashcardSet> FlashcardSets { get; set; } = new List<FlashcardSet>();

    public virtual ICollection<Module> Modules { get; set; } = new List<Module>();

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    public virtual ICollection<QuestionBank> QuestionBanks { get; set; } = new List<QuestionBank>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual ICollection<CourseGroup> CourseGroups { get; set; } = new List<CourseGroup>();
}
