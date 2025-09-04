using MediatR;
using Microsoft.EntityFrameworkCore;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Features.Common.Users.DTOs;
using DockerApp.src.Features.AuthManagement.LogInUser;
using DockerApp.src.Models;

namespace DockerApp.src.Features.AuthManagement.ChangePassword.Queries;

public record GetPasswordByIDQuery () : IRequest<RequestResult<string>>;

public class GetPasswordByIDQueryHandler : BaseRequestHandler<GetPasswordByIDQuery, RequestResult<string>>
{
    private readonly IRepository<User> _repository;
    public GetPasswordByIDQueryHandler(BaseRequestHandlerParameters parameters, IRepository<User> repository) : base(parameters)
    {
        _repository = repository;
    }

    public override async Task<RequestResult<string>> Handle(GetPasswordByIDQuery request, CancellationToken cancellationToken)
    {
        var password = await _repository.Get(u => u.ID == _userInfo.ID).Select(u => u.Password).FirstOrDefaultAsync();
        
        if (string.IsNullOrWhiteSpace(password))
            return RequestResult<string>.Failure(ErrorCode.PasswordTokenNotMatch, "Password Token Not Match");

        return RequestResult<string>.Success(password);


    }
}

