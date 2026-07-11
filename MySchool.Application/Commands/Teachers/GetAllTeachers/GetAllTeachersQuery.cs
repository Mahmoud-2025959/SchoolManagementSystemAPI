using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Teachers.GetAllTeachers
{
    public record GetAllTeachersQuery() : IRequest<IEnumerable<TeacherDto>>;

    public class GetAllTeachersQueryHandler : IRequestHandler<GetAllTeachersQuery, IEnumerable<TeacherDto>>
    {
        private readonly ITeacherService _teacherService;

        public GetAllTeachersQueryHandler(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public async Task<IEnumerable<TeacherDto>> Handle(GetAllTeachersQuery request, CancellationToken cancellationToken)
        {
            return await _teacherService.GetAllAsync();
        }
    }
}
