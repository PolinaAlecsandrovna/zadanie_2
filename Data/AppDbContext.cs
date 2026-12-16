using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ProdLogMinimal;

public class AppDbContext : DbContext
{
    private static readonly ValueConverter<DateTime, DateTime> UtcConverter = new(
        value => value.Kind == DateTimeKind.Utc ? value : value.ToUniversalTime(),
        value => value.ToLocalTime());

    private static readonly ValueConverter<DateTime?, DateTime?> NullableUtcConverter = new(
        value => value.HasValue
            ? (value.Value.Kind == DateTimeKind.Utc ? value : value.Value.ToUniversalTime())
            : value,
        value => value.HasValue ? value.Value.ToLocalTime() : value);

    public const string ConnectionString =
        "Host=localhost;Port=5432;Database=prodlog_minimal;Username=postgres;Password=Password";

    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<MaterialType> MaterialTypes => Set<MaterialType>();
    public DbSet<WarehouseType> WarehouseTypes => Set<WarehouseType>();
    public DbSet<RateType> RateTypes => Set<RateType>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<EquipmentType> EquipmentTypes => Set<EquipmentType>();
    public DbSet<Priority> Priorities => Set<Priority>();
    public DbSet<PaymentTerm> PaymentTerms => Set<PaymentTerm>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Street> Streets => Set<Street>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<OperationStage> OperationStages => Set<OperationStage>();
    public DbSet<Operation> Operations => Set<Operation>();
    public DbSet<DefectType> DefectTypes => Set<DefectType>();
    public DbSet<Qualification> Qualifications => Set<Qualification>();

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<BillOfMaterial> BillOfMaterials => Set<BillOfMaterial>();
    public DbSet<TechRoute> TechRoutes => Set<TechRoute>();
    public DbSet<TechOperation> TechOperations => Set<TechOperation>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<PurchaseReceipt> PurchaseReceipts => Set<PurchaseReceipt>();
    public DbSet<PurchaseReceiptLine> PurchaseReceiptLines => Set<PurchaseReceiptLine>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<ProductionStage> ProductionStages => Set<ProductionStage>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeQualification> EmployeeQualifications => Set<EmployeeQualification>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<QualityDefect> QualityDefects => Set<QualityDefect>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<WorkLog> WorkLogs => Set<WorkLog>();
    public DbSet<EquipmentUsageLog> EquipmentUsageLogs => Set<EquipmentUsageLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql(ConnectionString);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Уникальные ключи справочников
        model.Entity<Status>().HasIndex(x => x.Code).IsUnique();
        model.Entity<Unit>().HasIndex(x => x.Name).IsUnique();
        model.Entity<ProductCategory>().HasIndex(x => x.Name).IsUnique();
        model.Entity<MaterialType>().HasIndex(x => x.Name).IsUnique();
        model.Entity<WarehouseType>().HasIndex(x => x.Name).IsUnique();
        model.Entity<RateType>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Position>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Department>().HasIndex(x => x.Name).IsUnique();
        model.Entity<EquipmentType>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Priority>().HasIndex(x => x.Name).IsUnique();
        model.Entity<PaymentTerm>().HasIndex(x => x.Name).IsUnique();
        model.Entity<City>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Street>().HasIndex(x => new { x.CityId, x.Name }).IsUnique();
        model.Entity<Address>().HasIndex(x => new { x.StreetId, x.House, x.Apartment }).IsUnique();
        model.Entity<Client>().HasIndex(x => x.Name).IsUnique();
        model.Entity<OperationStage>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Operation>().HasIndex(x => x.Name).IsUnique();
        model.Entity<DefectType>().HasIndex(x => x.Name).IsUnique();
        model.Entity<Qualification>().HasIndex(x => x.Name).IsUnique();

        // Уникальные ключи основных сущностей
        model.Entity<Product>().HasIndex(x => x.Article).IsUnique();
        model.Entity<Material>().HasIndex(x => x.Code).IsUnique();
        model.Entity<Supplier>().HasIndex(x => x.Inn).IsUnique();
        model.Entity<Warehouse>().HasIndex(x => x.Code).IsUnique();
        model.Entity<Employee>().HasIndex(x => x.PersonnelNumber).IsUnique();
        model.Entity<Equipment>().HasIndex(x => x.InventoryNumber).IsUnique();
        model.Entity<PurchaseOrder>().HasIndex(x => x.Number).IsUnique();
        model.Entity<ProductionOrder>().HasIndex(x => x.Number).IsUnique();
        model.Entity<User>().HasIndex(x => x.Login).IsUnique();
        model.Entity<Role>().HasIndex(x => x.Code).IsUnique();
        model.Entity<BillOfMaterial>().HasIndex(x => new { x.ProductId, x.MaterialId }).IsUnique();
        model.Entity<StockBalance>().HasIndex(x => new { x.WarehouseId, x.MaterialId }).IsUnique();
        model.Entity<TechOperation>().HasIndex(x => new { x.TechRouteId, x.Sequence }).IsUnique();
        model.Entity<EmployeeQualification>().HasKey(x => new { x.EmployeeId, x.QualificationId });
        model.Entity<UserRole>().HasKey(x => new { x.UserId, x.RoleId });

        // Связи
        model.Entity<Street>().HasOne<City>().WithMany().HasForeignKey(x => x.CityId);
        model.Entity<Address>().HasOne<Street>().WithMany().HasForeignKey(x => x.StreetId);
        model.Entity<Client>().HasOne<Address>().WithMany().HasForeignKey(x => x.AddressId).IsRequired(false);

        model.Entity<Product>().HasOne<ProductCategory>().WithMany().HasForeignKey(x => x.CategoryId);
        model.Entity<Product>().HasOne<Unit>().WithMany().HasForeignKey(x => x.UnitId);
        model.Entity<Product>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<Material>().HasOne<MaterialType>().WithMany().HasForeignKey(x => x.TypeId);
        model.Entity<Material>().HasOne<Unit>().WithMany().HasForeignKey(x => x.UnitId);

        model.Entity<BillOfMaterial>().HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId);
        model.Entity<BillOfMaterial>().HasOne<Material>().WithMany().HasForeignKey(x => x.MaterialId);
        model.Entity<TechRoute>().HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId);
        model.Entity<TechOperation>().HasOne<TechRoute>().WithMany().HasForeignKey(x => x.TechRouteId);
        model.Entity<TechOperation>().HasOne<Operation>().WithMany().HasForeignKey(x => x.OperationId);

        model.Entity<Supplier>().HasOne<PaymentTerm>().WithMany().HasForeignKey(x => x.PaymentTermId);
        model.Entity<Supplier>().HasOne<Address>().WithMany().HasForeignKey(x => x.AddressId).IsRequired(false);
        model.Entity<PurchaseOrder>().HasOne<Supplier>().WithMany().HasForeignKey(x => x.SupplierId);
        model.Entity<PurchaseOrder>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<PurchaseOrderLine>().HasOne<PurchaseOrder>().WithMany().HasForeignKey(x => x.PurchaseOrderId);
        model.Entity<PurchaseOrderLine>().HasOne<Material>().WithMany().HasForeignKey(x => x.MaterialId);
        model.Entity<PurchaseReceipt>().HasOne<PurchaseOrder>().WithMany().HasForeignKey(x => x.PurchaseOrderId);
        model.Entity<PurchaseReceipt>().HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId);
        model.Entity<PurchaseReceiptLine>().HasOne<PurchaseReceipt>().WithMany().HasForeignKey(x => x.PurchaseReceiptId);
        model.Entity<PurchaseReceiptLine>().HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(x => x.PurchaseOrderLineId);

        model.Entity<Warehouse>().HasOne<WarehouseType>().WithMany().HasForeignKey(x => x.TypeId);
        model.Entity<Warehouse>().HasOne<Address>().WithMany().HasForeignKey(x => x.AddressId).IsRequired(false);
        model.Entity<StockBalance>().HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId);
        model.Entity<StockBalance>().HasOne<Material>().WithMany().HasForeignKey(x => x.MaterialId);

        model.Entity<ProductionOrder>().HasOne<Client>().WithMany().HasForeignKey(x => x.ClientId);
        model.Entity<ProductionOrder>().HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId);
        model.Entity<ProductionOrder>().HasOne<Priority>().WithMany().HasForeignKey(x => x.PriorityId);
        model.Entity<ProductionOrder>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<ProductionOrder>().HasOne<TechRoute>().WithMany().HasForeignKey(x => x.TechRouteId).IsRequired(false);
        model.Entity<ProductionStage>().HasOne<ProductionOrder>().WithMany().HasForeignKey(x => x.ProductionOrderId);
        model.Entity<ProductionStage>().HasOne<Operation>().WithMany().HasForeignKey(x => x.OperationId);
        model.Entity<ProductionStage>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<ProductionStage>().HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).IsRequired(false);
        model.Entity<ProductionStage>().HasOne<Equipment>().WithMany().HasForeignKey(x => x.EquipmentId).IsRequired(false);

        model.Entity<Employee>().HasOne<Position>().WithMany().HasForeignKey(x => x.PositionId);
        model.Entity<Employee>().HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId);
        model.Entity<Employee>().HasOne<RateType>().WithMany().HasForeignKey(x => x.RateTypeId);
        model.Entity<Employee>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<Employee>().HasOne<Address>().WithMany().HasForeignKey(x => x.AddressId).IsRequired(false);
        model.Entity<EmployeeQualification>().HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId);
        model.Entity<EmployeeQualification>().HasOne<Qualification>().WithMany().HasForeignKey(x => x.QualificationId);

        model.Entity<Equipment>().HasOne<EquipmentType>().WithMany().HasForeignKey(x => x.TypeId);
        model.Entity<Equipment>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);
        model.Entity<QualityDefect>().HasOne<ProductionOrder>().WithMany().HasForeignKey(x => x.ProductionOrderId);
        model.Entity<QualityDefect>().HasOne<ProductionStage>().WithMany().HasForeignKey(x => x.ProductionStageId);
        model.Entity<QualityDefect>().HasOne<DefectType>().WithMany().HasForeignKey(x => x.DefectTypeId);
        model.Entity<QualityDefect>().HasOne<Status>().WithMany().HasForeignKey(x => x.StatusId);

        model.Entity<User>().HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).IsRequired(false);
        model.Entity<UserRole>().HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        model.Entity<UserRole>().HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId);
        model.Entity<WorkLog>().HasOne<ProductionStage>().WithMany().HasForeignKey(x => x.ProductionStageId);
        model.Entity<WorkLog>().HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId);
        model.Entity<EquipmentUsageLog>().HasOne<ProductionStage>().WithMany().HasForeignKey(x => x.ProductionStageId);
        model.Entity<EquipmentUsageLog>().HasOne<Equipment>().WithMany().HasForeignKey(x => x.EquipmentId);

        foreach (var property in model.Model.GetEntityTypes().SelectMany(type => type.GetProperties()))
        {
            if (property.ClrType == typeof(DateTime))
                property.SetValueConverter(UtcConverter);
            else if (property.ClrType == typeof(DateTime?))
                property.SetValueConverter(NullableUtcConverter);
        }
    }

    public void Seed()
    {
        SeedData.Apply(this);
    }
}
