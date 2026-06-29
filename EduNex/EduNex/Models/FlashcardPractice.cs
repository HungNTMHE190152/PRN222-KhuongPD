using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class FlashcardPractice
{
    public long PracticeId { get; set; }

    public long FlashcardId { get; set; }

    public long StudentId { get; set; }

    public int? ReviewCount { get; set; }

    public int? CorrectCount { get; set; }

    public DateTime? LastReviewed { get; set; }

    public DateTime? NextReview { get; set; }

    public virtual Flashcard Flashcard { get; set; } = null!;

    public virtual User Student { get; set; } = null!;
}
