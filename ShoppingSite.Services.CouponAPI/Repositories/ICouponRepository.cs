using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;

namespace ShoppingSite.Services.CouponAPI.Repositories
{
    public interface ICouponRepository
    {
        Task<List<Coupon>> CouponList();

        Task<Coupon> CouponById(int id);

        Task<Coupon> CouponByCode(string code);

        Task<Coupon> CreateNewCoupon(Coupon coupon);

        Task<Coupon> UpdateCoupon(Coupon coupon);

        Task DeleteCoupon(int id);
    }
}
