using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtpNet;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.AuthManagement.ActivateUser2FA.Commands;
using DockerApp.src.Features.AuthManagement.LogInUser;
using DockerApp.src.Filters;

namespace DockerApp.src.Features.AuthManagement.ActivateUser2FA;


public class Activate2FAQRCodeEndpoint : BaseEndpoint<EmptyRequestViewModel, string>
{
    public Activate2FAQRCodeEndpoint(BaseEndpointParameters<EmptyRequestViewModel> parameters) : base(parameters)
    {
    }
    
    [HttpPost]
    [Authorize]
    [TypeFilter(typeof(CustomizeAuthorizeAttribute), Arguments =new object[] {Feature.ActivateUser2FA})]
    public async Task<EndpointResponse<string>> ActivateUser2FA()
    {
        var activateCommand = await _mediator.Send(new ActivateUser2FAOrchestrator());
        if (!activateCommand.isSuccess)
            return EndpointResponse<string>.Failure(activateCommand.errorCode, activateCommand.message);
        
        return EndpointResponse<string>.Success(activateCommand.data);
    }
}