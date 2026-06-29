using EfCore.QueryPerformanceLab.Data;
using EfCore.QueryPerformanceLab.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace EfCore.QueryPerformanceLab.Migrations;

[DbContext(typeof(AppDbContext))]
partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Customer", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("Email")
                .IsRequired()
                .HasMaxLength(220)
                .HasColumnType("TEXT");

            b.Property<string>("FullName")
                .IsRequired()
                .HasMaxLength(160)
                .HasColumnType("TEXT");

            b.Property<bool>("IsVip")
                .HasColumnType("INTEGER");

            b.HasKey("Id");

            b.HasIndex("Email")
                .IsUnique();

            b.ToTable("Customers");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Order", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<int>("CustomerId")
                .HasColumnType("INTEGER");

            b.Property<string>("OrderNumber")
                .IsRequired()
                .HasMaxLength(40)
                .HasColumnType("TEXT");

            b.Property<OrderStatus>("Status")
                .HasConversion<string>()
                .HasMaxLength(40)
                .HasColumnType("TEXT");

            b.Property<decimal>("TotalAmount")
                .HasPrecision(18, 2)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("CustomerId");

            b.HasIndex("OrderNumber")
                .IsUnique();

            b.ToTable("Orders");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.OrderAuditLog", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("EventType")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            b.Property<string>("Message")
                .IsRequired()
                .HasMaxLength(500)
                .HasColumnType("TEXT");

            b.Property<int>("OrderId")
                .HasColumnType("INTEGER");

            b.HasKey("Id");

            b.HasIndex("OrderId");

            b.ToTable("OrderAuditLogs");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.OrderItem", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<int>("OrderId")
                .HasColumnType("INTEGER");

            b.Property<string>("ProductName")
                .IsRequired()
                .HasMaxLength(180)
                .HasColumnType("TEXT");

            b.Property<int>("Quantity")
                .HasColumnType("INTEGER");

            b.Property<decimal>("UnitPrice")
                .HasPrecision(18, 2)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("OrderId");

            b.ToTable("OrderItems");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Payment", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<decimal>("Amount")
                .HasPrecision(18, 2)
                .HasColumnType("TEXT");

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("ExternalReference")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.Property<int>("OrderId")
                .HasColumnType("INTEGER");

            b.Property<DateTime?>("PaidAtUtc")
                .HasColumnType("TEXT");

            b.Property<string>("Provider")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            b.Property<PaymentStatus>("Status")
                .HasConversion<string>()
                .HasMaxLength(40)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("OrderId");

            b.ToTable("Payments");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Shipment", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            b.Property<string>("Carrier")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            b.Property<DateTime>("CreatedAtUtc")
                .HasColumnType("TEXT");

            b.Property<DateTime?>("DeliveredAtUtc")
                .HasColumnType("TEXT");

            b.Property<int>("OrderId")
                .HasColumnType("INTEGER");

            b.Property<DateTime?>("ShippedAtUtc")
                .HasColumnType("TEXT");

            b.Property<ShipmentStatus>("Status")
                .HasConversion<string>()
                .HasMaxLength(40)
                .HasColumnType("TEXT");

            b.Property<string>("TrackingNumber")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            b.HasKey("Id");

            b.HasIndex("OrderId");

            b.ToTable("Shipments");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Order", b =>
        {
            b.HasOne("EfCore.QueryPerformanceLab.Domain.Customer", "Customer")
                .WithMany("Orders")
                .HasForeignKey("CustomerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Customer");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.OrderAuditLog", b =>
        {
            b.HasOne("EfCore.QueryPerformanceLab.Domain.Order", "Order")
                .WithMany("AuditLogs")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Order");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.OrderItem", b =>
        {
            b.HasOne("EfCore.QueryPerformanceLab.Domain.Order", "Order")
                .WithMany("Items")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Order");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Payment", b =>
        {
            b.HasOne("EfCore.QueryPerformanceLab.Domain.Order", "Order")
                .WithMany("Payments")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Order");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Shipment", b =>
        {
            b.HasOne("EfCore.QueryPerformanceLab.Domain.Order", "Order")
                .WithMany("Shipments")
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Order");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Customer", b =>
        {
            b.Navigation("Orders");
        });

        modelBuilder.Entity("EfCore.QueryPerformanceLab.Domain.Order", b =>
        {
            b.Navigation("AuditLogs");
            b.Navigation("Items");
            b.Navigation("Payments");
            b.Navigation("Shipments");
        });
#pragma warning restore 612, 618
    }
}
