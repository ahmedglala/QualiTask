namespace QualiTask.Entities
{
    public class Region
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        
        public ICollection<ProductPrice>? ProductPrices { get; set; }
    }
}
