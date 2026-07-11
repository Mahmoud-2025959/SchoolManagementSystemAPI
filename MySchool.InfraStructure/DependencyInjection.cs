using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySchool.Application.Common.Interfaces;
using MySchool.Application.Contracts;
using MySchool.Application.Services;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using MySchool.InfraStructure.Reposatories;

namespace MySchool.InfraStructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IApplicationDbContext>(sp =>
                sp.GetRequiredService<AppDbContext>());

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            services.AddScoped<IStudentRepository, StudentRepository>();
            services.AddScoped<IClassRoomRepository, ClassRoomRepository>();
            services.AddScoped<IAssigmentRepository, AssignmentRepository>();
            services.AddScoped<IAssigmentSubmissionRepozaitory, AssigmentSubmissionRepozaitory>();
            services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            services.AddScoped<IFeeRepository, FeeRepository>();
            services.AddScoped<ISubjectRepository, SubjectRepository>();
            services.AddScoped<IGradeRecordRepository, GradeRecordRepository>();
            services.AddScoped<ITimeTableRepository, TimeTableRepository>();
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IGuardianRepository, GuardianRepository>();
            services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
            services.AddScoped<ITeacherRepository, TeacherRepository>();
            services.AddScoped<IApplicationUserManager, ApplicationUserManager>();

            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IClassRoomService, ClassRoomService>();
            services.AddScoped<ISubjectService, SubjectService>();
            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IGradeRecordService, GradeRecordService>();
            services.AddScoped<ITimeTableService, TimeTableService>();
            services.AddScoped<IFeeSercives, FeeServices>();
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<IGuardianService, GuardianService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<IAssigmentSubmissionService, AssigmentSubmissionService>();
            services.AddScoped<IConversationService, ConversationService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITeacherService, TeacherService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IAcademicYearRepository, AcademicYearRepository>();
            services.AddScoped<ISemesterRepository, SemesterRepository>();
            services.AddScoped<IAcademicYearService, AcademicYearService>();

            return services;
        }
    }
}
