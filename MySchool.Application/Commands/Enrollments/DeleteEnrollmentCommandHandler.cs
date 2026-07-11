using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Enrollments;

public class DeleteEnrollmentCommandHandler
    : IRequestHandler<DeleteEnrollmentCommand, bool>
{
    private readonly IEnrollmentService _enrollmentService;

    public DeleteEnrollmentCommandHandler(IEnrollmentService enrollmentService)
    {
        _enrollmentService = enrollmentService;
    }

    public async Task<bool> Handle(
        DeleteEnrollmentCommand request,
        CancellationToken cancellationToken)
    {
        return await _enrollmentService.DeleteAsync(request.Id);
    }
}
