using MediatR;
using MySchool.Application.Contracts;
using MySchool.Domain.Entities;

namespace MySchool.Application.Commands.Fees;

public class GetFeeByIdQueryHandler
    : IRequestHandler<GetFeeByIdQuery, Fee>
{
    private readonly IFeeSercives _feeService;

    public GetFeeByIdQueryHandler(IFeeSercives feeService)
    {
        _feeService = feeService;
    }

    public async Task<Fee> Handle(
        GetFeeByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _feeService.GetFeebyId(request.Id);
    }
}
