namespace ShoppingSite.Web.Models
{
    public class CouponDTO
    {
        public int CouponId { get; set; }
        public string CouponCode { get; set; }
        public decimal DisountAmount { get; set; }
        public int MinAmount { get; set; }
    }
}
