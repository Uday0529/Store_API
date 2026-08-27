namespace Uday_Store.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string SKU { get; set; }
        public int RatePerItem { get; set; }
        public int Discount { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdateOn { get; set; }
    }
}