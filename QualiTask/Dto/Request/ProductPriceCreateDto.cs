namespace QualiTask.Dto.Request
{
    public class ProductPriceCreateDto
    {
        public string ProductName { get; set; } // اسم المنتج الجديد
                                                // public string? ProductDescription { get; set; }
        public string RegionName { get; set; }       
        public string SupplierName { get; set; }     
        public decimal Price { get; set; }      // السعر في هذه المنطقة
    }
}
    