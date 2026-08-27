using System;
using System.Collections.Generic;

namespace Uday_Store.DataAdapters.DBModels;

public partial class TblCustomer
{
    public int PkCustomerId { get; set; }

    public string? CustomerName { get; set; }

    public string? PhoneNo { get; set; }

    public string? Address { get; set; }

    public string? Email { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdateOn { get; set; }

    public virtual ICollection<TblOrder> TblOrders { get; set; } = new List<TblOrder>();
}
