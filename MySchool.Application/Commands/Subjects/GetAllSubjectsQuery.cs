using MediatR;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Subjects;

public record GetAllSubjectsQuery : IRequest<IEnumerable<GetSubjectDto>>;
