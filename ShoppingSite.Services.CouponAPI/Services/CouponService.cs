using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;
using ShoppingSite.Services.CouponAPI.Repositories;

namespace ShoppingSite.Services.CouponAPI.Services
{
    public class CouponService : ICouponService
    {
        private readonly ICouponRepository _couponRepository;
        public CouponService(ICouponRepository couponRepository)
        {
            _couponRepository = couponRepository;
        }

        public async Task<List<Coupon>> GetCouponService()
        {
            return await _couponRepository.CouponList();
        }

        public async Task<Coupon> GetCouponByIdService(int couponId)
        {
            return await _couponRepository.CouponById(couponId);
        }

        public async Task<Coupon> GetCouponByCodeService(string code)
        {
            return await _couponRepository.CouponByCode(code);
        }

        public async Task<Coupon> CreateNewCouponService(Coupon coupon)
        {
            return await _couponRepository.CreateNewCoupon(coupon);
        }

        public async Task<Coupon> UpdateCouponService(Coupon coupon)
        {
            return await _couponRepository.UpdateCoupon(coupon);
        }

        public async Task DeleteCouponService(int id)
        {
            await _couponRepository.DeleteCoupon(id);
        }
    }
}
