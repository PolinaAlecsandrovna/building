using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace building.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AppUser> AppUsers { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<CityStreet> CityStreets { get; set; }

    public virtual DbSet<CustomerOrder> CustomerOrders { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<OrderItem> OrderItems { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<PickupPoint> PickupPoints { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Street> Streets { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=remontmarket;Username=postgres;Password=Password");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresExtension("pg_trgm")
            .HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("app_user_pkey");

            entity.ToTable("app_user", tb => tb.HasComment("Учётные записи клиентов, менеджеров и администраторов"));

            entity.HasIndex(e => e.Login, "app_user_login_key").IsUnique();

            entity.HasIndex(e => e.RoleId, "idx_app_user_role");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.FullName)
                .HasComputedColumnSql("((((last_name)::text || ' '::text) || (first_name)::text) || COALESCE((' '::text || (middle_name)::text), ''::text))", true)
                .HasColumnName("full_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .HasColumnName("login");
            entity.Property(e => e.MiddleName)
                .HasMaxLength(50)
                .HasColumnName("middle_name");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasComment("Пароль пользователя в открытом виде (по условию задания)")
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");

            entity.HasOne(d => d.Role).WithMany(p => p.AppUsers)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("app_user_role_id_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("category_pkey");

            entity.ToTable("category", tb => tb.HasComment("Категории товаров"));

            entity.HasIndex(e => e.Name, "category_name_key").IsUnique();

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("city_pkey");

            entity.ToTable("city", tb => tb.HasComment("Города пунктов выдачи"));

            entity.HasIndex(e => e.Name, "city_name_key").IsUnique();

            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<CityStreet>(entity =>
        {
            entity.HasKey(e => new { e.CityId, e.StreetId }).HasName("pk_city_street");

            entity.ToTable("city_street", tb => tb.HasComment("Связь «город — улица»: одноимённые улицы возможны в разных городах"));

            entity.HasIndex(e => e.StreetId, "idx_city_street_street");

            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.StreetId).HasColumnName("street_id");

            entity.HasOne(d => d.City).WithMany(p => p.CityStreets)
                .HasForeignKey(d => d.CityId)
                .HasConstraintName("city_street_city_id_fkey");

            entity.HasOne(d => d.Street).WithMany(p => p.CityStreets)
                .HasForeignKey(d => d.StreetId)
                .HasConstraintName("city_street_street_id_fkey");
        });

        modelBuilder.Entity<CustomerOrder>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("customer_order_pkey");

            entity.ToTable("customer_order", tb => tb.HasComment("Заказы клиентов"));

            entity.HasIndex(e => e.Article, "customer_order_article_key").IsUnique();

            entity.HasIndex(e => e.OrderDate, "idx_order_date");

            entity.HasIndex(e => e.PickupPointId, "idx_order_point");

            entity.HasIndex(e => e.OrderStatusId, "idx_order_status");

            entity.HasIndex(e => e.UserId, "idx_order_user");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.Article)
                .HasMaxLength(20)
                .HasDefaultValueSql("('RM-'::text || lpad((nextval('order_article_seq'::regclass))::text, 6, '0'::text))")
                .HasComment("Артикул заказа, генерируется автоматически (RM-001001)")
                .HasColumnName("article");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IssueDate)
                .HasComment("Дата выдачи заказа, NULL — ещё не выдан")
                .HasColumnName("issue_date");
            entity.Property(e => e.OrderDate)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("order_date");
            entity.Property(e => e.OrderStatusId).HasColumnName("order_status_id");
            entity.Property(e => e.PickupPointId).HasColumnName("pickup_point_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.OrderStatus).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.OrderStatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_order_order_status_id_fkey");

            entity.HasOne(d => d.PickupPoint).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.PickupPointId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_order_pickup_point_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.CustomerOrders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("customer_order_user_id_fkey");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.ManufacturerId).HasName("manufacturer_pkey");

            entity.ToTable("manufacturer", tb => tb.HasComment("Производители товаров"));

            entity.HasIndex(e => e.Name, "manufacturer_name_key").IsUnique();

            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.ProductId }).HasName("pk_order_item");

            entity.ToTable("order_item", tb => tb.HasComment("Позиции заказа"));

            entity.HasIndex(e => e.ProductId, "idx_order_item_product");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(10, 2)
                .HasComment("Цена товара на момент оформления заказа")
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("order_item_order_id_fkey");

            entity.HasOne(d => d.Product).WithMany(p => p.OrderItems)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("order_item_product_id_fkey");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.OrderStatusId).HasName("order_status_pkey");

            entity.ToTable("order_status", tb => tb.HasComment("Справочник статусов заказа"));

            entity.HasIndex(e => e.Name, "order_status_name_key").IsUnique();

            entity.Property(e => e.OrderStatusId).HasColumnName("order_status_id");
            entity.Property(e => e.Name)
                .HasMaxLength(40)
                .HasColumnName("name");
        });

        modelBuilder.Entity<PickupPoint>(entity =>
        {
            entity.HasKey(e => e.PickupPointId).HasName("pickup_point_pkey");

            entity.ToTable("pickup_point", tb => tb.HasComment("Пункты выдачи заказов, импортированные из Excel"));

            entity.HasIndex(e => new { e.CityId, e.StreetId }, "idx_pickup_point_city_street");

            entity.HasIndex(e => new { e.PostalIndex, e.CityId, e.StreetId, e.House }, "uq_pickup_point_address").IsUnique();

            entity.Property(e => e.PickupPointId).HasColumnName("pickup_point_id");
            entity.Property(e => e.CityId).HasColumnName("city_id");
            entity.Property(e => e.House)
                .HasMaxLength(10)
                .HasComment("Номер дома; NULL — дом в источнике не указан")
                .HasColumnName("house");
            entity.Property(e => e.PostalIndex)
                .HasMaxLength(6)
                .IsFixedLength()
                .HasComment("Почтовый индекс, 6 цифр")
                .HasColumnName("postal_index");
            entity.Property(e => e.StreetId).HasColumnName("street_id");

            entity.HasOne(d => d.CityStreet).WithMany(p => p.PickupPoints)
                .HasForeignKey(d => new { d.CityId, d.StreetId })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pickup_point_city_street");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("product_pkey");

            entity.ToTable("product", tb => tb.HasComment("Товары магазина"));

            entity.HasIndex(e => e.CategoryId, "idx_product_category");

            entity.HasIndex(e => e.DiscountPercent, "idx_product_discount");

            entity.HasIndex(e => e.ManufacturerId, "idx_product_manufacturer");

            entity.HasIndex(e => e.Price, "idx_product_price");

            entity.HasIndex(e => e.StockQuantity, "idx_product_stock");

            entity.HasIndex(e => e.SupplierId, "idx_product_supplier");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DiscountPercent)
                .HasPrecision(5, 2)
                .HasComment("Действующая скидка, % (0–100)")
                .HasColumnName("discount_percent");
            entity.Property(e => e.ImagePath)
                .HasMaxLength(255)
                .HasComment("Относительный путь к файлу изображения; NULL — заглушка picture.png")
                .HasColumnName("image_path");
            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasComment("Цена за единицу, руб. (допускаются сотые части)")
                .HasColumnName("price");
            entity.Property(e => e.StockQuantity)
                .HasDefaultValue(0)
                .HasColumnName("stock_quantity");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_category_id_fkey");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Products)
                .HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_manufacturer_id_fkey");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Products)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_supplier_id_fkey");

            entity.HasOne(d => d.Unit).WithMany(p => p.Products)
                .HasForeignKey(d => d.UnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("product_unit_id_fkey");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("role_pkey");

            entity.ToTable("role", tb => tb.HasComment("Роли пользователей системы"));

            entity.HasIndex(e => e.Code, "role_code_key").IsUnique();

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasComment("Системный код роли: client, manager, admin")
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Street>(entity =>
        {
            entity.HasKey(e => e.StreetId).HasName("street_pkey");

            entity.ToTable("street", tb => tb.HasComment("Улицы (уникальные названия)"));

            entity.HasIndex(e => e.Name, "street_name_key").IsUnique();

            entity.Property(e => e.StreetId).HasColumnName("street_id");
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("supplier_pkey");

            entity.ToTable("supplier", tb => tb.HasComment("Поставщики товаров"));

            entity.HasIndex(e => e.Name, "supplier_name_key").IsUnique();

            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.Name)
                .HasMaxLength(120)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("unit_pkey");

            entity.ToTable("unit", tb => tb.HasComment("Единицы измерения"));

            entity.HasIndex(e => e.Name, "unit_name_key").IsUnique();

            entity.Property(e => e.UnitId).HasColumnName("unit_id");
            entity.Property(e => e.Name)
                .HasMaxLength(30)
                .HasColumnName("name");
            entity.Property(e => e.ShortName)
                .HasMaxLength(10)
                .HasColumnName("short_name");
        });
        modelBuilder.HasSequence("order_article_seq").StartsAt(1001L);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
