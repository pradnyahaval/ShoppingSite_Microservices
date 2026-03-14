using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ShoppingSite.Services.CouponAPI.Models.Domain
{
    public class Coupon
    {
        [Key]
        public int CouponId {  get; set; }

        [Required]
        public string CouponCode { get; set; }

        [Required]
        public decimal DisountAmount { get; set; }

        public int MinAmount {  get; set; }
    }
}
