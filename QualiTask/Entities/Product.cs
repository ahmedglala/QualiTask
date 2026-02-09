namespace QualiTask.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        
        public ICollection<ProductPrice> ProductPrices { get; set; }
    }
}
