using MediatR;
using Microsoft.Data.SqlClient;
using System.Reflection.Metadata.Ecma335;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Behaviors;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Features.ProjectManagement.AddProject.Queries;
using DockerApp.src.Models;

namespace DockerApp.src.Features.ProjectManagement.AddProject.Commands
{
    public record AddProjectCommand(string Title , string Describtion, DateTime EndDate) : IRequest<RequestResult<bool>>, ICommand;


    public class AddProjectCommandHandler : BaseRequestHandler<AddProjectCommand, RequestResult<bool>>
    {
        private readonly IRepository<Project> _repository;
        public AddProjectCommandHandler(BaseRequestHandlerParameters parameters, IRepository<Project> repository) : base(parameters)
        {
            _repository = repository;
        }

        public override async Task<RequestResult<bool>> Handle(AddProjectCommand request, CancellationToken cancellationToken)
        { 

            // check this project is already exist 
            var project = await _mediator.Send(new IsProjectExistQuery(request.Title)); 

            if (!project.isSuccess) return RequestResult<bool>.Failure(project.errorCode , project.message);

            var NewProject = new Project
            {
                CreatedBy = _userInfo.ID,
                Description = request.Describtion,
                Title = request.Title,
                CreatedDate = DateTime.Now,
                CreatorID = _userInfo.ID
            }; 

            await _repository.AddAsync(NewProject, cancellationToken);
            

            return RequestResult<bool>.Success(true, "project created sucssfuly");
        }
    }



}
