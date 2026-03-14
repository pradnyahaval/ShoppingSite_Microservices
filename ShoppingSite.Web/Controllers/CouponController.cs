using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShoppingSite.Web.Models;
using ShoppingSite.Web.Services;

namespace ShoppingSite.Web.Controllers
{
    public class CouponController : Controller
    {

        private readonly ICouponService _couponService;

        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        public async Task<IActionResult> CouponIndex()
        {
            List<CouponDTO> couponList = new();

            ResponseDTO? response = await _couponService.GetAllCouponsAsync();

            if(response !=null && response.IsSuccess)
            {
                couponList = JsonConvert.DeserializeObject<List<CouponDTO>>( response.Result.ToString());
            }
            else
            {
                TempData["error"] = response?.Message;
            }

                return View(couponList);
        }

        public async Task<IActionResult> CouponCreate(CouponDTO newCoupon)
        {
            if(ModelState.IsValid)
            {
                ResponseDTO? response = await _couponService.CreateCouponAsync(newCoupon);

                if(response != null && response.IsSuccess)
                {
                    TempData["sucess"] = response?.Message;
                    return RedirectToAction(nameof(CouponIndex));

                }
                else
                {
                    TempData["error"] = response?.Message;
                }
            }

            return View(newCoupon);
        }

        public async Task<IActionResult> CouponDelete(int CouponId)
        {
            ResponseDTO? response = await _couponService.DeleteCouponAsync(CouponId);

            if(response != null && response.IsSuccess)
                TempData["sucess"] = response?.Message;
            else
                TempData["error"] = response?.Message;

            return RedirectToAction(nameof(CouponIndex));
        }
    }
}
