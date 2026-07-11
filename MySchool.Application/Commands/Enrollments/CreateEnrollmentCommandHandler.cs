using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class CreateEnrollmentCommandHandler
    : IRequestHandler<CreateEnrollmentCommand, EnrollmentDto>
{
    private readonly IEnrollmentService _enrollmentService;

    public CreateEnrollmentCommandHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<EnrollmentDto> Handle(
        CreateEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.CreateAsync(request.Dto);
    }
}
