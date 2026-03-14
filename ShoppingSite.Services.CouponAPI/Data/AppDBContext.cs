using Microsoft.EntityFrameworkCore;
using ShoppingSite.Services.CouponAPI.Models.Domain;

namespace ShoppingSite.Services.CouponAPI.Data
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }

        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Coupon>().HasData(new Coupon
                {
                    CouponId = 1,
                    CouponCode = "10OFF",
                    DisountAmount = 10,
                    MinAmount = 20
                });

                modelBuilder.Entity<Coupon>().HasData(new Coupon
                {
                    CouponId = 2,
                    CouponCode = "20OFF",
                    DisountAmount = 20,
                    MinAmount = 40
                });
        }
    }
}
