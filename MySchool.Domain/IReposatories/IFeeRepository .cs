using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Domain.IReposatories
{
    public interface IFeeRepository :IGenericRepository<Fee>
    {
        Task<decimal> GetTotalPaidAmountAsync();
        Task<IEnumerable<Fee>> GetFeesByStudentIdAsync(Guid studentId);
        Task<IEnumerable<Fee>> GetUnpaidByStudentIdAsync(Guid studentId);
        Task<IEnumerable<Fee>> GetPaidByStudentIdAsync(Guid studentId);
        Task<IEnumerable<Fee>> GetByDateRangeAsync(DateTime from, DateTime to);
    }
}
