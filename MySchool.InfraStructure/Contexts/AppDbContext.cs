using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MySchool.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Contexts
{
    public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ============================
        // ✅ DbSets
        // ============================
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Assigment> Assignments { get; set; }
        public DbSet<AssigmentSubmission> AssignmentSubmissions { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<GradeRecord> GradeRecords { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<ClassRoom> ClassRooms { get; set; }
        public DbSet<TimeTable> Timetables { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Fee> Fees { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<UserSession> UserSessions { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        // ============================
        // ✅ SaveChangesAsync for UpdatedAt
        // ============================
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var modifiedEntries = ChangeTracker.Entries()
                .Where(x => x.State == EntityState.Modified && x.Entity is { });

            foreach (var entry in modifiedEntries)
            {
                var prop = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "UpdatedAt");
                if (prop != null)
                {
                    prop.CurrentValue = DateTime.UtcNow;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }

        // ============================
        // ✅ Relations configuration
        // ============================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ----------------------------
            // Guardian
            // ----------------------------
            modelBuilder.Entity<Guardian>()
                .HasOne(g => g.GuardianUser)
                .WithMany(u => u.Guardians)
                .HasForeignKey(g => g.GuardianUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Guardian>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Guardians)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ----------------------------
            // Conversation & Message
            // ----------------------------
            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.UserOne)
                .WithMany(u => u.ConversationsAsUserOne)
                .HasForeignKey(c => c.UserOneId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.UserTwo)
                .WithMany(u => u.ConversationsAsUserTwo)
                .HasForeignKey(c => c.UserTwoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany(u => u.SentMessages)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Assignment & Submission
            // ----------------------------
            modelBuilder.Entity<Assigment>()
                .HasOne(a => a.Subject)
                .WithMany(s => s.Assignments)
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assigment>()
                .HasOne(a => a.ClassRoom)
                .WithMany(c => c.Assignments)
                .HasForeignKey(a => a.ClassRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assigment>()
                .HasOne(a => a.CreatedBy)
                .WithMany()
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssigmentSubmission>()
                .HasOne(s => s.Student)
                .WithMany(st => st.AssignmentSubmissions)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssigmentSubmission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Grade
            // ----------------------------
            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Subject)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany(s => s.Grades)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Teacher)
                .WithMany(t => t.Grades)
                .HasForeignKey(g => g.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Timetable
            // ----------------------------
            modelBuilder.Entity<TimeTable>()
                .HasOne(t => t.CreatedBy)
                .WithMany(u => u.Timetables)
                .HasForeignKey(t => t.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TimeTable>()
                .HasOne(t => t.ClassRoom)
                .WithMany(c => c.Timetables)
                .HasForeignKey(t => t.ClassRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Fee
            // ----------------------------
            modelBuilder.Entity<Fee>()
                .HasOne(f => f.student)
                .WithMany(s => s.Fees)
                .HasForeignKey(f => f.studentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Fee>()
                .HasOne(f => f.CreatedBy)
                .WithMany()
                .HasForeignKey(f => f.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Attendance
            // ----------------------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.CreatedBy)
                .WithMany()
                .HasForeignKey(a => a.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);

            // ----------------------------
            // Global Restrict
           //----------------------------
            foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}
