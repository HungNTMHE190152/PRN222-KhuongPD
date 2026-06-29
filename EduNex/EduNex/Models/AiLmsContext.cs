using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EduNex.Models;

public partial class AiLmsContext : DbContext
{
    public AiLmsContext()
    {
    }

    public AiLmsContext(DbContextOptions<AiLmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Aicontent> Aicontents { get; set; }

    public virtual DbSet<Aifeedback> Aifeedbacks { get; set; }

    public virtual DbSet<AigenerationHistory> AigenerationHistories { get; set; }

    public virtual DbSet<Aiprompt> Aiprompts { get; set; }

    public virtual DbSet<AiusageLog> AiusageLogs { get; set; }

    public virtual DbSet<Announcement> Announcements { get; set; }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<AssignmentQuestion> AssignmentQuestions { get; set; }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Choice> Choices { get; set; }

    public virtual DbSet<Class> Classes { get; set; }

    public virtual DbSet<ClassSession> ClassSessions { get; set; }

    public virtual DbSet<ClassStatistic> ClassStatistics { get; set; }

    public virtual DbSet<ClassStudent> ClassStudents { get; set; }

    public virtual DbSet<Course> Courses { get; set; }

    public virtual DbSet<CourseGroup> CourseGroups { get; set; }

    public virtual DbSet<CourseStatistic> CourseStatistics { get; set; }

    public virtual DbSet<Enrollment> Enrollments { get; set; }

    public virtual DbSet<EssayResult> EssayResults { get; set; }

    public virtual DbSet<EssaySubmission> EssaySubmissions { get; set; }

    public virtual DbSet<Flashcard> Flashcards { get; set; }

    public virtual DbSet<FlashcardImportHistory> FlashcardImportHistories { get; set; }

    public virtual DbSet<FlashcardPractice> FlashcardPractices { get; set; }

    public virtual DbSet<FlashcardSet> FlashcardSets { get; set; }

    public virtual DbSet<GradeBook> GradeBooks { get; set; }

    public virtual DbSet<Lesson> Lessons { get; set; }

    public virtual DbSet<Module> Modules { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<NotificationRecipient> NotificationRecipients { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderDetail> OrderDetails { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Progress> Progresses { get; set; }

    public virtual DbSet<Question> Questions { get; set; }

    public virtual DbSet<QuestionBank> QuestionBanks { get; set; }

    public virtual DbSet<Quiz> Quizzes { get; set; }

    public virtual DbSet<QuizAnswer> QuizAnswers { get; set; }

    public virtual DbSet<QuizAttempt> QuizAttempts { get; set; }

    public virtual DbSet<QuizQuestion> QuizQuestions { get; set; }

    public virtual DbSet<Resource> Resources { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Rubric> Rubrics { get; set; }

    public virtual DbSet<RubricCriterion> RubricCriteria { get; set; }

    public virtual DbSet<RubricScore> RubricScores { get; set; }

    public virtual DbSet<SubmissionAttachment> SubmissionAttachments { get; set; }

    public virtual DbSet<SystemConfig> SystemConfigs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost\\SQLEXPRESS;Initial Catalog=AI_LMS; Trusted_Connection=SSPI;Encrypt=false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.AccountId).HasName("PK__Account__349DA5A6DE7F2DC5");

            entity.ToTable("Account");

            entity.HasIndex(e => e.Username, "UQ__Account__536C85E4E5311CBC").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.IsVerified).HasDefaultValue(false);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_Role");

            entity.HasOne(d => d.User).WithMany(p => p.Accounts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Account_User");
        });

        modelBuilder.Entity<Aicontent>(entity =>
        {
            entity.HasKey(e => e.AicontentId).HasName("PK__AIConten__D067E6ECD68B870C");

            entity.ToTable("AIContent");

            entity.Property(e => e.AicontentId).HasColumnName("AIContentId");
            entity.Property(e => e.ContentType).HasMaxLength(50);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("SUCCESS");

            entity.HasOne(d => d.Prompt).WithMany(p => p.Aicontents)
                .HasForeignKey(d => d.PromptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIContent_Prompt");
        });

        modelBuilder.Entity<Aifeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__AIFeedba__6A4BEDD61BF858ED");

            entity.ToTable("AIFeedback");

            entity.Property(e => e.ConfidenceScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.GeneratedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SuggestedScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Prompt).WithMany(p => p.Aifeedbacks)
                .HasForeignKey(d => d.PromptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIFeedback_Prompt");

            entity.HasOne(d => d.Submission).WithMany(p => p.Aifeedbacks)
                .HasForeignKey(d => d.SubmissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIFeedback_Submission");
        });

        modelBuilder.Entity<AigenerationHistory>(entity =>
        {
            entity.HasKey(e => e.HistoryId).HasName("PK__AIGenera__4D7B4ABD8BCF18D0");

            entity.ToTable("AIGenerationHistory");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FeatureName).HasMaxLength(100);
            entity.Property(e => e.TokenUsed).HasDefaultValue(0);

            entity.HasOne(d => d.Prompt).WithMany(p => p.AigenerationHistories)
                .HasForeignKey(d => d.PromptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIGenerationHistory_Prompt");

            entity.HasOne(d => d.User).WithMany(p => p.AigenerationHistories)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIGenerationHistory_User");
        });

        modelBuilder.Entity<Aiprompt>(entity =>
        {
            entity.HasKey(e => e.PromptId).HasName("PK__AIPrompt__456CA7531C6C8163");

            entity.ToTable("AIPrompt");

            entity.Property(e => e.Aimodel)
                .HasMaxLength(100)
                .HasColumnName("AIModel");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PromptType).HasMaxLength(50);

            entity.HasOne(d => d.User).WithMany(p => p.Aiprompts)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIPrompt_User");
        });

        modelBuilder.Entity<AiusageLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__AIUsageL__5E548648EEB1E837");

            entity.ToTable("AIUsageLog");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.EstimatedCost).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.FeatureName).HasMaxLength(100);
            entity.Property(e => e.TokenInput).HasDefaultValue(0);
            entity.Property(e => e.TokenOutput).HasDefaultValue(0);

            entity.HasOne(d => d.Prompt).WithMany(p => p.AiusageLogs)
                .HasForeignKey(d => d.PromptId)
                .HasConstraintName("FK_AIUsageLog_Prompt");

            entity.HasOne(d => d.User).WithMany(p => p.AiusageLogs)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AIUsageLog_User");
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasKey(e => e.AnnouncementId).HasName("PK__Announce__9DE44574F4A9F888");

            entity.ToTable("Announcement");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Class).WithMany(p => p.Announcements)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Announcement_Class");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Announcements)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Announcement_Teacher");
        });

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__Assignme__32499E7711C354E7");

            entity.ToTable("Assignment");

            entity.Property(e => e.AllowLateSubmission).HasDefaultValue(false);
            entity.Property(e => e.AssignmentType).HasMaxLength(30);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.IsAigenerated)
                .HasDefaultValue(false)
                .HasColumnName("IsAIGenerated");
            entity.Property(e => e.OpenDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("DRAFT");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.TotalScore)
                .HasDefaultValue(10m)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Class).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assignment_Class");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Assignment_User");
        });

        modelBuilder.Entity<AssignmentQuestion>(entity =>
        {
            entity.HasKey(e => e.AssignmentQuestionId).HasName("PK__Assignme__616804602B29FA3C");

            entity.ToTable("AssignmentQuestion");

            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.Score)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Assignment).WithMany(p => p.AssignmentQuestions)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentQuestion_Assignment");

            entity.HasOne(d => d.Question).WithMany(p => p.AssignmentQuestions)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AssignmentQuestion_Question");
        });

        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.HasKey(e => e.AttendanceId).HasName("PK__Attendan__8B69261C78549BF1");

            entity.ToTable("Attendance");

            entity.HasIndex(e => new { e.SessionId, e.StudentId }, "UQ_Attendance").IsUnique();

            entity.Property(e => e.CheckInTime).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Session).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Session");

            entity.HasOne(d => d.Student).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_Student");
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.AuditLogId).HasName("PK__AuditLog__EB5F6CBDF81E9587");

            entity.ToTable("AuditLog");

            entity.Property(e => e.Action).HasMaxLength(100);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.Property(e => e.LogTime)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.AuditLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_AuditLog_User");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Category__19093A0BDF6D4279");

            entity.ToTable("Category");

            entity.HasIndex(e => e.CategoryName, "UQ__Category__8517B2E0BA10CFA4").IsUnique();

            entity.Property(e => e.CategoryName).HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Status).HasDefaultValue(true);
        });

        modelBuilder.Entity<Choice>(entity =>
        {
            entity.HasKey(e => e.ChoiceId).HasName("PK__Choice__76F516A6A3444B38");

            entity.ToTable("Choice");

            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.IsCorrect).HasDefaultValue(false);

            entity.HasOne(d => d.Question).WithMany(p => p.Choices)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Choice_Question");
        });

        modelBuilder.Entity<Class>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__Class__CB1927C06B85941B");

            entity.ToTable("Class");

            entity.HasIndex(e => e.ClassCode, "UQ__Class__2ECD4A552341E1BD").IsUnique();

            entity.Property(e => e.ClassCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.ClassName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Semester).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("ACTIVE");

            entity.HasOne(d => d.Course).WithMany(p => p.Classes)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Course");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Classes)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Class_Teacher");
        });

        modelBuilder.Entity<ClassSession>(entity =>
        {
            entity.HasKey(e => e.SessionId).HasName("PK__ClassSes__C9F492907F1703F6");

            entity.ToTable("ClassSession");

            entity.Property(e => e.MeetingLink).HasMaxLength(500);
            entity.Property(e => e.Room).HasMaxLength(100);
            entity.Property(e => e.SessionTitle).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("SCHEDULED");

            entity.HasOne(d => d.Class).WithMany(p => p.ClassSessions)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassSession_Class");
        });

        modelBuilder.Entity<ClassStatistic>(entity =>
        {
            entity.HasKey(e => e.ClassId).HasName("PK__ClassSta__CB1927C0DE721D07");

            entity.ToTable("ClassStatistic");

            entity.Property(e => e.ClassId).ValueGeneratedNever();
            entity.Property(e => e.AverageScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CompletionRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SubmissionRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Class).WithOne(p => p.ClassStatistic)
                .HasForeignKey<ClassStatistic>(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassStatistic_Class");
        });

        modelBuilder.Entity<ClassStudent>(entity =>
        {
            entity.HasKey(e => e.ClassStudentId).HasName("PK__ClassStu__B81478196EABA16B");

            entity.ToTable("ClassStudent");

            entity.HasIndex(e => new { e.ClassId, e.StudentId }, "UQ_ClassStudent").IsUnique();

            entity.Property(e => e.JoinedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("ACTIVE");

            entity.HasOne(d => d.Class).WithMany(p => p.ClassStudents)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassStudent_Class");

            entity.HasOne(d => d.Student).WithMany(p => p.ClassStudents)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ClassStudent_Student");
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__Course__C92D71A7D3A4DF48");

            entity.ToTable("Course");

            entity.HasIndex(e => e.CourseCode, "UQ__Course__FC00E000C035BE98").IsUnique();

            entity.Property(e => e.CourseCode)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Language).HasMaxLength(30);
            entity.Property(e => e.Level).HasMaxLength(30);
            entity.Property(e => e.Price)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PublishedAt).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Draft");
            entity.Property(e => e.Thumbnail).HasMaxLength(300);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Category).WithMany(p => p.Courses)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Course_Category");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Courses)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Course_User");
        });

        modelBuilder.Entity<CourseGroup>(entity =>
        {
            entity.HasKey(e => e.CourseGroupId).HasName("PK__CourseGr__E9E863F0A8C72AA4");

            entity.ToTable("CourseGroup");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.GroupName).HasMaxLength(150);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.CourseGroups)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseGroup_User");

            entity.HasMany(d => d.Courses).WithMany(p => p.CourseGroups)
                .UsingEntity<Dictionary<string, object>>(
                    "CourseGroupDetail",
                    r => r.HasOne<Course>().WithMany()
                        .HasForeignKey("CourseId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourseGroupDetail_Course"),
                    l => l.HasOne<CourseGroup>().WithMany()
                        .HasForeignKey("CourseGroupId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_CourseGroupDetail_Group"),
                    j =>
                    {
                        j.HasKey("CourseGroupId", "CourseId").HasName("PK__CourseGr__857AB4EA5499A6A6");
                        j.ToTable("CourseGroupDetail");
                    });
        });

        modelBuilder.Entity<CourseStatistic>(entity =>
        {
            entity.HasKey(e => e.CourseId).HasName("PK__CourseSt__C92D71A7E6408C32");

            entity.ToTable("CourseStatistic");

            entity.Property(e => e.CourseId).ValueGeneratedNever();
            entity.Property(e => e.AverageScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CompletionRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.TotalEnrollment).HasDefaultValue(0);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Course).WithOne(p => p.CourseStatistic)
                .HasForeignKey<CourseStatistic>(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CourseStatistic_Course");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentId).HasName("PK__Enrollme__7F68771BDBBD37A2");

            entity.ToTable("Enrollment");

            entity.HasIndex(e => new { e.CourseId, e.StudentId }, "UQ_Enrollment").IsUnique();

            entity.Property(e => e.CompletedDate).HasColumnType("datetime");
            entity.Property(e => e.EnrollDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Progress)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("ACTIVE");

            entity.HasOne(d => d.Course).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Course");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollments)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Enrollment_Student");
        });

        modelBuilder.Entity<EssayResult>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__EssayRes__976902082B06FE7D");

            entity.ToTable("EssayResult");

            entity.HasIndex(e => e.SubmissionId, "UQ_EssayResult").IsUnique();

            entity.Property(e => e.GradedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.TotalScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Submission).WithOne(p => p.EssayResult)
                .HasForeignKey<EssayResult>(d => d.SubmissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EssayResult_Submission");

            entity.HasOne(d => d.Teacher).WithMany(p => p.EssayResults)
                .HasForeignKey(d => d.TeacherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EssayResult_Teacher");
        });

        modelBuilder.Entity<EssaySubmission>(entity =>
        {
            entity.HasKey(e => e.SubmissionId).HasName("PK__EssaySub__449EE1257AFEAD38");

            entity.ToTable("EssaySubmission");

            entity.HasIndex(e => new { e.AssignmentId, e.StudentId }, "UQ_EssaySubmission").IsUnique();

            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("SUBMITTED");
            entity.Property(e => e.SubmittedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Assignment).WithMany(p => p.EssaySubmissions)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EssaySubmission_Assignment");

            entity.HasOne(d => d.Student).WithMany(p => p.EssaySubmissions)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EssaySubmission_Student");
        });

        modelBuilder.Entity<Flashcard>(entity =>
        {
            entity.HasKey(e => e.FlashcardId).HasName("PK__Flashcar__D36F8572D63715F1");

            entity.ToTable("Flashcard");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);

            entity.HasOne(d => d.FlashcardSet).WithMany(p => p.Flashcards)
                .HasForeignKey(d => d.FlashcardSetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Flashcard_Set");
        });

        modelBuilder.Entity<FlashcardImportHistory>(entity =>
        {
            entity.HasKey(e => e.ImportId).HasName("PK__Flashcar__869767EAD89318BF");

            entity.ToTable("FlashcardImportHistory");

            entity.Property(e => e.FailedCards).HasDefaultValue(0);
            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.ImportedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SuccessCards).HasDefaultValue(0);
            entity.Property(e => e.TotalCards).HasDefaultValue(0);

            entity.HasOne(d => d.FlashcardSet).WithMany(p => p.FlashcardImportHistories)
                .HasForeignKey(d => d.FlashcardSetId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardImport_Set");

            entity.HasOne(d => d.ImportedByNavigation).WithMany(p => p.FlashcardImportHistories)
                .HasForeignKey(d => d.ImportedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardImport_User");
        });

        modelBuilder.Entity<FlashcardPractice>(entity =>
        {
            entity.HasKey(e => e.PracticeId).HasName("PK__Flashcar__352A17F2C6D7AB77");

            entity.ToTable("FlashcardPractice");

            entity.HasIndex(e => new { e.FlashcardId, e.StudentId }, "UQ_FlashcardPractice").IsUnique();

            entity.Property(e => e.CorrectCount).HasDefaultValue(0);
            entity.Property(e => e.LastReviewed).HasColumnType("datetime");
            entity.Property(e => e.NextReview).HasColumnType("datetime");
            entity.Property(e => e.ReviewCount).HasDefaultValue(0);

            entity.HasOne(d => d.Flashcard).WithMany(p => p.FlashcardPractices)
                .HasForeignKey(d => d.FlashcardId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardPractice_Flashcard");

            entity.HasOne(d => d.Student).WithMany(p => p.FlashcardPractices)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardPractice_Student");
        });

        modelBuilder.Entity<FlashcardSet>(entity =>
        {
            entity.HasKey(e => e.FlashcardSetId).HasName("PK__Flashcar__5058513C87B1BE2F");

            entity.ToTable("FlashcardSet");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsAigenerated)
                .HasDefaultValue(false)
                .HasColumnName("IsAIGenerated");
            entity.Property(e => e.SetName).HasMaxLength(200);

            entity.HasOne(d => d.Course).WithMany(p => p.FlashcardSets)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardSet_Course");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.FlashcardSets)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlashcardSet_User");
        });

        modelBuilder.Entity<GradeBook>(entity =>
        {
            entity.HasKey(e => e.GradeBookId).HasName("PK__GradeBoo__347A6A863A7E0E1A");

            entity.ToTable("GradeBook");

            entity.HasIndex(e => new { e.StudentId, e.ClassId }, "UQ_GradeBook").IsUnique();

            entity.Property(e => e.AverageScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Gpa)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("GPA");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Class).WithMany(p => p.GradeBooks)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GradeBook_Class");

            entity.HasOne(d => d.Student).WithMany(p => p.GradeBooks)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_GradeBook_Student");
        });

        modelBuilder.Entity<Lesson>(entity =>
        {
            entity.HasKey(e => e.LessonId).HasName("PK__Lesson__B084ACD0B0488AD3");

            entity.ToTable("Lesson");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Duration).HasDefaultValue(0);
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.LessonName).HasMaxLength(200);
            entity.Property(e => e.LessonType).HasMaxLength(30);
            entity.Property(e => e.VideoUrl).HasMaxLength(500);

            entity.HasOne(d => d.Module).WithMany(p => p.Lessons)
                .HasForeignKey(d => d.ModuleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Lesson_Module");
        });

        modelBuilder.Entity<Module>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasName("PK__Module__2B7477A7371E70EA");

            entity.ToTable("Module");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsPublished).HasDefaultValue(false);
            entity.Property(e => e.ModuleName).HasMaxLength(200);

            entity.HasOne(d => d.Course).WithMany(p => p.Modules)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Module_Course");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__20CF2E1291D3752F");

            entity.ToTable("Notification");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NotificationType).HasMaxLength(30);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Sender).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.SenderId)
                .HasConstraintName("FK_Notification_User");
        });

        modelBuilder.Entity<NotificationRecipient>(entity =>
        {
            entity.HasKey(e => e.RecipientId).HasName("PK__Notifica__F0A6024DABE32789");

            entity.ToTable("NotificationRecipient");

            entity.HasIndex(e => new { e.NotificationId, e.UserId }, "UQ_NotificationRecipient").IsUnique();

            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.ReadAt).HasColumnType("datetime");

            entity.HasOne(d => d.Notification).WithMany(p => p.NotificationRecipients)
                .HasForeignKey(d => d.NotificationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recipient_Notification");

            entity.HasOne(d => d.User).WithMany(p => p.NotificationRecipients)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Recipient_User");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Order__C3905BCF5DDABC1B");

            entity.ToTable("Order");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Student).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_User");
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(e => e.OrderDetailId).HasName("PK__OrderDet__D3B9D36C72CEED89");

            entity.ToTable("OrderDetail");

            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Course).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDetail_Course");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderDetails)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OrderDetail_Order");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId).HasName("PK__Payment__9B556A38AFE17772");

            entity.ToTable("Payment");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaidAt).HasColumnType("datetime");
            entity.Property(e => e.PaymentMethod).HasMaxLength(50);
            entity.Property(e => e.PaymentStatus).HasMaxLength(30);
            entity.Property(e => e.TransactionCode).HasMaxLength(100);

            entity.HasOne(d => d.Order).WithMany(p => p.Payments)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Order");
        });

        modelBuilder.Entity<Progress>(entity =>
        {
            entity.HasKey(e => e.ProgressId).HasName("PK__Progress__BAE29CA5F3234002");

            entity.ToTable("Progress");

            entity.HasIndex(e => new { e.EnrollmentId, e.LessonId }, "UQ_Progress").IsUnique();

            entity.Property(e => e.CompletedAt).HasColumnType("datetime");
            entity.Property(e => e.CompletionPercentage)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.IsCompleted).HasDefaultValue(false);
            entity.Property(e => e.LastAccess)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Enrollment).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.EnrollmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Progress_Enrollment");

            entity.HasOne(d => d.Lesson).WithMany(p => p.Progresses)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Progress_Lesson");
        });

        modelBuilder.Entity<Question>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Question__0DC06FAC0D1C1D0D");

            entity.ToTable("Question");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Difficulty).HasMaxLength(20);
            entity.Property(e => e.IsAigenerated)
                .HasDefaultValue(false)
                .HasColumnName("IsAIGenerated");
            entity.Property(e => e.QuestionType).HasMaxLength(30);

            entity.HasOne(d => d.Bank).WithMany(p => p.Questions)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Question_Bank");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Questions)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Question_User");
        });

        modelBuilder.Entity<QuestionBank>(entity =>
        {
            entity.HasKey(e => e.BankId).HasName("PK__Question__AA08CB1386F2DC5E");

            entity.ToTable("QuestionBank");

            entity.Property(e => e.BankName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IsPublic).HasDefaultValue(false);

            entity.HasOne(d => d.Course).WithMany(p => p.QuestionBanks)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionBank_Course");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.QuestionBanks)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuestionBank_User");
        });

        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(e => e.QuizId).HasName("PK__Quiz__8B42AE8EE0BE7B36");

            entity.ToTable("Quiz");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PassingScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.QuizTitle).HasMaxLength(200);
            entity.Property(e => e.ShuffleAnswer).HasDefaultValue(false);
            entity.Property(e => e.ShuffleQuestion).HasDefaultValue(false);

            entity.HasOne(d => d.Assignment).WithMany(p => p.Quizzes)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quiz_Assignment");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Quizzes)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Quiz_User");
        });

        modelBuilder.Entity<QuizAnswer>(entity =>
        {
            entity.HasKey(e => e.QuizAnswerId).HasName("PK__QuizAnsw__375475468992E86C");

            entity.ToTable("QuizAnswer");

            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Attempt).WithMany(p => p.QuizAnswers)
                .HasForeignKey(d => d.AttemptId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizAnswer_Attempt");

            entity.HasOne(d => d.Choice).WithMany(p => p.QuizAnswers)
                .HasForeignKey(d => d.ChoiceId)
                .HasConstraintName("FK_QuizAnswer_Choice");

            entity.HasOne(d => d.Question).WithMany(p => p.QuizAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizAnswer_Question");
        });

        modelBuilder.Entity<QuizAttempt>(entity =>
        {
            entity.HasKey(e => e.AttemptId).HasName("PK__QuizAtte__891A68E6F84ED732");

            entity.ToTable("QuizAttempt");

            entity.Property(e => e.AttemptNumber).HasDefaultValue(1);
            entity.Property(e => e.StartTime).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("IN_PROGRESS");
            entity.Property(e => e.SubmitTime).HasColumnType("datetime");
            entity.Property(e => e.TotalScore).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Quiz).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.QuizId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizAttempt_Quiz");

            entity.HasOne(d => d.Student).WithMany(p => p.QuizAttempts)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizAttempt_Student");
        });

        modelBuilder.Entity<QuizQuestion>(entity =>
        {
            entity.HasKey(e => e.QuizQuestionId).HasName("PK__QuizQues__45E34D3E2369A6FA");

            entity.ToTable("QuizQuestion");

            entity.HasIndex(e => new { e.QuizId, e.QuestionId }, "UQ_QuizQuestion").IsUnique();

            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.Score)
                .HasDefaultValue(1m)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Question).WithMany(p => p.QuizQuestions)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizQuestion_Question");

            entity.HasOne(d => d.Quiz).WithMany(p => p.QuizQuestions)
                .HasForeignKey(d => d.QuizId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_QuizQuestion_Quiz");
        });

        modelBuilder.Entity<Resource>(entity =>
        {
            entity.HasKey(e => e.ResourceId).HasName("PK__Resource__4ED1816F9061BA49");

            entity.ToTable("Resource");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.FileUrl).HasMaxLength(500);
            entity.Property(e => e.ResourceName).HasMaxLength(255);

            entity.HasOne(d => d.Lesson).WithMany(p => p.Resources)
                .HasForeignKey(d => d.LessonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Resource_Lesson");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Review__74BC79CE27BE7F7C");

            entity.ToTable("Review");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Course).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_Course");

            entity.HasOne(d => d.Student).WithMany(p => p.Reviews)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Review_User");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Role__8AFACE1A964C2665");

            entity.ToTable("Role");

            entity.HasIndex(e => e.RoleName, "UQ__Role__8A2B61607DF51A60").IsUnique();

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<Rubric>(entity =>
        {
            entity.HasKey(e => e.RubricId).HasName("PK__Rubric__8F6D078150DAF588");

            entity.ToTable("Rubric");

            entity.Property(e => e.RubricName).HasMaxLength(200);
            entity.Property(e => e.TotalWeight)
                .HasDefaultValue(100m)
                .HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Assignment).WithMany(p => p.Rubrics)
                .HasForeignKey(d => d.AssignmentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rubric_Assignment");
        });

        modelBuilder.Entity<RubricCriterion>(entity =>
        {
            entity.HasKey(e => e.CriterionId).HasName("PK__RubricCr__647C3BB1067E51B2");

            entity.ToTable("RubricCriterion");

            entity.Property(e => e.CriterionName).HasMaxLength(200);
            entity.Property(e => e.DisplayOrder).HasDefaultValue(1);
            entity.Property(e => e.MaxScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Weight).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Rubric).WithMany(p => p.RubricCriteria)
                .HasForeignKey(d => d.RubricId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RubricCriterion_Rubric");
        });

        modelBuilder.Entity<RubricScore>(entity =>
        {
            entity.HasKey(e => e.RubricScoreId).HasName("PK__RubricSc__125909772CA3EDCE");

            entity.ToTable("RubricScore");

            entity.HasIndex(e => new { e.ResultId, e.CriterionId }, "UQ_RubricScore").IsUnique();

            entity.Property(e => e.Comment).HasMaxLength(500);
            entity.Property(e => e.Score).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.Criterion).WithMany(p => p.RubricScores)
                .HasForeignKey(d => d.CriterionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RubricScore_Criterion");

            entity.HasOne(d => d.Result).WithMany(p => p.RubricScores)
                .HasForeignKey(d => d.ResultId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RubricScore_Result");
        });

        modelBuilder.Entity<SubmissionAttachment>(entity =>
        {
            entity.HasKey(e => e.AttachmentId).HasName("PK__Submissi__442C64BEEAC8E78F");

            entity.ToTable("SubmissionAttachment");

            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FileType).HasMaxLength(50);
            entity.Property(e => e.FileUrl).HasMaxLength(500);
            entity.Property(e => e.UploadedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Submission).WithMany(p => p.SubmissionAttachments)
                .HasForeignKey(d => d.SubmissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SubmissionAttachment_Submission");
        });

        modelBuilder.Entity<SystemConfig>(entity =>
        {
            entity.HasKey(e => e.ConfigId).HasName("PK__SystemCo__C3BC335C86C5DD8B");

            entity.ToTable("SystemConfig");

            entity.HasIndex(e => e.ConfigKey, "UQ__SystemCo__4A3067841FE50DEC").IsUnique();

            entity.Property(e => e.ConfigKey).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__User__1788CC4C17BF74CB");

            entity.ToTable("User");

            entity.HasIndex(e => e.Email, "UQ__User__A9D105346F02F14C").IsUnique();

            entity.Property(e => e.Avatar).HasMaxLength(300);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FullName).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(true);
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
