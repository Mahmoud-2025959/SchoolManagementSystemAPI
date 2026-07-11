using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Fees;

public class GetAllFeesQueryHandler
    : IRequestHandler<GetAllFeesQuery, IEnumerable<GetAllFeesDTO>>
{
    private readonly IFeeSercives _feeService;

    public GetAllFeesQueryHandler(IFeeSercives feeService)
    {
        _feeService = feeService;
    }

    public async Task<IEnumerable<GetAllFeesDTO>> Handle(
        GetAllFeesQuery request,
        CancellationToken cancellationToken)
    {
        return await _feeService.GetAllFees();
    }
}
