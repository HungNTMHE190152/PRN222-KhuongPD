using System;
using System.Collections.Generic;

namespace EduNex.Models;

public partial class User
{
    public long UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Avatar { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public bool Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();

    public virtual ICollection<AigenerationHistory> AigenerationHistories { get; set; } = new List<AigenerationHistory>();

    public virtual ICollection<Aiprompt> Aiprompts { get; set; } = new List<Aiprompt>();

    public virtual ICollection<AiusageLog> AiusageLogs { get; set; } = new List<AiusageLog>();

    public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();

    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

    public virtual ICollection<ClassStudent> ClassStudents { get; set; } = new List<ClassStudent>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<CourseGroup> CourseGroups { get; set; } = new List<CourseGroup>();

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    public virtual ICollection<EssayResult> EssayResults { get; set; } = new List<EssayResult>();

    public virtual ICollection<EssaySubmission> EssaySubmissions { get; set; } = new List<EssaySubmission>();

    public virtual ICollection<FlashcardImportHistory> FlashcardImportHistories { get; set; } = new List<FlashcardImportHistory>();

    public virtual ICollection<FlashcardPractice> FlashcardPractices { get; set; } = new List<FlashcardPractice>();

    public virtual ICollection<FlashcardSet> FlashcardSets { get; set; } = new List<FlashcardSet>();

    public virtual ICollection<GradeBook> GradeBooks { get; set; } = new List<GradeBook>();

    public virtual ICollection<NotificationRecipient> NotificationRecipients { get; set; } = new List<NotificationRecipient>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<QuestionBank> QuestionBanks { get; set; } = new List<QuestionBank>();

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();

    public virtual ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
