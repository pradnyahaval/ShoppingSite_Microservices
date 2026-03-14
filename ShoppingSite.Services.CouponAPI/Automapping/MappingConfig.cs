using AutoMapper;
using Microsoft.Extensions.Logging;
using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;

namespace ShoppingSite.Services.CouponAPI.Automapping
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        
        {
            var mappingConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<CouponDTO, Coupon>();
                config.CreateMap<Coupon, CouponDTO>();
            });

            return mappingConfig;
        }
    }
}
