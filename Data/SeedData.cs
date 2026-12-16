using Microsoft.EntityFrameworkCore;

namespace ProdLogMinimal;

public static class SeedData
{
    public static void Apply(AppDbContext db)
    {
        if (db.Products.Any())
            return;

        var statusList = new (string Code, string Name)[]
        {
            ("active", "Активен"), ("discontinued", "Снят с производства"),
            ("draft", "Черновик"), ("ordered", "Заказан"),
            ("partially_received", "Частично получен"), ("received", "Получен"),
            ("cancelled", "Отменён"), ("planned", "Запланирован"),
            ("in_progress", "В работе"), ("quality_control", "На контроле качества"),
            ("ready_to_ship", "Готов к отгрузке"), ("shipped", "Отгружен"),
            ("paused", "Приостановлен"), ("rework", "Возврат на доработку"),
            ("pending", "Ожидает"), ("completed", "Завершён"),
            ("rework_stage", "Доработка"), ("open", "Открыт"),
            ("in_rework", "В доработке"), ("accepted", "Принят"),
            ("rejected", "Отклонён"), ("in_operation", "В работе"),
            ("under_repair", "В ремонте"), ("maintenance", "На ТО"),
            ("written_off", "Списан"), ("working", "Работает"), ("dismissed", "Уволен")
        };
        var statuses = statusList.Select(item => new Status { Code = item.Code, Name = item.Name }).ToList();

        var units = new[] { "шт", "кг", "м", "л", "компл", "упак", "рулон" }
            .Select(name => new Unit { Name = name }).ToList();
        var categories = new[] { "Оборудование", "Мебель", "Металлоизделия", "Электроника", "Инструмент", "Упаковка", "Комплекты" }
            .Select(name => new ProductCategory { Name = name }).ToList();
        var materialTypes = new[] { "Сырьё", "Комплектующее", "Полуфабрикат", "Топливо", "Упаковка", "Крепёж", "Расходник" }
            .Select(name => new MaterialType { Name = name }).ToList();
        var warehouseTypes = new[] { "Основной", "Временный", "Бракованный", "Транзитный", "Резервный", "Консигнационный", "Изолированный" }
            .Select(name => new WarehouseType { Name = name }).ToList();
        var rateTypes = new[] { "Почасовая", "Оклад", "Сдельная", "Смешанная", "Дневная", "Премиальная", "Контрактная" }
            .Select(name => new RateType { Name = name }).ToList();
        var positions = new[] { "Администратор", "Сборщик", "Токарь", "Сварщик", "Контролёр", "Кладовщик", "Снабженец" }
            .Select(name => new Position { Name = name }).ToList();
        var departments = new[] { "Администрирование", "Производство", "Заготовка", "Сборка", "ОТК", "Склад", "Снабжение" }
            .Select(name => new Department { Name = name }).ToList();
        var equipmentTypes = new[] { "Сборка", "Резка", "Токарная обработка", "Сварка", "Покраска", "Упаковка", "Тестирование" }
            .Select(name => new EquipmentType { Name = name }).ToList();
        var priorities = new[] { "Низкий", "Обычный", "Высокий", "Срочный", "Критический", "Плановый", "Аварийный" }
            .Select(name => new Priority { Name = name }).ToList();
        var paymentTerms = new[] { "Предоплата", "Отсрочка 14 дней", "Отсрочка 30 дней", "Отсрочка 45 дней", "Отсрочка 60 дней", "По факту", "Частями" }
            .Select(name => new PaymentTerm { Name = name }).ToList();
        var cities = new[] { "Новосибирск", "Москва", "Омск", "Томск", "Кемерово", "Барнаул", "Красноярск" }
            .Select(name => new City { Name = name }).ToList();
        var stages = new[] { "Заготовка", "Сборка", "Тестирование", "Покраска", "Упаковка", "Контроль", "Отгрузка" }
            .Select(name => new OperationStage { Name = name }).ToList();
        var defectTypes = new[] { "Зазор", "Царапина", "Скол", "Несоответствие размера", "Не работает кнопка", "Повреждена упаковка", "Брак окраски" }
            .Select(name => new DefectType { Name = name }).ToList();
        var qualifications = new[] { "Сборка", "Сварка", "Токарные работы", "Покраска", "Контроль качества", "Складской учёт", "Работа с ЧПУ" }
            .Select(name => new Qualification { Name = name }).ToList();

        db.AddRange(statuses);
        db.AddRange(units);
        db.AddRange(categories);
        db.AddRange(materialTypes);
        db.AddRange(warehouseTypes);
        db.AddRange(rateTypes);
        db.AddRange(positions);
        db.AddRange(departments);
        db.AddRange(equipmentTypes);
        db.AddRange(priorities);
        db.AddRange(paymentTerms);
        db.AddRange(cities);
        db.AddRange(stages);
        db.AddRange(defectTypes);
        db.AddRange(qualifications);
        db.SaveChanges();

        int StatusId(string code) => statuses.First(item => item.Code == code).Id;

        var streets = new[] { "Промышленная", "Ленина", "Советская", "Кирова", "Мира", "Строителей", "Гагарина" }
            .Select((name, index) => new Street { CityId = cities[index].Id, Name = name }).ToList();
        db.AddRange(streets);
        db.SaveChanges();
        var addresses = Enumerable.Range(0, 7)
            .Select(index => new Address { StreetId = streets[index].Id, House = (index + 1) * 10 + "", Apartment = (index + 1).ToString() })
            .ToList();
        db.AddRange(addresses);
        db.SaveChanges();
        var operations = Enumerable.Range(0, 7)
            .Select(index => new Operation { StageId = stages[index].Id, Name = $"Операция {index + 1}" })
            .ToList();
        var clients = new[] { "ООО Вектор", "АО СтройМаш", "ООО ТехноСервис", "ООО АгроТех", "ООО МебельГрад", "ООО СеверЛогистик", "ООО ПромСнаб" }
            .Select((name, index) => new Client { Name = name, Phone = $"+7 383 100-00-0{index + 1}", AddressId = addresses[index].Id })
            .ToList();

        db.AddRange(operations);
        db.AddRange(clients);
        db.SaveChanges();

        var productNames = new[] { "Компрессор К-500", "Стеллаж СТ-300", "Станок ШС-200", "Шкаф управления", "Корпус насоса", "Кронштейн", "Комплект упаковки" };
        var productDescriptions = new[]
        {
            "Поршневой компрессор производительностью 500 л/мин для промышленных линий.",
            "Складской стеллаж из оцинкованной стали, нагрузка до 300 кг на полку.",
            "Настольный шлифовальный станок для заготовительного участка.",
            "Шкаф управления с контроллером и защитной автоматикой.",
            "Литой корпус центробежного насоса с обработанными посадочными местами.",
            "Крепёжный кронштейн для монтажа насосного оборудования.",
            "Комплект транспортной упаковки для готовой продукции."
        };
        var products = Enumerable.Range(0, 7).Select(index => new Product
        {
            Article = $"P-{index + 1:000}",
            Name = productNames[index],
            Description = productDescriptions[index],
            CategoryId = categories[index].Id,
            UnitId = units[0].Id,
            StatusId = StatusId("active")
        }).ToList();

        var materialNames = new[] { "Листовая сталь", "Электродвигатель", "Контроллер", "Подшипник", "Кабель", "Краска", "Крепёж" };
        var materials = Enumerable.Range(0, 7).Select(index => new Material
        {
            Code = $"M-{index + 1:000}",
            Name = materialNames[index],
            TypeId = materialTypes[index].Id,
            UnitId = units[(index + 1) % 7].Id,
            MinStock = 10 * (index + 1),
            Price = 100 * (index + 1)
        }).ToList();

        var warehouseNames = new[] { "Основной склад", "Склад комплектующих", "Склад брака", "Временный склад", "Склад готовой продукции", "Транзитный склад", "Резервный склад" };
        var warehouses = Enumerable.Range(0, 7).Select(index => new Warehouse
        {
            Code = $"W-{index + 1:00}",
            Name = warehouseNames[index],
            TypeId = warehouseTypes[index].Id,
            AddressId = addresses[index].Id
        }).ToList();

        var supplierNames = new[] { "ООО МеталлСнаб", "АО ЭлектроКомпонент", "ООО ПромУпаковка", "ООО СтройДеталь", "ООО КабельСервис", "ООО КраскаПром", "ООО КрепёжТорг" };
        var suppliers = Enumerable.Range(0, 7).Select(index => new Supplier
        {
            Inn = $"770000000{index + 1}",
            Name = supplierNames[index],
            Phone = $"+7 383 200-00-0{index + 1}",
            Rating = 5 + index % 5,
            PaymentTermId = paymentTerms[index].Id,
            AddressId = addresses[index].Id
        }).ToList();

        var lastNames = new[] { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Орлов", "Белова" };
        var firstNames = new[] { "Иван", "Пётр", "Николай", "Дмитрий", "Алексей", "Сергей", "Ольга" };
        var middleNames = new[] { "Иванович", "Петрович", "Николаевич", "Олегович", "Алексеевич", "Сергеевич", "Игоревна" };
        var employees = Enumerable.Range(0, 7).Select(index => new Employee
        {
            PersonnelNumber = $"E-{index + 1:000}",
            LastName = lastNames[index],
            FirstName = firstNames[index],
            MiddleName = middleNames[index],
            PositionId = positions[index].Id,
            DepartmentId = departments[index].Id,
            RateTypeId = rateTypes[index].Id,
            Rate = 1000 * (index + 1),
            StatusId = StatusId("working"),
            AddressId = addresses[index].Id
        }).ToList();

        var equipmentModels = new[] { "Сборочный стенд", "Лазерный станок", "Токарный станок", "Сварочный аппарат", "Покрасочная камера", "Упаковочная линия", "Стенд испытаний" };
        var equipment = Enumerable.Range(0, 7).Select(index => new Equipment
        {
            InventoryNumber = $"EQ-{index + 1:000}",
            Model = equipmentModels[index],
            TypeId = equipmentTypes[index].Id,
            CommissionedDate = DateTime.UtcNow.Date.AddYears(-(index + 1)),
            StatusId = StatusId("in_operation"),
            NextMaintenanceDate = DateTime.UtcNow.Date.AddDays(10 * (index + 1)),
            MaintenanceIntervalDays = 30 * (index + 1)
        }).ToList();

        db.AddRange(products);
        db.AddRange(materials);
        db.AddRange(warehouses);
        db.AddRange(suppliers);
        db.AddRange(employees);
        db.AddRange(equipment);
        db.SaveChanges();

        db.AddRange(Enumerable.Range(0, 7).Select(index => new BillOfMaterial
        {
            ProductId = products[index].Id,
            MaterialId = materials[index].Id,
            Quantity = index + 1
        }));
        db.AddRange(Enumerable.Range(0, 7).Select(index => new TechRoute
        {
            ProductId = products[index].Id,
            Name = $"Маршрут {index + 1}",
            IsActive = true
        }));
        db.AddRange(Enumerable.Range(0, 7).Select(index => new EmployeeQualification
        {
            EmployeeId = employees[index].Id,
            QualificationId = qualifications[index].Id
        }));
        db.AddRange(Enumerable.Range(0, 7).Select(index => new StockBalance
        {
            WarehouseId = warehouses[index].Id,
            MaterialId = materials[index].Id,
            Quantity = 100 * (index + 1)
        }));
        db.SaveChanges();

        var routes = db.TechRoutes.Local.OrderBy(item => item.Id).ToList();
        db.AddRange(Enumerable.Range(0, 7).Select(index => new TechOperation
        {
            TechRouteId = routes[index].Id,
            OperationId = operations[index].Id,
            Sequence = 1,
            NormHours = index + 1
        }));
        db.SaveChanges();

        var purchaseOrders = Enumerable.Range(0, 7).Select(index => new PurchaseOrder
        {
            Number = $"PO-{DateTime.UtcNow.Year}-{index + 1:0000}",
            SupplierId = suppliers[index].Id,
            OrderDate = DateTime.UtcNow.Date.AddDays(-index),
            ExpectedDate = DateTime.UtcNow.Date.AddDays(index + 1),
            StatusId = StatusId("received")
        }).ToList();
        db.AddRange(purchaseOrders);
        db.SaveChanges();

        var orderLines = Enumerable.Range(0, 7).Select(index => new PurchaseOrderLine
        {
            PurchaseOrderId = purchaseOrders[index].Id,
            MaterialId = materials[index].Id,
            Quantity = 1,
            Price = materials[index].Price,
            Received = 1,
            Defect = 0
        }).ToList();
        db.AddRange(orderLines);
        db.SaveChanges();

        var receipts = Enumerable.Range(0, 7).Select(index => new PurchaseReceipt
        {
            Number = $"PR-{DateTime.UtcNow.Year}-{index + 1:0000}",
            PurchaseOrderId = purchaseOrders[index].Id,
            WarehouseId = warehouses[index].Id,
            Date = DateTime.UtcNow.Date.AddDays(-index)
        }).ToList();
        db.AddRange(receipts);
        db.SaveChanges();

        db.AddRange(Enumerable.Range(0, 7).Select(index => new PurchaseReceiptLine
        {
            PurchaseReceiptId = receipts[index].Id,
            PurchaseOrderLineId = orderLines[index].Id,
            Quantity = 1,
            Defect = 0
        }));
        db.SaveChanges();

        var productionOrders = Enumerable.Range(0, 7).Select(index => new ProductionOrder
        {
            Number = $"PROD-{DateTime.UtcNow.Year}-{index + 1:0000}",
            ClientId = clients[index].Id,
            ProductId = products[index].Id,
            Quantity = index + 1,
            PriorityId = priorities[index].Id,
            Deadline = DateTime.UtcNow.Date.AddDays(index + 7),
            StatusId = StatusId("planned"),
            TechRouteId = routes[index].Id
        }).ToList();
        db.AddRange(productionOrders);
        db.SaveChanges();

        var productionStages = Enumerable.Range(0, 7).Select(index => new ProductionStage
        {
            ProductionOrderId = productionOrders[index].Id,
            OperationId = operations[index].Id,
            Sequence = 1,
            StatusId = StatusId("pending"),
            EmployeeId = employees[index].Id,
            EquipmentId = equipment[index].Id,
            QuantityGood = 0,
            QuantityDefect = 0
        }).ToList();
        db.AddRange(productionStages);
        db.SaveChanges();

        db.AddRange(Enumerable.Range(0, 7).Select(index => new QualityDefect
        {
            ProductionOrderId = productionOrders[index].Id,
            ProductionStageId = productionStages[index].Id,
            DefectTypeId = defectTypes[index].Id,
            Description = $"Описание дефекта {index + 1}",
            Quantity = 1,
            StatusId = StatusId("open"),
            DetectedAt = DateTime.UtcNow.AddDays(-index)
        }));
        db.SaveChanges();

        var roleList = new (string Code, string Name)[]
        {
            ("admin", "Администратор"), ("planner", "Планировщик"),
            ("supply", "Снабженец"), ("master", "Начальник производства"),
            ("otk", "Контролёр ОТК"), ("store", "Кладовщик"), ("viewer", "Наблюдатель")
        };
        var roles = roleList.Select(item => new Role { Code = item.Code, Name = item.Name }).ToList();
        db.AddRange(roles);
        db.SaveChanges();

        var logins = new[] { "admin", "planner", "supply", "master", "otk", "store", "viewer" };
        var users = new List<User>();
        for (var index = 0; index < 7; index++)
        {
            var password = index == 0 ? "Admin123" : "User123";
            var (hash, salt) = PasswordHasher.Create(password);
            users.Add(new User
            {
                Login = logins[index],
                PasswordHash = hash,
                PasswordSalt = salt,
                EmployeeId = employees[index].Id,
                IsActive = true
            });
        }
        db.AddRange(users);
        db.SaveChanges();

        db.AddRange(Enumerable.Range(0, 7).Select(index => new UserRole
        {
            UserId = users[index].Id,
            RoleId = roles[index].Id
        }));
        db.SaveChanges();

        db.AddRange(Enumerable.Range(0, 7).Select(index => new WorkLog
        {
            ProductionStageId = productionStages[index].Id,
            EmployeeId = employees[index].Id,
            WorkDate = DateTime.UtcNow.Date.AddDays(-index),
            Hours = index + 1,
            Description = $"Работы по этапу {index + 1}"
        }));
        db.AddRange(Enumerable.Range(0, 7).Select(index => new EquipmentUsageLog
        {
            ProductionStageId = productionStages[index].Id,
            EquipmentId = equipment[index].Id,
            StartedAt = DateTime.UtcNow.AddDays(-index).AddHours(8),
            EndedAt = DateTime.UtcNow.AddDays(-index).AddHours(9 + index)
        }));
        db.SaveChanges();
    }
}
