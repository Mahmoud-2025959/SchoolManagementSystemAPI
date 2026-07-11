using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class GetEnrollmentsByClassRoomQueryHandler
    : IRequestHandler<GetEnrollmentsByClassRoomQuery, IEnumerable<EnrollmentDto>>
{
    private readonly IEnrollmentService _enrollmentService;

    public GetEnrollmentsByClassRoomQueryHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<IEnumerable<EnrollmentDto>> Handle(
        GetEnrollmentsByClassRoomQuery request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.GetByClassRoomIdAsync(request.ClassRoomId);
    }
}
