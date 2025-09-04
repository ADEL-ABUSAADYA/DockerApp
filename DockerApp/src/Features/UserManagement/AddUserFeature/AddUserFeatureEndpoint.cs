using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.AuthManagement.LogInUser.Commands;
using DockerApp.src.Filters;

namespace DockerApp.src.Features.UserManagement.AddUserFeature;

public class AddUserFeatureEndpoint : BaseEndpoint<AddUserFeatureRequestViewModel, bool>
{
   public AddUserFeatureEndpoint(BaseEndpointParameters<AddUserFeatureRequestViewModel> parameters) : base(parameters)
   {
   }

   [HttpPost]
   [Authorize]
   [TypeFilter(typeof(CustomizeAuthorizeAttribute), Arguments =new object[] {Feature.AddUserFeature})]
   public async Task<EndpointResponse<bool>>  AddUserFeature(AddUserFeatureRequestViewModel viewmodel)
   {
      var validationResult =  ValidateRequest(viewmodel);
      if (!validationResult.isSuccess)
         return validationResult;
      
      var loginCommand = new LogInUserCommand(viewmodel.Email, viewmodel.Password);
      var logInToken = await _mediator.Send(loginCommand);
      if (!logInToken.isSuccess)
         return EndpointResponse<bool>.Failure(logInToken.errorCode, logInToken.message);
      
      return EndpointResponse<bool>.Success(true);
   }
}
