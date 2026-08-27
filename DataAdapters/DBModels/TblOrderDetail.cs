using System;
using System.Collections.Generic;

namespace Uday_Store.DataAdapters.DBModels;

public partial class TblOrderDetail
{
    public int PkOrderDetailId { get; set; }

    public int? FkOrderId { get; set; }

    public int? FkProductId { get; set; }

    public int? Quantity { get; set; }

    public int? OrderPrice { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? UpdateOn { get; set; }

    public virtual TblOrder? FkOrder { get; set; }

    public virtual TblProduct? FkProduct { get; set; }
}
