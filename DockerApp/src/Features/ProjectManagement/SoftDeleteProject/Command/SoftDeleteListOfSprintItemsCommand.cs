using MediatR;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Models;

namespace DockerApp.src.Features.ProjectManagement.SoftDeleteProject.Command;

public record SoftDeleteListOfSprintItemsCommand(List<Guid> SprintIDs) : IRequest<RequestResult<bool>>;

public class SoftDeleteListOfSprintItemsCommandHandler : BaseRequestHandler<SoftDeleteListOfSprintItemsCommand, RequestResult<bool>>
{
    private readonly IRepository<SprintItem> _repository;
    public SoftDeleteListOfSprintItemsCommandHandler(BaseRequestHandlerParameters parameters, IRepository<SprintItem> repository) : base(parameters)
    {
        _repository = repository;
    }

    public override async Task<RequestResult<bool>> Handle(SoftDeleteListOfSprintItemsCommand request,
        CancellationToken cancellationToken)
    {
        List<SprintItem> sprintItems = new List<SprintItem>();
        foreach (var itemID in request.SprintIDs)
        {
            sprintItems.Add(
                new SprintItem
                {
                    ID = itemID,
                    Deleted = true,
                    UpdatedBy = _userInfo.ID
                }
            );
        }

        foreach (var sprintItem in sprintItems)
        {
            await _repository.SaveIncludeAsync(sprintItem, nameof(SprintItem.Deleted), nameof(SprintItem.UpdatedBy));
        }

        await _repository.SaveChangesAsync();

        return RequestResult<bool>.Success(true);
    }
}