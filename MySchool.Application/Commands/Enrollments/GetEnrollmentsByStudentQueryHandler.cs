using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class GetEnrollmentsByStudentQueryHandler
    : IRequestHandler<GetEnrollmentsByStudentQuery, IEnumerable<EnrollmentDto>>
{
    private readonly IEnrollmentService _enrollmentService;

    public GetEnrollmentsByStudentQueryHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<IEnumerable<EnrollmentDto>> Handle(
        GetEnrollmentsByStudentQuery request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.GetByStudentIdAsync(request.StudentId);
    }
}
