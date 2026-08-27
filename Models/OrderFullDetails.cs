namespace Uday_Store.Models
{
    public class OrderFullDetails
    {
        public string Orderid { get; set; }
        public string customerId { get; set; }
        public int totalPrice { get; set; }
        public string orderNumber { get; set; }
        public int? orderItemCount { get; set; }
        public string? status { get; set; }
        public string? sku { get; set; }
        public int? quantity { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? completeDate { get; set; }

    }
}
