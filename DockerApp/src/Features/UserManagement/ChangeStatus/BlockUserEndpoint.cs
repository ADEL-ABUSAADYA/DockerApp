
using Microsoft.AspNetCore.Mvc;
using DockerApp.src.Common.BaseEndpoints;
using DockerApp.src.Common.Data.Enums;
using DockerApp.src.Common.Views;
using DockerApp.src.Features.UserManagement.ChangeStatus.Command;


namespace DockerApp.src.Features.UserManagement.ChangeStatus
{
  
    public class BlockUserEndPoint : BaseEndpoint<RequestUserActivtaionStatus,bool >
    {
        public BlockUserEndPoint(BaseEndpointParameters<RequestUserActivtaionStatus> parameters) : base(parameters)
        {
        }

        [HttpPut]
        public async Task<EndpointResponse<bool>> GetUSerDetails([FromQuery] RequestUserActivtaionStatus request)
        {
            var validationResult = ValidateRequest(request);
            if (!validationResult.isSuccess)
                return EndpointResponse<bool>.Failure(ErrorCode.InvalidInput);
            
            var response = await _mediator.Send(new ChangeStatusCommand(request.id));

            if (!response.isSuccess)
                return EndpointResponse<bool>.Failure(response.errorCode , response.message);


            return EndpointResponse<bool>.Success(response.isSuccess, "the user has deactivate ");

        }


    }
}
