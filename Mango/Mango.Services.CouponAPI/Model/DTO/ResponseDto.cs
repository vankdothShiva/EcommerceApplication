namespace Mango.Services.CouponAPI.Model.DTO
{
    public class ResponseDto
    {
        public object? Result { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessages { get; set; }
    }
}
