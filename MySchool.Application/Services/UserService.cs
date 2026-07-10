using Microsoft.Extensions.Logging;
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
    public class UserService : IUserService
    {
        private readonly IGenericRepository<ApplicationUser> _repository;

        public UserService(IGenericRepository<ApplicationUser> repository)
        {
            _repository = repository;
        }
        public async Task<ApplicationUser> CreateUser(CreateNewUserDTO userDto)
        {
            var user = new ApplicationUser
            {
                Id = userDto.Id,
                UserName = userDto.UserName,    
                Email = userDto.Email,
                address = userDto.Address,
                CreatedAt = userDto.CreatedAt,
                DOB = userDto.DOB,
                Gender = userDto.Gender,
                LastActiveTime = userDto.LastActiveTime,
                NationalId = userDto.NationalId,
                PasswordHash = userDto.PasswordHash,
                Role= userDto.Role,
                PhoneNumber= userDto.PhoneNumber,
                UpdatedAt = userDto.UpdatedAt,                
            };
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();
            return user;
        }

        public async Task DeleteUser(Guid id)
        {
           var DeletedUser = await _repository.GetByIdAsync(id);
            if (DeletedUser != null)
            {
                 await _repository.RemoveAsync(DeletedUser);
                await _repository.SaveChangesAsync();
                return;
            }
            else
            {
                throw new Exception($"This User With id{id} Not Found");
            }
        }

        public async Task<IEnumerable<GetAllUsersDTO>> GetAllUsers()
        {
            var REcall = await _repository.GetAllAsync();
            List<GetAllUsersDTO> users = new List<GetAllUsersDTO>();
            if(REcall != null)
            {
                
                foreach (var user in REcall)
                {
                    GetAllUsersDTO usersDTO = new GetAllUsersDTO
                    {
                        Id = user.Id,
                        Email = user.Email,
                        LastActiveTime = user.LastActiveTime,
                        PhoneNumber = user.PhoneNumber,
                        Role = user.Role,
                        UpdatedAt= user.UpdatedAt,
                        UserName = user.UserName,
                        
                    }; 
                    users.Add(usersDTO);
                }

            }
            return users;
        }

        public async Task<ApplicationUser> GetUserbyId(Guid id)
        {
           var Recall = await _repository.GetByIdAsync(id);
            if (Recall == null)
            {
                throw new ArgumentException("Not Found");
            }
            return Recall;

        }

        public async Task<ApplicationUser> UpdateUser(Guid Id,UpdateUserDTO dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));
            var UpdatedUser = await GetUserbyId(Id);
            if (UpdatedUser == null)
                throw new ArgumentNullException(nameof(UpdatedUser));

            UpdatedUser.UserName = dto.UserName;
            UpdatedUser.Role = dto.Role;
            UpdatedUser.PasswordHash = dto.PasswordHash;
            UpdatedUser.Email = dto.Email;
            UpdatedUser.Gender = dto.Gender;
            UpdatedUser.DOB = dto.DOB;
            UpdatedUser.NationalId = dto.NationalId;
            UpdatedUser.address = dto.Address;
            UpdatedUser.PhoneNumber = dto.PhoneNumber;
            UpdatedUser.CreatedAt = dto.CreatedAt;
            UpdatedUser.UpdatedAt = dto.UpdatedAt;
            UpdatedUser.LastActiveTime = dto.LastActiveTime;
            await _repository.RemoveAsync(UpdatedUser);
            await _repository.SaveChangesAsync();
            return UpdatedUser;
        }
    }
}
