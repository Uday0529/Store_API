namespace Uday_Store.Models
{
    public class UpdateOrderDetailViewModel
    {
        public string id { get; set; }
        public string fkOrderId { get; set; }
        public string fkProductId { get; set; }
        public int quantity { get; set; }
        public int orderPrice { get; set; }
    }
}
