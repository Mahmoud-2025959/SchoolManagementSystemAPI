using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class GetAllEnrollmentsQueryHandler
    : IRequestHandler<GetAllEnrollmentsQuery, IEnumerable<EnrollmentDto>>
{
    private readonly IEnrollmentService _enrollmentService;

    public GetAllEnrollmentsQueryHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<IEnumerable<EnrollmentDto>> Handle(
        GetAllEnrollmentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.GetAllAsync();
    }
}
