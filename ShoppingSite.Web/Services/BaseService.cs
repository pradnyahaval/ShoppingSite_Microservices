using Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http;
using Newtonsoft.Json;
using ShoppingSite.Web.Models;
using System.Net;
using System.Text;
using static ShoppingSite.Web.Utility.StaticDetails;
using HttpMethod = System.Net.Http.HttpMethod;

namespace ShoppingSite.Web.Services
{
    public class BaseService : IBaseService
    {

        private readonly IHttpClientFactory _httpClientFactory;


        public BaseService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ResponseDTO?>  SendAsync(RequestDTO request)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ServiceApi");

                HttpRequestMessage message = new();
                HttpResponseMessage? apiResponse = null;

                message.Headers.Add("Accept", "appplication/json");

                //token for authentication



                message.RequestUri = new Uri(request.ApiUrl);
                if (request.Data != null)
                {
                    message.Content = new StringContent(JsonConvert.SerializeObject(request.Data), Encoding.UTF8, "application/json");
                }

                switch (request.ApiType)
                {
                    case (ApiType.GET):
                        message.Method = HttpMethod.Get;
                        break;
                    case (ApiType.POST):
                        message.Method = HttpMethod.Post;
                        break;
                    case (ApiType.PUT):
                        message.Method = HttpMethod.Put;
                        break;
                    case (ApiType.DELETE):
                        message.Method = HttpMethod.Delete;
                        break;
                    default:
                        message.Method = HttpMethod.Get;
                        break;

                }

                apiResponse = await client.SendAsync(message);

                switch (apiResponse.StatusCode)
                {
                    case (HttpStatusCode.NotFound):
                        return new() { IsSuccess = false, Message = "Not Found" };

                    case (HttpStatusCode.Forbidden):
                        return new() { IsSuccess = false, Message = "Access Denied" };

                    case (HttpStatusCode.Unauthorized):
                        return new() { IsSuccess = false, Message = "Unauthorized" };

                    case (HttpStatusCode.InternalServerError):
                        return new() { IsSuccess = false, Message = "Internal Server Error" };

                    default:
                        var apiContent = await apiResponse.Content.ReadAsStringAsync();
                        var apiResponseDTO = JsonConvert.DeserializeObject<ResponseDTO>(apiContent);
                        return apiResponseDTO;
                }
            }
            catch(Exception ex)
            {
                var responseDTO = new ResponseDTO()
                {
                    IsSuccess = false,
                    Message = ex.Message.ToString()
                };

                return responseDTO;
            }
            
        }
    }
}
