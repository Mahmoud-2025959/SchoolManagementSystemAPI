using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Assignments;

public class GetAllAssignmentsQueryHandler
    : IRequestHandler<GetAllAssignmentsQuery, IEnumerable<AssignmentDto>>
{
    private readonly IAssignmentService _assignmentService;

    public GetAllAssignmentsQueryHandler(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    public async Task<IEnumerable<AssignmentDto>> Handle(
        GetAllAssignmentsQuery request,
        CancellationToken cancellationToken)
    {
        return await _assignmentService.GetAllAsync();
    }
}
