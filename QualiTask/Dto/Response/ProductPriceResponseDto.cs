using System.Text.Json.Serialization;

namespace QualiTask.Dto.Response
{
    public class ProductPriceResponseDto
    {
        
            public int ProductPriceId { get; set; }
            public string ProductName { get; set; }
            public string RegionName { get; set; }
            public string SupplierName { get; set; }
            public decimal Price { get; set; }
            public bool IsActive { get; set; }

            public DateTime ActiveAt { get; set; }

            // التريكة هنا: السطر ده هيخلي الحقل يختفي من الـ JSON تماماً لو قيمته Null
            [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
            public DateTime? UnactiveAt { get; set; }
        }
    }

