using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class FlashcardSet
{
    public long FlashcardSetId { get; set; }

    public long CourseId { get; set; }

    public long CreatedBy { get; set; }

    public string SetName { get; set; } = null!;

    public string? Description { get; set; }

    public bool? IsAigenerated { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<FlashcardImportHistory> FlashcardImportHistories { get; set; } = new List<FlashcardImportHistory>();

    public virtual ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
}
