using Microsoft.EntityFrameworkCore;
using MySchool.Domain.Entities;

namespace MySchool.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Student> Students { get; }
        DbSet<Teacher> Teachers { get; }
        DbSet<ClassRoom> ClassRooms { get; }
        DbSet<Subject> Subjects { get; }
        DbSet<Enrollment> Enrollments { get; }
        DbSet<Attendance> Attendances { get; }
        DbSet<Assigment> Assignments { get; }
        DbSet<AssigmentSubmission> AssignmentSubmissions { get; }
        DbSet<Grade> Grades { get; }
        DbSet<GradeRecord> GradeRecords { get; }
        DbSet<Fee> Fees { get; }
        DbSet<TimeTable> Timetables { get; }
        DbSet<Guardian> Guardians { get; }
        DbSet<Announcement> Announcements { get; }
        DbSet<Conversation> Conversations { get; }
        DbSet<Message> Messages { get; }
        DbSet<RefreshToken> RefreshTokens { get; }
        DbSet<UserSession> UserSessions { get; }
        DbSet<ApplicationUser> Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
