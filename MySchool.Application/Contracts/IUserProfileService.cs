using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.Contracts
{
    public interface IUserProfileService
    {

        Task<Result> UpdateUserProfileAsync(Guid UserId,UpdateUserProfileModel model);
        Task<Result> RequestDeleteAsync(Guid userId);
        Task<Result<int>> DeleteExpiredRequestsAsync(); // Used by background service
        Task<Result<UserProfileResponse>> GetUserProfileAsync(Guid userId);

    }
}
