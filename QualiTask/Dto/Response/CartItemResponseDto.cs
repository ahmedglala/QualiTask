using System.Text.Json.Serialization;

namespace QualiTask.Dto.Response
{
    public class CartItemResponseDto
    {
        public int Id { get; set; }
        public string SessionId { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public int? OrderId { get; set; } 
        public int ProductPriceId { get; set; }  
        public string ProductName { get; set; }
        public string RegionName { get; set; }
        public string SupplierName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Price { get; set; }
    }
}
