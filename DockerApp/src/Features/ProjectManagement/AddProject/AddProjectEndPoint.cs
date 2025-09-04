using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Bcpg.Sig;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.AuthManagement.RegisterUser.Commands;
using DockerApp.src.Features.ProjectManagement.AddProject.Commands;
using DockerApp.src.Filters;
using DockerApp.src.Models;

namespace DockerApp.src.Features.ProjectManagement.AddProject
{
    public class AddProjectEndPoint : BaseEndpoint<RequestAddProjectModel, bool>
    {
        public AddProjectEndPoint(BaseEndpointParameters<RequestAddProjectModel> parameters) : base(parameters)
        {
        }

        [HttpPost]
        // [Authorize]
        // [TypeFilter(typeof(CustomizeAuthorizeAttribute), Arguments =new object[] {Feature.AddProject})]
        public async Task<EndpointResponse<bool>> AddProject(RequestAddProjectModel viewmodel, CancellationToken cancellationToken)
        {
            var validationResult = ValidateRequest(viewmodel);
            if (!validationResult.isSuccess)
                return validationResult;

            var Project = await _mediator.Send(new AddProjectCommand (viewmodel.Title , viewmodel.Descrbition, viewmodel.EndDate), cancellationToken);
            if (!Project.isSuccess)
                return EndpointResponse<bool>.Failure(Project.errorCode, Project.message);

            return EndpointResponse<bool>.Success(true);
        }
    }
}
