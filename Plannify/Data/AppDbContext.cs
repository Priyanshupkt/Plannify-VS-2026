using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Plannify.Models;
namespace Plannify.Data
{
    /// <summary>
    /// Main database context for Faculty TimeGrid application
    /// Extends IdentityDbContext to support ASP.NET Identity authentication
    /// Uses Code-First approach with Fluent API for complex relationships
    /// </summary>
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet declarations - expose entities as queryable collections

        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<Batch> Batches => Set<Batch>();
        public DbSet<TimetableVersion> TimetableVersions => Set<TimetableVersion>();
        public DbSet<TimetableSlot> TimetableSlots => Set<TimetableSlot>();
        public DbSet<GeneratedSchedule> GeneratedSchedules => Set<GeneratedSchedule>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========== TEACHER CONFIGURATION ==========

            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.ToTable("Teachers");
                entity.HasKey(t => t.TeacherId);

                // Unique index on Initials - enforced at DB level
                entity.HasIndex(t => t.Initials)
                    .IsUnique()
                    .HasDatabaseName("IX_Teachers_Initials");

                // Index on IdentityUserId for quick lookups
                entity.HasIndex(t => t.IdentityUserId)
                    .HasDatabaseName("IX_Teachers_IdentityUserId");

                // Index on IsActive for filtered queries
                entity.HasIndex(t => t.IsActive)
                    .HasDatabaseName("IX_Teachers_IsActive");

                // Configure relationship with TimetableSlots
                // Cascade delete OFF - set TeacherId to NULL when teacher deleted
                entity.HasMany(t => t.Slots)
                    .WithOne(s => s.Teacher)
                    .HasForeignKey(s => s.TeacherId)
                    .OnDelete(DeleteBehavior.SetNull);

                // Configure relationship with GeneratedSchedules
                // Cascade delete OFF - preserve historical records
                entity.HasMany(t => t.GeneratedSchedules)
                    .WithOne(g => g.Teacher)
                    .HasForeignKey(g => g.ReferenceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== SUBJECT CONFIGURATION ==========

            modelBuilder.Entity<Subject>(entity =>
            {
                entity.ToTable("Subjects");
                entity.HasKey(s => s.SubjectId);

                // Unique index on SubjectCode - enforced at DB level
                entity.HasIndex(s => s.SubjectCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Subjects_SubjectCode");

                // Index on Department for filtered queries
                entity.HasIndex(s => s.Department)
                    .HasDatabaseName("IX_Subjects_Department");

                // Index on IsActive
                entity.HasIndex(s => s.IsActive)
                    .HasDatabaseName("IX_Subjects_IsActive");

                // Store enum as integer
                entity.Property(s => s.SubjectType)
                    .HasConversion<int>();

                // Configure relationship with TimetableSlots
                // Cascade delete OFF - set SubjectId to NULL when subject deleted
                entity.HasMany(s => s.Slots)
                    .WithOne(slot => slot.Subject)
                    .HasForeignKey(slot => slot.SubjectId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ========== BATCH CONFIGURATION ==========

            modelBuilder.Entity<Batch>(entity =>
            {
                entity.ToTable("Batches");
                entity.HasKey(b => b.BatchId);

                // Unique index on BatchName - enforced at DB level
                entity.HasIndex(b => b.BatchName)
                    .IsUnique()
                    .HasDatabaseName("IX_Batches_BatchName");

                // Index on Department
                entity.HasIndex(b => b.Department)
                    .HasDatabaseName("IX_Batches_Department");

                // Index on AcademicYear + Semester for version queries
                entity.HasIndex(b => new { b.AcademicYear, b.Semester })
                    .HasDatabaseName("IX_Batches_AcademicYear_Semester");

                // Index on IsActive
                entity.HasIndex(b => b.IsActive)
                    .HasDatabaseName("IX_Batches_IsActive");

                // Configure relationship with TimetableSlots
                // Cascade delete ON - delete slots when batch deleted
                entity.HasMany(b => b.Slots)
                    .WithOne(s => s.Batch)
                    .HasForeignKey(s => s.BatchId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure relationship with GeneratedSchedules
                // Cascade delete OFF - preserve historical records
                entity.HasMany(b => b.GeneratedSchedules)
                    .WithOne(g => g.Batch)
                    .HasForeignKey(g => g.ReferenceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== TIMETABLE VERSION CONFIGURATION ==========

            modelBuilder.Entity<TimetableVersion>(entity =>
            {
                entity.ToTable("TimetableVersions");
                entity.HasKey(v => v.VersionId);

                // Index on AcademicYear + Semester + VersionNumber for quick lookups
                entity.HasIndex(v => new { v.AcademicYear, v.Semester, v.VersionNumber })
                    .IsUnique()
                    .HasDatabaseName("IX_TimetableVersions_AcademicYear_Semester_Version");

                // Index on IsActive - critical for finding current version
                entity.HasIndex(v => v.IsActive)
                    .HasDatabaseName("IX_TimetableVersions_IsActive");

                // Configure relationship with TimetableSlots
                // Cascade delete ON - delete slots when version deleted
                entity.HasMany(v => v.Slots)
                    .WithOne(s => s.Version)
                    .HasForeignKey(s => s.VersionId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure relationship with GeneratedSchedules
                // Cascade delete OFF - preserve historical records even if version deleted
                entity.HasMany(v => v.GeneratedSchedules)
                    .WithOne(g => g.Version)
                    .HasForeignKey(g => g.VersionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ========== TIMETABLE SLOT CONFIGURATION ==========

            modelBuilder.Entity<TimetableSlot>(entity =>
            {
                entity.ToTable("TimetableSlots");
                entity.HasKey(s => s.SlotId);

                // Composite index for finding teacher's schedule
                entity.HasIndex(s => new { s.TeacherId, s.VersionId, s.Day, s.IsDeleted })
                    .HasDatabaseName("IX_TimetableSlots_Teacher_Version_Day");

                // Composite index for finding batch's schedule
                entity.HasIndex(s => new { s.BatchId, s.VersionId, s.Day, s.IsDeleted })
                    .HasDatabaseName("IX_TimetableSlots_Batch_Version_Day");

                // Index on VersionId for version-wide queries
                entity.HasIndex(s => s.VersionId)
                    .HasDatabaseName("IX_TimetableSlots_VersionId");

                // Index on IsDeleted for soft delete filtering
                entity.HasIndex(s => s.IsDeleted)
                    .HasDatabaseName("IX_TimetableSlots_IsDeleted");

                // Store DayOfWeek as integer (0-6)
                entity.Property(s => s.Day)
                    .HasConversion<int>();

                // Relationships configured in parent entities (Teacher, Subject, Batch, Version)
            });

            // ========== GENERATED SCHEDULE CONFIGURATION ==========

            modelBuilder.Entity<GeneratedSchedule>(entity =>
            {
                entity.ToTable("GeneratedSchedules");
                entity.HasKey(g => g.ScheduleId);

                // Index for finding schedules by version
                entity.HasIndex(g => g.VersionId)
                    .HasDatabaseName("IX_GeneratedSchedules_VersionId");

                // Index for finding schedules by type and reference
                entity.HasIndex(g => new { g.GeneratedForType, g.ReferenceId })
                    .HasDatabaseName("IX_GeneratedSchedules_Type_Reference");

                // Index on GeneratedOn for chronological queries
                entity.HasIndex(g => g.GeneratedOn)
                    .HasDatabaseName("IX_GeneratedSchedules_GeneratedOn");

                // Relationships configured in parent entities (Version, Teacher, Batch)
            });

            // ========== AUDIT LOG CONFIGURATION ==========

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.ToTable("AuditLogs");
                entity.HasKey(a => a.LogId);

                // Index for querying by entity
                entity.HasIndex(a => new { a.EntityType, a.EntityId })
                    .HasDatabaseName("IX_AuditLogs_EntityType_EntityId");

                // Index for querying by user
                entity.HasIndex(a => a.PerformedBy)
                    .HasDatabaseName("IX_AuditLogs_PerformedBy");

                // Index for chronological queries
                entity.HasIndex(a => a.Timestamp)
                    .HasDatabaseName("IX_AuditLogs_Timestamp");

                // Index for filtering by action type
                entity.HasIndex(a => a.ActionType)
                    .HasDatabaseName("IX_AuditLogs_ActionType");

                // No foreign key relationships - intentionally decoupled
            });
        }

        /// <summary>
        /// Override SaveChanges to automatically update timestamps
        /// </summary>
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        /// <summary>
        /// Override SaveChangesAsync to automatically update timestamps
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Automatically set UpdatedOn timestamp for modified entities
        /// </summary>
        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                if (entry.Entity is Teacher teacher)
                    teacher.UpdatedOn = DateTime.UtcNow;
                else if (entry.Entity is Subject subject)
                    subject.UpdatedOn = DateTime.UtcNow;
                else if (entry.Entity is Batch batch)
                    batch.UpdatedOn = DateTime.UtcNow;
                else if (entry.Entity is TimetableSlot slot)
                    slot.UpdatedOn = DateTime.UtcNow;
            }
        }
    }
}