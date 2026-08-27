using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Uday_Store.Models
{
    public class UpsertCustomerViewModel
    {
        public int Id { get; set; }
        private string _CustomerName;
        public string CustomerName
        {
            get => _CustomerName;
            set => _CustomerName = value.Length < 3 ? value + "0" : value;
        }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
    }
}
