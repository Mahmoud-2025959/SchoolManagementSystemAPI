using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IFeeSercives 
    {
       
        Task<decimal> GetTotalPaidAmountAsync();
        Task<IEnumerable<Fee>> GetFeesByStudentIdAsync(Guid studentId);
        Task<IEnumerable<GetAllFeesDTO>> GetAllFees();
        Task<Fee> GetFeebyId(Guid id);
        Task<Fee> CreateFee(CreateNewFeeDTO userDto);
        Task<Fee> UpdateFee(Guid Id,UpdateFeeDTO dto);
        Task DeleteFee(Guid id);
    }
}
