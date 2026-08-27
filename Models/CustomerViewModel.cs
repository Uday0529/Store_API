namespace Uday_Store.Models
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Email {  get; set; }  
        public DateTime? CreatedDate { get; set; }
    }
}