using MediatR;
using MySchool.Application.Contracts;
using MySchool.Application.DTO.AuthDTO;
using MySchool.Application.Models;

namespace MySchool.Application.Commands.Auth.UpdateProfile;

public class UpdateUserProfileCommandHandler : IRequestHandler<UpdateUserProfileCommand, Result>
{
    private readonly IUserProfileService _userProfileService;

    public UpdateUserProfileCommandHandler(IUserProfileService userProfileService)
    {
        _userProfileService = userProfileService;
    }

    public async Task<Result> Handle(UpdateUserProfileCommand request, CancellationToken cancellationToken)
    {
        var model = new UpdateUserProfileModel
        {
            UserName = request.UserName,
            Email = request.Email,
            ProfilePictureUrl = request.ProfilePictureUrl
        };

        return await _userProfileService.UpdateUserProfileAsync(request.Id, model);
    }
}
