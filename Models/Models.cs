using System.ComponentModel.DataAnnotations.Schema;

namespace ProdLogMinimal;

// Справочники: статусы, типы, единицы, адреса, названия
public class Status
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

public class Unit
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class ProductCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class MaterialType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class WarehouseType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class RateType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Position
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class EquipmentType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Priority
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class PaymentTerm
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Street
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public string Name { get; set; } = "";
}

public class Address
{
    public int Id { get; set; }
    public int StreetId { get; set; }
    public string House { get; set; } = "";
    public string Apartment { get; set; } = "";

    [NotMapped]
    public string FullAddress { get; set; } = "";
}

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public int? AddressId { get; set; }
}

public class OperationStage
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Operation
{
    public int Id { get; set; }
    public int StageId { get; set; }
    public string Name { get; set; } = "";
}

public class DefectType
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Qualification
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

// Основные сущности
public class Product
{
    public int Id { get; set; }
    public string Article { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int StatusId { get; set; }
}

public class Material
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int TypeId { get; set; }
    public int UnitId { get; set; }
    public decimal MinStock { get; set; }
    public decimal Price { get; set; }
}

public class BillOfMaterial
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int MaterialId { get; set; }
    public decimal Quantity { get; set; } = 1;
}

public class TechRoute
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public class TechOperation
{
    public int Id { get; set; }
    public int TechRouteId { get; set; }
    public int OperationId { get; set; }
    public int Sequence { get; set; } = 1;
    public decimal NormHours { get; set; } = 1;
}

public class Supplier
{
    public int Id { get; set; }
    public string Inn { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public decimal Rating { get; set; } = 5;
    public int PaymentTermId { get; set; }
    public int? AddressId { get; set; }
}

public class PurchaseOrder
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public int SupplierId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow.Date;
    public DateTime? ExpectedDate { get; set; }
    public int StatusId { get; set; }
}

public class PurchaseOrderLine
{
    public int Id { get; set; }
    public int PurchaseOrderId { get; set; }
    public int MaterialId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal Price { get; set; }
    public decimal Received { get; set; }
    public decimal Defect { get; set; }
}

public class PurchaseReceipt
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public int PurchaseOrderId { get; set; }
    public int WarehouseId { get; set; }
    public DateTime Date { get; set; } = DateTime.UtcNow.Date;
}

public class PurchaseReceiptLine
{
    public int Id { get; set; }
    public int PurchaseReceiptId { get; set; }
    public int PurchaseOrderLineId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public decimal Defect { get; set; }
}

public class Warehouse
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public int TypeId { get; set; }
    public int? AddressId { get; set; }
}

public class StockBalance
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int MaterialId { get; set; }
    public decimal Quantity { get; set; }
}

public class ProductionOrder
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public int ClientId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public int PriorityId { get; set; }
    public DateTime Deadline { get; set; } = DateTime.UtcNow.Date.AddDays(14);
    public int StatusId { get; set; }
    public int? TechRouteId { get; set; }
}

public class ProductionStage
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public int OperationId { get; set; }
    public int Sequence { get; set; } = 1;
    public int StatusId { get; set; }
    public int? EmployeeId { get; set; }
    public int? EquipmentId { get; set; }
    public decimal QuantityGood { get; set; }
    public decimal QuantityDefect { get; set; }
}

public class Employee
{
    public int Id { get; set; }
    public string PersonnelNumber { get; set; } = "";
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string MiddleName { get; set; } = "";
    public int PositionId { get; set; }
    public int DepartmentId { get; set; }
    public int RateTypeId { get; set; }
    public decimal Rate { get; set; }
    public int StatusId { get; set; }
    public int? AddressId { get; set; }

    [NotMapped]
    public string DisplayName => $"{LastName} {FirstName} {MiddleName}".Trim();

    [NotMapped]
    public string QualificationNames { get; set; } = "";
}

public class EmployeeQualification
{
    public int EmployeeId { get; set; }
    public int QualificationId { get; set; }
}

public class Equipment
{
    public int Id { get; set; }
    public string InventoryNumber { get; set; } = "";
    public string Model { get; set; } = "";
    public int TypeId { get; set; }
    public DateTime CommissionedDate { get; set; } = DateTime.UtcNow.Date;
    public int StatusId { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public int? MaintenanceIntervalDays { get; set; }
}

public class QualityDefect
{
    public int Id { get; set; }
    public int ProductionOrderId { get; set; }
    public int? ProductionStageId { get; set; }
    public int DefectTypeId { get; set; }
    public string Description { get; set; } = "";
    public decimal Quantity { get; set; } = 1;
    public int StatusId { get; set; }
    public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
}

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public int? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Role
{
    public int Id { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
}

public class UserRole
{
    public int UserId { get; set; }
    public int RoleId { get; set; }
}

public class WorkLog
{
    public int Id { get; set; }
    public int ProductionStageId { get; set; }
    public int EmployeeId { get; set; }
    public DateTime WorkDate { get; set; } = DateTime.UtcNow.Date;
    public decimal Hours { get; set; } = 1;
    public string Description { get; set; } = "";
}

public class EquipmentUsageLog
{
    public int Id { get; set; }
    public int ProductionStageId { get; set; }
    public int EquipmentId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime EndedAt { get; set; } = DateTime.UtcNow.AddHours(1);
}
