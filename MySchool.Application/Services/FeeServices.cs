using MySchool.Application.Contracts;
using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using MySchool.Domain.IReposatories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Services
{
    public class FeeServices : IFeeSercives
    {
        private readonly IGenericRepository<Fee> _repository;
        private readonly IFeeRepository _feeRepository;

        public FeeServices(IGenericRepository<Fee> repository,IFeeRepository feeRepository)
        {
            _repository = repository;
            _feeRepository = feeRepository;
        }

        public async Task<Fee> CreateFee(CreateNewFeeDTO userDto)
        {
            var NewFee = new Fee
            {
                PaidAmount= userDto.PaidAmount,
                PaidDate= userDto.PaidDate,
                Description = userDto.Description ?? "No description",
                studentId = userDto.StudentId,
                CreatedById = userDto.CreatedById,
                Created_at = DateTime.Now,
                Updated_at = DateTime.Now,
                IsPaid = userDto.PaidAmount > 0 ? true : false


            }; 
            await _repository.AddAsync(NewFee);
            await _repository.SaveChangesAsync();
            return NewFee;
        }

        public async Task DeleteFee(Guid id)
        {
            var deletedFee = await _repository.GetByIdAsync(id);
            if (deletedFee == null)
            {
                throw new ArgumentException("Not Found");
            }
             await _repository.RemoveAsync(deletedFee);
            await _repository.SaveChangesAsync();
            return;
        }

        public async Task<IEnumerable<GetAllFeesDTO>> GetAllFees()
        {
            var Recall = await _repository.GetAllAsync();
            List<GetAllFeesDTO> dTOs = new List<GetAllFeesDTO>();
            foreach (var f in Recall)
            {
                var dto = new GetAllFeesDTO
                {
                    Id = f.Id,
                    CreatedById = f.CreatedById,
                    CreatedByUserName = f.CreatedBy.UserName,
                    Created_at = DateTime.Now,
                    Description = f.Description ?? "No Description",
                    PaidAmount = f.PaidAmount,
                    PaidDate = f.PaidDate,
                    StudentId = f.studentId,
                    StudentName = f.student.FullName,
                    Updated_at = f.Updated_at,
                    IsPaid = f.IsPaid,



                };dTOs.Add(dto);
            }
            return dTOs;
        }

        

        public async Task<Fee> GetFeebyId(Guid id)
        {
            var Recall = await _repository.GetByIdAsync(id);
            if (Recall == null)
                throw new ArgumentException("Not Found");
            return Recall;
        }

        public async Task<IEnumerable<Fee>> GetFeesByStudentIdAsync(Guid studentId)
        {
           var Recall = await _feeRepository.GetFeesByStudentIdAsync(studentId);
            if (Recall == null)
                throw new ArgumentException("Not Found");
            return Recall;
        }

        public async Task<decimal> GetTotalPaidAmountAsync()
        {
            var Result = await _feeRepository.GetTotalPaidAmountAsync();
            if (Result <= 0)
                throw new ArgumentException("No fees were paid.");
            return Result;
        }

        public async Task<Fee> UpdateFee(Guid Id,UpdateFeeDTO dto)
        {
          
            var ExcittngFee = await _repository.GetByIdAsync(Id);
            if (ExcittngFee == null)
            throw new ArgumentException("Not Found");
            ExcittngFee.Id = Id;
            ExcittngFee.PaidDate = dto.PaidDate;
            ExcittngFee.PaidAmount = dto.PaidAmount;
            ExcittngFee.Description = dto.Description;
            ExcittngFee.studentId= dto.StudentId;
            ExcittngFee.CreatedById = dto.CreatedById;
            ExcittngFee.Updated_at = DateTime.UtcNow;
            ExcittngFee.IsPaid = dto.PaidAmount > 0 ? true : false;

            await _repository.UpdateAsync(ExcittngFee);
            await _repository.SaveChangesAsync();
            return ExcittngFee;

            
        }
    }
}
