using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Subjects;

public class GetAllSubjectsQueryHandler
    : IRequestHandler<GetAllSubjectsQuery, IEnumerable<GetSubjectDto>>
{
    private readonly ISubjectService _subjectService;

    public GetAllSubjectsQueryHandler(ISubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    public async Task<IEnumerable<GetSubjectDto>> Handle(
        GetAllSubjectsQuery request,
        CancellationToken cancellationToken)
    {
        return await _subjectService.GetAllAsync();
    }
}
