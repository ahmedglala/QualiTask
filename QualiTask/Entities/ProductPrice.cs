namespace QualiTask.Entities
{
    public class ProductPrice
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public int RegionId { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime ActiveAt { get; set; } = DateTime.Now;
        public DateTime? UnactiveAt { get; set; }

        
        public Product Product { get; set; }
        public Supplier Supplier { get; set; }
        public Region Region { get; set; }
    }
}
