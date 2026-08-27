using System.Globalization;

namespace Uday_Store.Models
{
    public class OrderViewModel
    {
        public string id { get; set; }
        public string customerId { get; set; }
        public int totalPrice { get; set; }
        public string orderNumber { get; set; }
        public int? orderItemCount { get; set; }
        public DateTime? createdOn { get; set; }
        public DateTime? completeDate { get; set; }
        public string? status { get; set; }
    }
}
