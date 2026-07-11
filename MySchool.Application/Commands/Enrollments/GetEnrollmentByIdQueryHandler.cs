using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class GetEnrollmentByIdQueryHandler
    : IRequestHandler<GetEnrollmentByIdQuery, EnrollmentDto>
{
    private readonly IEnrollmentService _enrollmentService;

    public GetEnrollmentByIdQueryHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<EnrollmentDto> Handle(
        GetEnrollmentByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.GetByIdAsync(request.Id);
    }
}
