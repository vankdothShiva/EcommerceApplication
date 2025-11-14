using Mango.Services.CouponAPI.Model;
using Mango.Services.CouponAPI.Model.DTO;

namespace Mango.Services.CouponAPI.Repository
{
    public interface ICoupon
    {
        Task<Coupon> GetCouponByCode(string couponCode);
        Task<ResponseDto> GetAll();
        Coupon Post(CouponDTO couponDTO);

        ResponseDto Put(int id,CouponDTO couponDTO);
        bool Delete(int id);
    }
}
