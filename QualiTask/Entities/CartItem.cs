namespace QualiTask.Entities
{
    public class CartItem
    {
        public int Id { get; set; }
        public string SessionId { get; set; } 
        //بتتملي لما اعمل اوردر 
        public int? OrderId { get; set; } 
        public int ProductPriceId { get; set; }
        public int Quantity { get; set; }
        public decimal FinalPrice { get; set; }

        // Navigation Properties
        public Order? Order { get; set; } 
        public ProductPrice ProductPrice { get; set; }
    }
}
