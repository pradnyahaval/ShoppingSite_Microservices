
using static ShoppingSite.Web.Utility.StaticDetails;

namespace ShoppingSite.Web.Models
{
    public class RequestDTO
    {
        public ApiType ApiType { get; set; } = ApiType.GET;
        public string ApiUrl { get; set; }
        public Object Data {  get; set; }
        public string AccessToken {  get; set; }
    }
}
