using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.TimeTable;

public class GetAllTimeTablesQueryHandler
    : IRequestHandler<GetAllTimeTablesQuery, IEnumerable<GetTimeTableDto>>
{
    private readonly ITimeTableService _timeTableService;

    public GetAllTimeTablesQueryHandler(ITimeTableService timeTableService)
    {
        _timeTableService = timeTableService;
    }

    public async Task<IEnumerable<GetTimeTableDto>> Handle(
        GetAllTimeTablesQuery request,
        CancellationToken cancellationToken)
    {
        return await _timeTableService.GetAllAsync();
    }
}
