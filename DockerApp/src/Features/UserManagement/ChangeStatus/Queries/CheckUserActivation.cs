using MediatR;
using Microsoft.EntityFrameworkCore;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Features.Common.Pagination;
using DockerApp.src.Models;

namespace DockerApp.src.Features.UserManagement.ChangeStatus.Queries;

public record CheckUserActivation(int PageNumber , int PageSize) : IRequest<RequestResult<bool>>;

public class CheckUserActivationHandler : BaseRequestHandler<CheckUserActivation, RequestResult<bool>>
{
    private readonly IRepository<User> _repository;
    public CheckUserActivationHandler(BaseRequestHandlerParameters parameters, IRepository<User> repository) : base(parameters)
    {
        _repository = repository;
    }

    public override Task<RequestResult<bool>> Handle(CheckUserActivation request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}