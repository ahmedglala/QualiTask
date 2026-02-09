namespace QualiTask.Dto.Response
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int ItemsCount { get; set; }
        public IEnumerable<CartItemResponseDto> Items
        {
            get; set;
        }
    }
}
