using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class Flashcard
{
    public long FlashcardId { get; set; }

    public long FlashcardSetId { get; set; }

    public string FrontContent { get; set; } = null!;

    public string BackContent { get; set; } = null!;

    public int? DisplayOrder { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<FlashcardPractice> FlashcardPractices { get; set; } = new List<FlashcardPractice>();

    public virtual FlashcardSet FlashcardSet { get; set; } = null!;
}
