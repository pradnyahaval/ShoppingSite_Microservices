using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;
using System.Threading.Tasks;

namespace ShoppingSite.Services.CouponAPI.Services
{
    public interface ICouponService
    {
        Task<List<Coupon>> GetCouponService();

        Task<Coupon> GetCouponByIdService(int couponId);

        Task<Coupon> GetCouponByCodeService(string code);

        Task<Coupon> CreateNewCouponService(Coupon coupon);

        Task<Coupon> UpdateCouponService(Coupon coupon);
        Task DeleteCouponService(int id);
    }
}
