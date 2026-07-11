using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using MySchool.InfraStructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.InfraStructure.Reposatories
{
    
    public class FeeRepository : GenericRepository<Fee>, IFeeRepository
    {
        private readonly IGenericRepository<Fee> repository;

        public FeeRepository(AppDbContext context,IGenericRepository<Fee> repository,ILogger<FeeRepository> logger)
            : base(context,logger) 
        {
            this.repository = repository;
        }

       
        public async Task<decimal> GetTotalPaidAmountAsync()
        {
            var Result= await _context.Fees.SumAsync(f => f.PaidAmount);
            return Result;
        }

     
        public async Task<IEnumerable<Fee>> GetFeesByStudentIdAsync(Guid StudentId)
        {
            return await _context.Fees
                .Where(f => f.StudentId == StudentId)
                .Include(f => f.Student) 
                .ToListAsync();
        }

        
        public async Task<IEnumerable<Fee>> GetAllFeesWithDetailsAsync()
        {
            return await _context.Fees
                .Include(f => f.Student)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fee>> GetByStudentIdAsync(Guid StudentId)
        {
            return await _context.Fees
                .Where(f => f.StudentId == StudentId)
                .Include(f => f.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fee>> GetUnpaidByStudentIdAsync(Guid StudentId)
        {
            return await _context.Fees
                .Where(f => f.StudentId == StudentId && !f.IsPaid)
                .Include(f => f.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fee>> GetPaidByStudentIdAsync(Guid StudentId)
        {
            return await _context.Fees
                .Where(f => f.StudentId == StudentId && f.IsPaid)
                .Include(f => f.CreatedBy)
                .ToListAsync();
        }

        public async Task<IEnumerable<Fee>> GetByDateRangeAsync(DateTime from, DateTime to)
        {
            return await _context.Fees
                .Where(f => f.PaidDate >= from && f.PaidDate <= to)
                .Include(f => f.Student)
                .Include(f => f.CreatedBy)
                .ToListAsync();
        }
    }
    
}
