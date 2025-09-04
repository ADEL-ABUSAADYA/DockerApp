// using Microsoft.AspNetCore.Authentication;
// using Microsoft.AspNetCore.Http;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.AspNetCore.Mvc.Infrastructure;
// using DockerApp.src.Common;
// using DockerApp.src.Common.BaseEndpoints;
// using DockerApp.src.Common.Data.Enums;
// using DockerApp.src.Common.Views;
// using DockerApp.src.Features.UserManagement.GetUserDetalies;
//
//
//
// namespace DockerApp.src.Features.UserManagement.GetUserDetails
// {
//   
//     public class UserDetaileEndpoint : BaseEndpoint<RequestUserDetailesEndpoint ,ResponseUserDetailsEndpoint >
//     {
//         public UserDetaileEndpoint(BaseEndpointParameters<RequestUserDetailesEndpoint> parameters) : base(parameters)
//         {
//         }
//
//         [HttpGet]
//         public async Task<EndpointResponse<ResponseUserDetailsEndpoint>> GetUSerDetails([FromQuery] RequestUserDetailesEndpoint request)
//         {
//             var validationResult = ValidateRequest(request);
//             if (!validationResult.isSuccess)
//                 return EndpointResponse<ResponseUserDetailsEndpoint>.Failure(ErrorCode.InvalidInput);
//             
//     
//
//
//
//        
//
//             return EndpointResponse<ResponseUserDetailsEndpoint>.Success(default);
//
//         }
//
//
//     }
// }
