using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.Common.Users.DTOs;
using DockerApp.src.Features.AuthManagement.LogInUser.Commands;
using DockerApp.src.Features.AuthManagement.RegisterUser.Commands;


namespace DockerApp.src.Features.AuthManagement.LogInUser;

public class LogInUserEndpoint : BaseEndpoint<LogInUserRequestViewModel, LoginResponeViewModel>
{
   public LogInUserEndpoint(BaseEndpointParameters<LogInUserRequestViewModel> parameters) : base(parameters)
   {
   }

   [HttpPost]
   public async Task<EndpointResponse<LoginResponeViewModel>> LogInUser(LogInUserRequestViewModel viewmodel)
   {
      var validationResult =  ValidateRequest(viewmodel);
      if (!validationResult.isSuccess)
         return validationResult;

      
      var logInToken = await _mediator.Send(new LogInUserCommand(viewmodel.Email, viewmodel.Password));
      if (!logInToken.isSuccess)
         return EndpointResponse<LoginResponeViewModel>.Failure(logInToken.errorCode, logInToken.message);
      
      return EndpointResponse<LoginResponeViewModel>.Success(new LoginResponeViewModel(Token: logInToken.data.LogInToken, TokenWith2FA: logInToken.data.TokenWith2FA));
   }
}
