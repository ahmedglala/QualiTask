namespace QualiTask.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }

        // Navigation Property
        public ICollection<CartItem> CartItems { get; set; }
    }
}
