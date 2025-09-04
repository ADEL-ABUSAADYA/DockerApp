using DotNetCore.CAP;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.AuthManagement.RegisterUser;
using DockerApp.src.Features.AuthManagement.RegisterUser.Commands;
using DockerApp.src.Features.UserManagement.GetAllUsers;

public class UserDetailsEndpoint : BaseEndpoint<EmptyRequestViewModel, bool>
{
    private readonly ICapPublisher _capPublisher;
    public UserDetailsEndpoint(BaseEndpointParameters<EmptyRequestViewModel> parameters, ICapPublisher capPublisher) : base(parameters)
    {
        _capPublisher = capPublisher;
    }

    [HttpPut]
    public async Task<EndpointResponse<bool>> UserDetails(EmptyRequestViewModel viewmodel)
    {
        var validationResult =  ValidateRequest(viewmodel);
        if (!validationResult.isSuccess)
            return validationResult;
      
        _capPublisher.PublishAsync("test.message", new { Message = "Hello CAP" });

      
        return EndpointResponse<bool>.Success(true);
    }
}
