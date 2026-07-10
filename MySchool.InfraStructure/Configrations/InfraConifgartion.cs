using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using MySchool.InfraStructure.Reposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Configrations
{
    public static class InfraConifgartion
    {
        public static IServiceCollection AddInfraConfiguration(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options=>
               options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));



            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped(typeof(IFeeRepository), typeof(FeeRepository));
            services.AddScoped(typeof(IStudentRepository), typeof(StudentRepository));
            services.AddScoped(typeof(IAssigmentSubmissionRepozaitory), typeof(AssigmentSubmissionRepozaitory));
            services.AddScoped(typeof(IClassRoomRepository), typeof(ClassRoomRepository));
            services.AddScoped(typeof(IAttendanceRepository), typeof(AttendanceRepository));
            services.AddScoped<IApplicationUserManager, ApplicationUserManager>();
            services.AddScoped<IAssigmentRepository, AssignmentRepository>();
            services.AddScoped<ISubjectRepository, SubjectRepository>();
            services.AddScoped<IGradeRecordRepository, GradeRecordRepository>();
            services.AddScoped<ITimeTableRepository, TimeTableRepository>();
            services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            services.AddScoped<IConversationRepository, ConversationRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IGuardianRepository, GuardianRepository>();

            return services;
        }
    }
}
