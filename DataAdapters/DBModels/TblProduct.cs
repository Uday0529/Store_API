using System;
using System.Collections.Generic;

namespace Uday_Store.DataAdapters.DBModels;

public partial class TblProduct
{
    public int PkProductId { get; set; }

    public string? Sku { get; set; }

    public int? RatePerItme { get; set; }

    public int? Discount { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdateOn { get; set; }

    public virtual ICollection<TblOrderDetail> TblOrderDetails { get; set; } = new List<TblOrderDetail>();
}
