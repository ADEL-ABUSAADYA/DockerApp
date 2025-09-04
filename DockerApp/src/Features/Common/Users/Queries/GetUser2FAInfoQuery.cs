using MediatR;
using Microsoft.EntityFrameworkCore;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Features.Common.Users.DTOs;
using DockerApp.src.Models;


namespace DockerApp.src.Features.Common.Users.Queries;
public record GetUser2FAInfoQuery() : IRequest<RequestResult<User2FAInfoDTO>>;

public class GetUser2FAInfoQueryHandler : BaseRequestHandler<GetUser2FAInfoQuery, RequestResult<User2FAInfoDTO>>
{
    private readonly IRepository<User> _repository;
    public GetUser2FAInfoQueryHandler (BaseRequestHandlerParameters parameters, IRepository<User> repository) : base(parameters)
    {
        _repository = repository;
    }

    public override async Task<RequestResult<User2FAInfoDTO>> Handle(GetUser2FAInfoQuery request, CancellationToken cancellationToken)
    {
        var userData  = await _repository.Get(u => u.ID == _userInfo.ID)
            .Select(u => new User2FAInfoDTO(u.TwoFactorAuthEnabled, u.TwoFactorAuthsecretKey)).FirstOrDefaultAsync();
        
        if (userData is null)
        {
            return RequestResult<User2FAInfoDTO>.Failure(ErrorCode.UserNotFound, "please login again");
        }
        return RequestResult<User2FAInfoDTO>.Success(userData);
    }
}