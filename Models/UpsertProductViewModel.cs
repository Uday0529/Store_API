namespace Uday_Store.Models
{
    public class UpsertProductViewModel
    {
        public int Id { get; set; }
        public string? SKU { get; set; }
        public int RatePerItem { get; set; }
        public int Discount { get; set; }
    }
}
