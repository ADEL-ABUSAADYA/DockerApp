// using MediatR;
// using DockerApp.src.Common.BaseHandlers;
// using DockerApp.src.Common.Views;
//
// namespace DockerApp.src.Features.SprintItemManagement.SoftDeleteSprintItem.Commands;
//
// public record SoftDeleteSprintItemCommand(int ProjectID) : IRequest<RequestResult<bool>>;
//
// public class SoftDeleteSprintItemCommandHandler : BaseRequestHandler<SoftDeleteSprintItemCommand, RequestResult<bool>>
// {
//     public SoftDeleteSprintItemCommandHandler(BaseRequestHandlerParameters parameters) : base(parameters)
//     {
//     }
//
//     public override Task<RequestResult<bool>> Handle(SoftDeleteSprintItemCommand request, CancellationToken cancellationToken)
//     {
//         
//     }
// }