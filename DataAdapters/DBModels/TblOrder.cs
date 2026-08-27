using System;
using System.Collections.Generic;

namespace Uday_Store.DataAdapters.DBModels;

public partial class TblOrder
{
    public int PkOrderId { get; set; }

    public int? FkCustomerId { get; set; }

    public int? TotalPrice { get; set; }

    public string? Status { get; set; }

    public string? OrderNumber { get; set; }

    public int? OrderItemCount { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? CompleteDate { get; set; }

    public virtual TblCustomer? FkCustomer { get; set; }

    public virtual ICollection<TblOrderDetail> TblOrderDetails { get; set; } = new List<TblOrderDetail>();
}
