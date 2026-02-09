namespace QualiTask.Entities
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string ContactInfo { get; set; } = string.Empty;

        
        public ICollection<ProductPrice> ProductPrices { get; set; }
    }
}
