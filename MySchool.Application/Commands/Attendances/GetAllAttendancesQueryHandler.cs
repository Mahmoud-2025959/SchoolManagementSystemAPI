using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Attendances;

public class GetAllAttendancesQueryHandler
    : IRequestHandler<GetAllAttendancesQuery, IEnumerable<GetAttendanceDto>>
{
    private readonly IAttendanceService _attendanceService;

    public GetAllAttendancesQueryHandler(IAttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    public async Task<IEnumerable<GetAttendanceDto>> Handle(
        GetAllAttendancesQuery request,
        CancellationToken cancellationToken)
    {
        return await _attendanceService.GetAllAsync();
    }
}
