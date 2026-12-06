namespace MVC_WebApplication.Models
{
    public class ProductFilter
    {
        public string? Term { get; set; }
        public int Page { get; set; }
        public decimal? MinPrice { get; set; }
    }
}
