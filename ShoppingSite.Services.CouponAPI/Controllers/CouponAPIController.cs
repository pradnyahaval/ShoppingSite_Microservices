using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;
using ShoppingSite.Services.CouponAPI.Services;

namespace ShoppingSite.Services.CouponAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponAPIController : ControllerBase
    {
        private readonly ICouponService _couponService;
        private ResponseDTO _response;
        private IMapper _mapper;

        public CouponAPIController(ICouponService couponService, IMapper mapper)
        {
            _couponService = couponService;
            _response = new ResponseDTO();
            _mapper = mapper;
        }


        [HttpGet]
        public ResponseDTO Get()
        {
            try
            {
                var couponList =  _couponService.GetCouponService().Result;               
                _response.Result = _mapper.Map<List<CouponDTO>>(couponList);  //convert coupon domain to coupon DTO
                //return Ok(couponList);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        [HttpGet]
        [Route("{id}")]
        public ResponseDTO GetById(int id)
        {
            try
            {
                var coupon = _couponService.GetCouponByIdService(id).Result;
                _response.Result = _mapper.Map<CouponDTO>(coupon);
         
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpGet]
        [Route("GetByCode/{code}")]
        public ResponseDTO GetByCode(string code)
        {
            try
            {
                var coupon = _couponService.GetCouponByCodeService(code).Result;
                 if(coupon == null)
                    _response.IsSuccess = false;

                _response.Result = _mapper.Map<CouponDTO>(coupon);
             
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPost]
        public ResponseDTO Post([FromBody] CouponDTO couponDTO)
        {
            try
            {
                var couponObj = _mapper.Map<Coupon>(couponDTO);
                var coupon = _couponService.CreateNewCouponService(couponObj).Result;
                if (coupon == null)
                    _response.IsSuccess = false;

                _response.Result = _mapper.Map<CouponDTO>(coupon);

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpPut]
        public ResponseDTO Put([FromBody] CouponDTO couponDTO)
        {
            try
            {
                var couponObj = _mapper.Map<Coupon>(couponDTO);
                var coupon = _couponService.UpdateCouponService(couponObj).Result;
                if (coupon == null)
                    _response.IsSuccess = false;

                _response.Result = _mapper.Map<CouponDTO>(coupon);

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }

        [HttpDelete]
        [Route("{id}")]
        public ResponseDTO Delete(int id)
        {
            try
            {
              
                _couponService.DeleteCouponService(id);
                
                _response.Message = "resouce deleted successfully!";

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }
            return _response;
        }
    }
}
