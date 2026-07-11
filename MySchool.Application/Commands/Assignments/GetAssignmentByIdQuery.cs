using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Assignments;

public class GetAssignmentByIdQuery : IRequest<AssignmentDto?>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
}
