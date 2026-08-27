namespace Uday_Store.Models
{
    public class OrderDetailsViewModel
    {
        public string id { get; set; }
        public int? fkOrderId { get; set; }
        public int? fkProductId { get; set; }
        public int? quantity { get; set; }
        public int? orderPrice { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? updatedOn { get; set; }
    }
}
