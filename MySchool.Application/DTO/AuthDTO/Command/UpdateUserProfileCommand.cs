using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MySchool.Application.DTO.AuthDTO.Command
{
    public record UpdateUserProfileCommand(Guid id,UpdateUserProfileModel Model) : IRequest<Result>;

    public class UpdateUserProfileHandler : IRequestHandler<UpdateUserProfileCommand, Result>
    {
        private readonly IUserProfileService _userService;

        public UpdateUserProfileHandler(IUserProfileService userService)
        {
            _userService = userService;
        }

        public async Task<Result> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
        {
            return await _userService.UpdateUserProfileAsync(request.id,request.Model);
        }
    }
}
