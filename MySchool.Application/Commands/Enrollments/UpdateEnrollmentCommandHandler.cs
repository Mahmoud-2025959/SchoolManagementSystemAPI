using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Enrollments;

public class UpdateEnrollmentCommandHandler
    : IRequestHandler<UpdateEnrollmentCommand, EnrollmentDto>
{
    private readonly IEnrollmentService _enrollmentService;

    public UpdateEnrollmentCommandHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<EnrollmentDto> Handle(
        UpdateEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.UpdateAsync(request.Id, request.Dto);
    }
}
