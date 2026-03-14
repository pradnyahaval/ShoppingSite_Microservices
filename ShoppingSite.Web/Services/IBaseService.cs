using ShoppingSite.Web.Models;

namespace ShoppingSite.Web.Services
{
    public interface IBaseService
    {
        Task<ResponseDTO> SendAsync(RequestDTO requestDTO);
    }
}
