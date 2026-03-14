using Microsoft.EntityFrameworkCore;
using ShoppingSite.Services.CouponAPI.Data;
using ShoppingSite.Services.CouponAPI.Models.Domain;
using ShoppingSite.Services.CouponAPI.Models.DTO;

namespace ShoppingSite.Services.CouponAPI.Repositories
{
    public class CouponRepository : ICouponRepository
    {
        private readonly AppDBContext _dbContext;

        public CouponRepository(AppDBContext appDBContext)
        {
            _dbContext = appDBContext;
        }


        public async Task<List<Coupon>> CouponList()
        {
            try
            {
                var couponList = await _dbContext.Coupons.ToListAsync();
                return couponList;
            }
            catch (Exception ex)
            {
                return new List<Coupon>();
            }
        }

        public async Task<Coupon> CouponById(int id)
        {
            try
            {
                var coupon =  await _dbContext.Coupons.FirstOrDefaultAsync(u => u.CouponId == id);
                return coupon;
            }
            catch (Exception ex)
            {
                return new Coupon();
            }
        }

        public async Task<Coupon> CouponByCode(string code)
        {
            try
            {
                var coupon = await _dbContext.Coupons.FirstOrDefaultAsync(u => u.CouponCode.ToLower() == code.ToLower());
                return coupon;
            }
            catch (Exception ex)
            {
                return new Coupon();
            }
        }

        public async Task<Coupon> CreateNewCoupon(Coupon coupon)
        {
            try
            {
                 await _dbContext.Coupons.AddAsync(coupon);
                await _dbContext.SaveChangesAsync();
                return coupon;
            }
            catch (Exception ex)
            {
                return new Coupon();
            }
        }

        public async Task<Coupon> UpdateCoupon(Coupon coupon)
        {
            try
            {
                 _dbContext.Coupons.Update(coupon);
                await _dbContext.SaveChangesAsync();
                return coupon;
            }
            catch (Exception ex)
            {
                return new Coupon();
            }
        }

        public async Task DeleteCoupon(int id)
        {
            try
            {
                var coupon = _dbContext.Coupons.First(i => i.CouponId == id);
                _dbContext.Coupons.Remove(coupon);
                await _dbContext.SaveChangesAsync();
               
            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }
    }
}

