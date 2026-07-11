using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO;

namespace MySchool.Application.Commands.Fees;

public class CreateFeeCommandHandler
    : IRequestHandler<CreateFeeCommand, GetAllFeesDTO>
{
    private readonly IFeeSercives _feeService;

    public CreateFeeCommandHandler(IFeeSercives feeService)
    {
        _feeService = feeService;
    }

    public async Task<GetAllFeesDTO> Handle(
        CreateFeeCommand request,
        CancellationToken cancellationToken)
    {
        var fee = await _feeService.CreateFee(request.Dto);
        return new GetAllFeesDTO
        {
            Id = fee.Id,
            CreatedAt = fee.CreatedAt,
            PaidAmount = fee.PaidAmount,
            PaidDate = fee.PaidDate,
            Description = fee.Description,
            StudentId = fee.StudentId,
            CreatedById = fee.CreatedById,
            IsPaid = fee.IsPaid
        };
    }
}
