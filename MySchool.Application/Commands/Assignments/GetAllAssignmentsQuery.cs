using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Assignments;

public class GetAllAssignmentsQuery : IRequest<IEnumerable<AssignmentDto>>
{
}
