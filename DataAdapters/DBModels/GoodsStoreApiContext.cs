using Microsoft.EntityFrameworkCore;

namespace Uday_Store.DataAdapters.DBModels;

public partial class GoodsStoreApiContext : DbContext
{
    public GoodsStoreApiContext()
    {
    }

    public GoodsStoreApiContext(DbContextOptions<GoodsStoreApiContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblOrder> TblOrders { get; set; }

    public virtual DbSet<TblOrderDetail> TblOrderDetails { get; set; }

    public virtual DbSet<TblProduct> TblProducts { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Data Source=UDAY_GUPTA;Initial Catalog=goods_Store_API;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
#pragma warning disable IDE0058 // Expression value is never used
        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.PkCustomerId).HasName("PK__tblCusto__1FD9D5A29503379D");

            entity.ToTable("tblCustomer");

            entity.Property(e => e.PkCustomerId).HasColumnName("pkCustomerId");
            entity.Property(e => e.Address)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("address");
            entity.Property(e => e.CreatedOn).HasColumnName("createdOn");
            entity.Property(e => e.CustomerName)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("customerName");
            entity.Property(e => e.PhoneNo)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("phoneNo");
            entity.Property(e => e.Email)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.UpdateOn)
                .HasColumnType("datetime")
                .HasColumnName("updateOn");
        });
#pragma warning restore IDE0058 // Expression value is never used

#pragma warning disable IDE0058 // Expression value is never used
        modelBuilder.Entity<TblOrder>(entity =>
        {
            entity.HasKey(e => e.PkOrderId).HasName("PK__tblOrder__C196130B17C2798A");

            entity.ToTable("tblOrder");

            entity.Property(e => e.PkOrderId).HasColumnName("pkOrderId");

            entity.Property(e => e.CompleteDate)
                .HasColumnType("datetime")
                .HasColumnName("completeDate");

            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("createdOn");

            entity.Property(e => e.FkCustomerId).HasColumnName("fkCustomerId");

            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("status");

            entity.Property(e => e.TotalPrice).HasColumnName("totalPrice");

            entity.Property(e => e.OrderItemCount).HasColumnName("orderItemCount");

            entity.HasOne(d => d.FkCustomer).WithMany(p => p.TblOrders)
                .HasForeignKey(d => d.FkCustomerId)
                .HasConstraintName("FK_CustomerId");

            entity.Property(e => e.OrderNumber)
                .HasMaxLength(15)
                .IsUnicode(true)
                .HasColumnName("orderNumber");
        });
#pragma warning restore IDE0058 // Expression value is never used

#pragma warning disable IDE0058 // Expression value is never used
        modelBuilder.Entity<TblOrderDetail>(entity =>
        {
            entity.HasKey(e => e.PkOrderDetailId).HasName("PK__tblOrder__0758BAE89FC20924");

            entity.ToTable("tblOrderDetails");

            entity.Property(e => e.PkOrderDetailId).HasColumnName("pkOrderDetailId");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("createdOn");
            entity.Property(e => e.FkOrderId).HasColumnName("fkOrderId");
            entity.Property(e => e.FkProductId).HasColumnName("fkProductId");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.OrderPrice).HasColumnName("orderPrice");
            entity.Property(e => e.UpdateOn)
                .HasColumnType("datetime")
                .HasColumnName("updateOn");

            entity.HasOne(d => d.FkOrder).WithMany(p => p.TblOrderDetails)
                .HasForeignKey(d => d.FkOrderId)
                .HasConstraintName("FK_OrderId");

            entity.HasOne(d => d.FkProduct).WithMany(p => p.TblOrderDetails)
                .HasForeignKey(d => d.FkProductId)
                .HasConstraintName("FK_ProductId");
        });
#pragma warning restore IDE0058 // Expression value is never used

#pragma warning disable IDE0058 // Expression value is never used
        modelBuilder.Entity<TblProduct>(entity =>
        {
            entity.HasKey(e => e.PkProductId).HasName("PK__tblProdu__4492A4B5A9C1DC13");

            entity.ToTable("tblProduct");

            entity.Property(e => e.PkProductId).HasColumnName("pkProductId");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("createdOn");
            entity.Property(e => e.RatePerItme).HasColumnName("ratePerItme");
            entity.Property(e => e.Sku).HasColumnName("sku");
            entity.Property(e => e.UpdateOn)
                .HasColumnType("datetime")
                .HasColumnName("updateOn");
        });
#pragma warning restore IDE0058 // Expression value is never used

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
