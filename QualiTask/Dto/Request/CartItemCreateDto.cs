namespace QualiTask.Dto.Request
{
    public class CartItemCreateDto
    {
        //حاجة زي اليوزر userid بس هنا هيدخلها بنفسوا
        public string SessionId { get; set; } 
        //لما بيختار البرودجت بيتنقل الصفحة الى بعدوا بال id
        public int ProductPriceId { get; set; }
        public int Quantity { get; set; }
    }
}
