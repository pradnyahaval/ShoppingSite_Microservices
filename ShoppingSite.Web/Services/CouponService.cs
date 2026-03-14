using ShoppingSite.Web.Models;
using ShoppingSite.Web.Utility;

namespace ShoppingSite.Web.Services
{
    public class CouponService : ICouponService
    {
        private  readonly IBaseService _baseService;

        public CouponService(IBaseService baseService)
        {
            _baseService = baseService;
        }

        public async Task<ResponseDTO?> CreateCouponAsync(CouponDTO coupon)
        {

            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.POST,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi",
                Data = coupon

            });
        }

        public async Task<ResponseDTO?> DeleteCouponAsync(int id)
        {

            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.DELETE,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi/" + id,

            });
        }

        public async Task<ResponseDTO?> GetAllCouponsAsync()
        {
            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.GET,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi"
            });
        }

        public async Task<ResponseDTO?> GetCouponAsync(string couponCode)
        {
            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.GET,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi/GetByCode/"+couponCode,
            
            });
        }

        public async Task<ResponseDTO?> GetCouponByIdAsync(int id)
        {
            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.GET,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi/" + id,
                
            });
        }

        public async Task<ResponseDTO?> UpdateCouponAsync(CouponDTO coupon)
        {

            return await _baseService.SendAsync(new RequestDTO()
            {
                ApiType = StaticDetails.ApiType.PUT,
                ApiUrl = StaticDetails.CouponApiBase + "/api/couponapi",
                Data = coupon

            });
        }
    }
}
