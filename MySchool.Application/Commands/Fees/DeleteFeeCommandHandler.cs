using MediatR;
using MySchool.Application.Contracts;

namespace MySchool.Application.Commands.Fees;

public class DeleteFeeCommandHandler
    : IRequestHandler<DeleteFeeCommand, Unit>
{
    private readonly IFeeSercives _feeService;

    public DeleteFeeCommandHandler(IFeeSercives feeService)
    {
        _feeService = feeService;
    }

    public async Task<Unit> Handle(
        DeleteFeeCommand request,
        CancellationToken cancellationToken)
    {
        await _feeService.DeleteFee(request.Id);
        return Unit.Value;
    }
}
