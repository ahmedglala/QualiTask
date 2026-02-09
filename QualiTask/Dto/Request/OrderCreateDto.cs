namespace QualiTask.Dto.Request
{
    public class OrderCreateDto
    {
        public string SessionId { get; set; } // الجلسة اللي فيها الـ CartItems
        public string CustomerName { get; set; } // اختياري
        public string CustomerEmail { get; set; } // اختياري
        public string CustomerPhone { get; set; } // اختياري
        public string ShippingAddress { get; set; } //
    }
}
