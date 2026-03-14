namespace ShoppingSite.Web.Models
{
    //Common response for all endpoints
    public class ResponseDTO
    {
        public Object?  Result {  get; set; }
        public bool IsSuccess { get; set; } = true;
        public string Message { get; set; } = "";

    }
}
