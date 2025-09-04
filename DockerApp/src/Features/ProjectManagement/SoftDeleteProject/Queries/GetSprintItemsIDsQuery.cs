using MediatR;
using Microsoft.EntityFrameworkCore;
using DockerApp.src.Common.BaseHandlers;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Data.Repositories;
using DockerApp.src.Models;

namespace DockerApp.src.Features.ProjectManagement.SoftDeleteProject.Queries;

public record GetSprintItemsIDsQuery(Guid ProjectID) : IRequest<RequestResult<List<Guid>>>;

public class GetSprintItemsIDsQueryHandler : BaseRequestHandler<GetSprintItemsIDsQuery, RequestResult<List<Guid>>>
{
    private readonly IRepository<SprintItem> _repository;
    public GetSprintItemsIDsQueryHandler(BaseRequestHandlerParameters parameters, IRepository<SprintItem> repository) : base(parameters)
    {
        _repository = repository;
    }

    public override async Task<RequestResult<List<Guid>>> Handle(GetSprintItemsIDsQuery request, CancellationToken cancellationToken)
    {
        var sprintItemsIDs = await _repository.Get(si => si.ProjectID == request.ProjectID && si.Deleted == false).Select(si => si.ID).ToListAsync();
        if (sprintItemsIDs.Count <= 0)
            return RequestResult<List<Guid>>.Failure(ErrorCode.NoSprintItems, "No sprint items found");
        
        return RequestResult<List<Guid>>.Success(sprintItemsIDs);
    }
}