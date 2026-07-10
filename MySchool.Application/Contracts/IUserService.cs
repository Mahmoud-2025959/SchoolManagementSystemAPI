using MySchool.Application.DTO;
using MySchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<GetAllUsersDTO>> GetAllUsers();
        Task<ApplicationUser> GetUserbyId(Guid id);
        Task<ApplicationUser> CreateUser(CreateNewUserDTO userDto);
        Task<ApplicationUser> UpdateUser(Guid Id,UpdateUserDTO dto);
        Task DeleteUser(Guid id);
    }
}
