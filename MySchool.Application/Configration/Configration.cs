using Microsoft.Extensions.DependencyInjection;
using MySchool.Application.Contracts;
using MySchool.Application.Services;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Reposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Configration
{
    public static class Configration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // addScoped For any services
            services.AddScoped<IUserService,UserService> ();
            services.AddScoped<IFeeSercives, FeeServices>();
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<IAssigmentSubmissionService, AssigmentSubmissionService>();
            services.AddScoped<IAttendanceService, AttendanceService>();
            services.AddScoped<IClassRoomService, ClassRoomService>();
            services.AddScoped<IAssignmentService, AssignmentService>();
            services.AddScoped<ISubjectService, SubjectService>();
            services.AddScoped<IGradeRecordService, GradeRecordService>();
            services.AddScoped<ITimeTableService, TimeTableService>();
            services.AddScoped<IAnnouncementService, AnnouncementService>();
            services.AddScoped<IConversationService, ConversationService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITokenService ,TokenService >();
            services.AddScoped<IUserProfileService , UserProfileService>();
            services.AddScoped<IGuardianService , GuardianService>();



            return services;
        }
    }
}
