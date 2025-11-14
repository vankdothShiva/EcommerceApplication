using AutoMapper;
using Azure;
using Mango.Services.CouponAPI.Data;
using Mango.Services.CouponAPI.Model;
using Mango.Services.CouponAPI.Model.DTO;
using Mango.Services.CouponAPI.Repository;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Mango.Services.CouponAPI.Service
{
  
    public class CouponService : ICoupon
    {
        private readonly  AppDbContext _appDbContext;
        private readonly IMapper _mapper;
        private  ResponseDto _response;
        public CouponService(AppDbContext appDbContext, IMapper mappingConfig)
        {
            _appDbContext = appDbContext;
            _mapper = mappingConfig;
            _response = new ResponseDto();
        }
        public bool Delete(int id)
        {
           var data= _appDbContext.Coupons.Find(id);
           _response.Result= _mapper.Map<Coupon>(data);
           var dataresultMessage= _appDbContext.Coupons.Remove(data);
            if (_response.IsSuccess)
            {
                _appDbContext.SaveChanges();
                return _response.IsSuccess;
            }
            return false;
            
        }

        public async Task<ResponseDto> GetAll()
        {
            try
            {
                IEnumerable<Coupon> objList = _appDbContext.Coupons.ToList();
                _response.Result = _mapper.Map<IEnumerable<CouponDTO>>(objList);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.ErrorMessages = ex.Message;
            }
            return _response;



        }

        public Task<Coupon> GetCouponByCode(string couponCode)
        {
            var data = _appDbContext.Coupons.FirstOrDefault(x => x.CouponCode == couponCode);
            _response.Result = _mapper.Map<Coupon>(data);
            return Task.FromResult((Coupon)_response.Result);
        }

        public Coupon Post(CouponDTO couponDTO)
        {
            _appDbContext.Coupons.Add(_mapper.Map<Coupon>(couponDTO));
            _appDbContext.SaveChanges();
            return _mapper.Map<Coupon>(couponDTO);
        }



        public ResponseDto Put(int id, CouponDTO couponDTO)
        {
          
            var couponEntity = _mapper.Map<Coupon>(couponDTO);

            
            var updatedEntry = _appDbContext.Coupons.Update(couponEntity);
            _appDbContext.SaveChanges();

            
            var updatedDto = _mapper.Map<CouponDTO>(updatedEntry.Entity);

            _response.Result = updatedDto;
            _response.IsSuccess = true;
            return _response;
        }
    }
}
