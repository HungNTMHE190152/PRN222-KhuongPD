using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class FlashcardImportHistory
{
    public long ImportId { get; set; }

    public long FlashcardSetId { get; set; }

    public long ImportedBy { get; set; }

    public string FileName { get; set; } = null!;

    public int? TotalCards { get; set; }

    public int? SuccessCards { get; set; }

    public int? FailedCards { get; set; }

    public DateTime? ImportedAt { get; set; }

    public virtual FlashcardSet FlashcardSet { get; set; } = null!;

    public virtual User ImportedByNavigation { get; set; } = null!;
}
