using System.Collections;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;

namespace ProdLogMinimal;

public partial class MainWindow : Window
{
    private static readonly string[] EditorRoles = ["admin", "planner", "supply", "master", "otk", "store"];
    private readonly AppDbContext _db = new();
    private readonly bool _canEdit;
    private readonly bool _canManageUsers;
    private DataGrid? _grid;
    private Type? _type;
    private int? _purchaseId;
    private int? _productionId;
    private PurchaseOrderLine? _blankLine;

    public MainWindow(User user, IReadOnlyList<string> roles)
    {
        InitializeComponent();

        _canEdit = roles.Any(role => EditorRoles.Contains(role));
        _canManageUsers = roles.Contains("admin");

        try
        {
            _db.Database.EnsureCreated();
            _db.Seed();
            LoadContext();
            PrepareDisplayFields();
            BindData();
            ApplyAccess(user, roles);
        }
        catch (Exception exception)
        {
            ErrorLog.Write(exception);
            MessageBox.Show(ErrorText.Describe(exception), "Ошибка запуска",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyAccess(User user, IReadOnlyList<string> roles)
    {
        AddButton.IsEnabled = _canEdit;
        DeleteButton.IsEnabled = _canEdit;
        SaveButton.IsEnabled = _canEdit;
        UsersTab.Visibility = _canManageUsers ? Visibility.Visible : Visibility.Collapsed;

        if (!_canEdit)
        {
            foreach (var grid in FindVisualChildren<DataGrid>(this))
                grid.IsReadOnly = true;
        }

        StatusText.Text = $"Подключено: prodlog_minimal · {user.Login} ({string.Join(", ", roles)})";
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(parent); index++)
        {
            var child = VisualTreeHelper.GetChild(parent, index);
            if (child is T match)
                yield return match;
            foreach (var nested in FindVisualChildren<T>(child))
                yield return nested;
        }
    }

    private void LoadContext()
    {
        var loadMethod = typeof(EntityFrameworkQueryableExtensions)
            .GetMethods()
            .First(method => method.Name == "Load" && method.IsGenericMethodDefinition &&
                             method.GetParameters().Length == 1);

        foreach (var property in typeof(AppDbContext).GetProperties()
                     .Where(property => property.PropertyType.IsGenericType &&
                                        property.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>)))
        {
            var set = property.GetValue(_db);
            if (set is null)
                continue;

            var entityType = property.PropertyType.GetGenericArguments()[0];
            loadMethod.MakeGenericMethod(entityType).Invoke(null, [set]);
        }
    }

    private void PrepareDisplayFields()
    {
        var cities = _db.Cities.Local.ToDictionary(item => item.Id);
        var streets = _db.Streets.Local.ToDictionary(item => item.Id);
        foreach (var address in _db.Addresses.Local)
        {
            var streetName = streets.TryGetValue(address.StreetId, out var street) ? street.Name : "";
            var cityName = street is not null && cities.TryGetValue(street.CityId, out var city) ? city.Name : "";
            address.FullAddress = string.Join(", ", new[] { cityName, streetName, address.House, address.Apartment }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
        }

        var qualifications = _db.Qualifications.Local.ToDictionary(item => item.Id, item => item.Name);
        var links = _db.EmployeeQualifications.Local.ToLookup(item => item.EmployeeId);
        foreach (var employee in _db.Employees.Local)
        {
            employee.QualificationNames = string.Join(", ", links[employee.Id]
                .Select(item => qualifications.GetValueOrDefault(item.QualificationId))
                .Where(name => !string.IsNullOrWhiteSpace(name)));
        }
    }

    private void BindData()
    {
        ProductsGrid.ItemsSource = _db.Products.Local.ToObservableCollection();
        MaterialsGrid.ItemsSource = _db.Materials.Local.ToObservableCollection();
        SuppliersGrid.ItemsSource = _db.Suppliers.Local.ToObservableCollection();
        EmployeesGrid.ItemsSource = _db.Employees.Local.ToObservableCollection();
        EquipmentGrid.ItemsSource = _db.Equipment.Local.ToObservableCollection();
        WarehousesGrid.ItemsSource = _db.Warehouses.Local.ToObservableCollection();
        ClientsGrid.ItemsSource = _db.Clients.Local.ToObservableCollection();
        PurchaseOrdersGrid.ItemsSource = _db.PurchaseOrders.Local.ToObservableCollection();
        ProductionOrdersGrid.ItemsSource = _db.ProductionOrders.Local.ToObservableCollection();
        QualityDefectsGrid.ItemsSource = _db.QualityDefects.Local.ToObservableCollection();
        UsersGrid.ItemsSource = _db.Users.Local.ToObservableCollection();
        RolesGrid.ItemsSource = _db.Roles.Local.ToObservableCollection();

        BindCombo(ProductsGrid, "Категория", _db.ProductCategories.Local);
        BindCombo(ProductsGrid, "Ед. изм.", _db.Units.Local);
        BindCombo(ProductsGrid, "Статус", _db.Statuses.Local);

        BindCombo(MaterialsGrid, "Тип", _db.MaterialTypes.Local);
        BindCombo(MaterialsGrid, "Ед. изм.", _db.Units.Local);

        BindCombo(SuppliersGrid, "Условия оплаты", _db.PaymentTerms.Local);
        BindCombo(SuppliersGrid, "Адрес", _db.Addresses.Local, "FullAddress");

        BindCombo(EmployeesGrid, "Должность", _db.Positions.Local);
        BindCombo(EmployeesGrid, "Отдел", _db.Departments.Local);
        BindCombo(EmployeesGrid, "Оплата", _db.RateTypes.Local);
        BindCombo(EmployeesGrid, "Статус", _db.Statuses.Local);

        BindCombo(EquipmentGrid, "Тип", _db.EquipmentTypes.Local);
        BindCombo(EquipmentGrid, "Статус", _db.Statuses.Local);

        BindCombo(WarehousesGrid, "Тип", _db.WarehouseTypes.Local);

        BindCombo(PurchaseOrdersGrid, "Поставщик", _db.Suppliers.Local);
        BindCombo(PurchaseOrdersGrid, "Статус", _db.Statuses.Local);
        BindCombo(PurchaseLinesGrid, "Материал", _db.Materials.Local);

        BindCombo(ProductionOrdersGrid, "Клиент", _db.Clients.Local);
        BindCombo(ProductionOrdersGrid, "Продукция", _db.Products.Local);
        BindCombo(ProductionOrdersGrid, "Приоритет", _db.Priorities.Local);
        BindCombo(ProductionOrdersGrid, "Статус", _db.Statuses.Local);

        BindDetailCombos();

        BindCombo(QualityDefectsGrid, "Заказ", _db.ProductionOrders.Local, "Number");
        BindCombo(QualityDefectsGrid, "Этап", _db.ProductionStages.Local, "Id");
        BindCombo(QualityDefectsGrid, "Тип дефекта", _db.DefectTypes.Local);
        BindCombo(QualityDefectsGrid, "Статус", _db.Statuses.Local);

        BindCombo(UsersGrid, "Сотрудник", _db.Employees.Local, "DisplayName");

        _grid = ProductsGrid;
        _type = typeof(Product);
    }

    private void BindDetailCombos()
    {
        BindCombo(StagesGrid, "Операция", _db.Operations.Local);
        BindCombo(StagesGrid, "Статус", _db.Statuses.Local);
        BindCombo(StagesGrid, "Сотрудник", _db.Employees.Local, "DisplayName");
        BindCombo(StagesGrid, "Оборудование", _db.Equipment.Local, "Model");
        BindCombo(ProductionDefectsGrid, "Тип дефекта", _db.DefectTypes.Local);
        BindCombo(ProductionDefectsGrid, "Статус", _db.Statuses.Local);
    }

    private static void BindCombo(DataGrid grid, string header, IEnumerable items, string display = "Name")
    {
        var column = grid.Columns.OfType<DataGridComboBoxColumn>()
            .FirstOrDefault(item => (string)item.Header == header);
        if (column is null)
            return;

        column.ItemsSource = items.Cast<object>().ToList();
        column.DisplayMemberPath = display;
        column.SelectedValuePath = "Id";
    }

    private int Id(string statusCode) => _db.Statuses.Local.First(item => item.Code == statusCode).Id;

    private void Grid_GotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is DataGrid grid)
        {
            _grid = grid;
            _type = grid.Tag as Type;
            UpdateCount();
        }
    }

    private void DetailGrid_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid)
        {
            _grid = grid;
            _type = grid.Tag as Type;
            UpdateCount();
        }
    }

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MainTabs.SelectedIndex == 1)
            Grid_GotFocus(PurchaseOrdersGrid, e);
        else if (MainTabs.SelectedIndex == 2)
            Grid_GotFocus(ProductionOrdersGrid, e);
        else if (MainTabs.SelectedIndex == 3)
            Grid_GotFocus(QualityDefectsGrid, e);
        else if (MainTabs.SelectedIndex == 4)
            Grid_GotFocus(UsersGrid, e);
        else if (MainTabs.SelectedIndex == 0)
            CatalogTabs_SelectionChanged(CatalogTabs, e);
    }

    private void CatalogTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsGrid is null)
            return;

        DataGrid grid = CatalogTabs.SelectedIndex switch
        {
            0 => ProductsGrid,
            1 => MaterialsGrid,
            2 => SuppliersGrid,
            3 => EmployeesGrid,
            4 => EquipmentGrid,
            5 => WarehousesGrid,
            _ => ClientsGrid
        };
        Grid_GotFocus(grid, e);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        if (MainTabs.SelectedIndex == 1)
        {
            _grid = PurchaseOrdersGrid;
            _type = typeof(PurchaseOrder);
        }

        if (_grid is null || _type is null)
            return;

        var entity = Activator.CreateInstance(_type);
        if (entity is null)
            return;

        if (!InitializeDefaults(entity))
            return;

        if (entity is PurchaseOrder order && order.Id == 0)
        {
            _db.Add(order);
            _db.SaveChanges();
            _purchaseId = order.Id;
        }
        else if (entity is ProductionOrder production && production.Id == 0)
        {
            _db.Add(production);
            _db.SaveChanges();
            _productionId = production.Id;
        }
        else
        {
            _db.Add(entity);
        }

        if (_grid == PurchaseLinesGrid)
            RefreshPurchaseLines();
        else if (_grid == StagesGrid || _grid == ProductionDefectsGrid)
            RefreshProductionDetails();
        else
        {
            RebindCurrentGrid();
            if (entity is PurchaseOrder)
                RefreshPurchaseLines();
        }

        _grid.SelectedItem = entity;
        _grid.ScrollIntoView(entity);
        UpdateCount();
        StatusText.Text = entity is PurchaseOrder
            ? "Заказ добавлен — заполните строки и нажмите «Сохранить»"
            : "Добавлена строка — заполните поля и нажмите «Сохранить»";
    }

    private void PurchaseLinesGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
    {
        if (e.EditAction != DataGridEditAction.Commit)
            return;
        if ((e.Column.Header as string) != "Материал")
            return;
        if (e.Row.Item is not PurchaseOrderLine line || e.EditingElement is not ComboBox combo)
            return;

        int? materialId = combo.SelectedValue is int value ? value : (combo.SelectedItem as Material)?.Id;
        var material = materialId is null ? null : _db.Materials.Local.FirstOrDefault(item => item.Id == materialId);
        if (material is null)
            return;

        line.MaterialId = material.Id;
        line.Price = material.Price;
        if (line.Quantity <= 0)
            line.Quantity = 1;

        if (_db.Entry(line).State == EntityState.Detached)
        {
            _db.Add(line);
            Dispatcher.BeginInvoke(new Action(() =>
            {
                RefreshPurchaseLines();
                if (_blankLine is not null)
                {
                    PurchaseLinesGrid.SelectedItem = _blankLine;
                    PurchaseLinesGrid.ScrollIntoView(_blankLine);
                }
            }), DispatcherPriority.Background);
            return;
        }

        Dispatcher.BeginInvoke(new Action(() => PurchaseLinesGrid.Items.Refresh()), DispatcherPriority.Background);
    }

    private void RebindCurrentGrid()
    {
        if (_grid is null || _type is null)
            return;

        var set = typeof(AppDbContext).GetProperties()
            .FirstOrDefault(property => property.PropertyType.IsGenericType &&
                                        property.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>) &&
                                        property.PropertyType.GetGenericArguments()[0] == _type)
            ?.GetValue(_db);
        if (set is null)
            return;

        var local = set.GetType().GetProperty("Local")?.GetValue(set);
        var collection = local?.GetType().GetMethod("ToObservableCollection")?.Invoke(local, null);
        if (collection is null)
            return;

        _grid.ItemsSource = null;
        _grid.ItemsSource = (IEnumerable)collection;
    }

    private bool InitializeDefaults(object entity)
    {
        switch (entity)
        {
            case Product product:
                product.CategoryId = _db.ProductCategories.Local.First().Id;
                product.UnitId = _db.Units.Local.First().Id;
                product.StatusId = Id("active");
                break;
            case Material material:
                material.TypeId = _db.MaterialTypes.Local.First().Id;
                material.UnitId = _db.Units.Local.First().Id;
                break;
            case Supplier supplier:
                supplier.PaymentTermId = _db.PaymentTerms.Local.First().Id;
                break;
            case Employee employee:
                employee.PositionId = _db.Positions.Local.First().Id;
                employee.DepartmentId = _db.Departments.Local.First().Id;
                employee.RateTypeId = _db.RateTypes.Local.First().Id;
                employee.StatusId = Id("working");
                break;
            case Equipment equipment:
                equipment.TypeId = _db.EquipmentTypes.Local.First().Id;
                equipment.StatusId = Id("in_operation");
                break;
            case Warehouse warehouse:
                warehouse.TypeId = _db.WarehouseTypes.Local.First().Id;
                break;
            case PurchaseOrder order:
                order.Number = NextNumber("PO", _db.PurchaseOrders.Local.Select(item => item.Number));
                order.SupplierId = _db.Suppliers.Local.First().Id;
                order.StatusId = Id("draft");
                order.OrderDate = DateTime.UtcNow.Date;
                break;
            case ProductionOrder order:
                order.Number = NextNumber("PROD", _db.ProductionOrders.Local.Select(item => item.Number));
                order.ClientId = _db.Clients.Local.First().Id;
                order.ProductId = _db.Products.Local.First().Id;
                order.PriorityId = _db.Priorities.Local.First(item => item.Name == "Обычный").Id;
                order.StatusId = Id("planned");
                order.Deadline = DateTime.UtcNow.Date.AddDays(14);
                break;
            case QualityDefect defect:
                defect.ProductionOrderId = _productionId ?? _db.ProductionOrders.Local.First().Id;
                defect.DefectTypeId = _db.DefectTypes.Local.First().Id;
                defect.StatusId = Id("open");
                defect.DetectedAt = DateTime.UtcNow;
                break;
            case PurchaseOrderLine line:
                var orderId = _purchaseId
                    ?? (PurchaseOrdersGrid.SelectedItem as PurchaseOrder)?.Id
                    ?? _db.PurchaseOrders.Local.OrderByDescending(item => item.Id).FirstOrDefault()?.Id
                    ?? 0;
                if (orderId == 0)
                {
                    var newOrder = new PurchaseOrder
                    {
                        Number = NextNumber("PO", _db.PurchaseOrders.Local.Select(item => item.Number)),
                        SupplierId = _db.Suppliers.Local.First().Id,
                        StatusId = Id("draft"),
                        OrderDate = DateTime.UtcNow.Date
                    };
                    _db.Add(newOrder);
                    _db.SaveChanges();
                    _purchaseId = newOrder.Id;
                    orderId = newOrder.Id;
                }
                var defaultMaterial = _db.Materials.Local.First();
                line.PurchaseOrderId = orderId;
                line.MaterialId = defaultMaterial.Id;
                line.Price = defaultMaterial.Price;
                line.Quantity = 1;
                break;
            case ProductionStage stage:
                var productionId = _productionId ?? (ProductionOrdersGrid.SelectedItem as ProductionOrder)?.Id ?? 0;
                stage.ProductionOrderId = productionId;
                stage.OperationId = _db.Operations.Local.First().Id;
                stage.StatusId = Id("pending");
                stage.Sequence = _db.ProductionStages.Local.Where(item => item.ProductionOrderId == productionId)
                    .Select(item => item.Sequence).DefaultIfEmpty(0).Max() + 1;
                break;
            case User user:
                user.Login = "user" + (_db.Users.Local.Count + 1);
                break;
            case Role role:
                role.Code = "role" + (_db.Roles.Local.Count + 1);
                break;
        }

        return true;
    }

    private static string NextNumber(string prefix, IEnumerable<string> numbers)
    {
        var yearPrefix = $"{prefix}-{DateTime.UtcNow.Year}-";
        var next = numbers
            .Where(item => item.StartsWith(yearPrefix))
            .Select(item => int.TryParse(item[yearPrefix.Length..], out var number) ? number : 0)
            .DefaultIfEmpty(0)
            .Max() + 1;
        return $"{yearPrefix}{next:0000}";
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_grid?.SelectedItem is not object entity)
            return;

        if (MessageBox.Show("Удалить выбранную строку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _db.Remove(entity);
        RefreshFilteredGrids();
        UpdateCount();
        StatusText.Text = "Строка помечена на удаление";
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            CommitGrid();
            _db.SaveChanges();
            RefreshFilteredGrids();
            if (PurchaseLinesGrid is not null)
                RefreshPurchaseLines();
            if (StagesGrid is not null || ProductionDefectsGrid is not null)
                RefreshProductionDetails();
            UpdateCount();
            StatusText.Text = "Сохранено";
        }
        catch (Exception exception)
        {
            ErrorLog.Write(exception);
            MessageBox.Show(ErrorText.Describe(exception), "Ошибка сохранения",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CommitGrid()
    {
        _grid?.CommitEdit(DataGridEditingUnit.Cell, true);
        _grid?.CommitEdit(DataGridEditingUnit.Row, true);
    }

    private void ReloadButton_Click(object sender, RoutedEventArgs e)
    {
        _db.ChangeTracker.Clear();
        LoadContext();
        PrepareDisplayFields();
        BindData();
        StatusText.Text = "Данные перезагружены";
    }

    private void UpdateCount()
    {
        CountText.Text = _grid is null ? "" : $"Записей: {_grid.Items.Count}";
    }

    // ---------- Закупки ----------
    private void PurchaseOrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _purchaseId = (PurchaseOrdersGrid.SelectedItem as PurchaseOrder)?.Id;
        RefreshPurchaseLines();
    }

    private void RefreshPurchaseLines()
    {
        if (_purchaseId is null || _purchaseId == 0)
        {
            _blankLine = null;
            PurchaseLinesGrid.ItemsSource = null;
            return;
        }

        var lines = _db.PurchaseOrderLines.Local
            .Where(item => item.PurchaseOrderId == _purchaseId)
            .ToList();
        _blankLine = new PurchaseOrderLine
        {
            PurchaseOrderId = _purchaseId.Value,
            MaterialId = 0,
            Quantity = 1,
            Price = 0,
            Received = 0,
            Defect = 0
        };
        lines.Add(_blankLine);
        PurchaseLinesGrid.ItemsSource = lines;
        BindCombo(PurchaseLinesGrid, "Материал", _db.Materials.Local);
    }

    private void NewPurchaseButton_Click(object sender, RoutedEventArgs e)
    {
        var order = new PurchaseOrder
        {
            Number = NextNumber("PO", _db.PurchaseOrders.Local.Select(item => item.Number)),
            SupplierId = _db.Suppliers.Local.First().Id,
            StatusId = Id("draft"),
            OrderDate = DateTime.UtcNow.Date
        };
        _db.Add(order);
        _db.SaveChanges();
        _db.Add(new PurchaseOrderLine
        {
            PurchaseOrderId = order.Id,
            MaterialId = _db.Materials.Local.First().Id,
            Quantity = 1,
            Price = _db.Materials.Local.First().Price
        });
        _db.SaveChanges();
        PurchaseOrdersGrid.SelectedItem = order;
        _purchaseId = order.Id;
        RefreshPurchaseLines();
        StatusText.Text = "Создан черновик заказа";
    }

    private void SubmitPurchaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (PurchaseOrdersGrid.SelectedItem is not PurchaseOrder order)
            return;
        if (order.StatusId != Id("draft"))
        {
            MessageBox.Show("Отправить можно только черновик.");
            return;
        }
        order.StatusId = Id("ordered");
        _db.SaveChanges();
        StatusText.Text = "Заказ отправлен поставщику";
    }

    private void ReceivePurchaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (PurchaseOrdersGrid.SelectedItem is not PurchaseOrder order)
            return;
        if (order.StatusId != Id("ordered") && order.StatusId != Id("partially_received"))
        {
            MessageBox.Show("Приёмка доступна для заказанного заказа.");
            return;
        }

        var lines = _db.PurchaseOrderLines.Local.Where(item => item.PurchaseOrderId == order.Id).ToList();
        if (lines.Count == 0)
            return;

        var window = new ReceiptWindow(order, lines, _db) { Owner = this };
        if (window.ShowDialog() == true)
        {
            RefreshPurchaseLines();
            StatusText.Text = "Приёмка оформлена";
        }
    }

    // ---------- Производство ----------
    private void ProductionOrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        _productionId = (ProductionOrdersGrid.SelectedItem as ProductionOrder)?.Id;
        RefreshProductionDetails();
    }

    private void RefreshFilteredGrids()
    {
        RefreshPurchaseLines();
        RefreshProductionDetails();
    }

    private void RefreshProductionDetails()
    {
        StagesGrid.ItemsSource = _productionId is null
            ? null
            : _db.ProductionStages.Local.Where(item => item.ProductionOrderId == _productionId)
                .OrderBy(item => item.Sequence).ToList();
        ProductionDefectsGrid.ItemsSource = _productionId is null
            ? null
            : _db.QualityDefects.Local.Where(item => item.ProductionOrderId == _productionId).ToList();

        BindDetailCombos();
    }

    private void NewProductionButton_Click(object sender, RoutedEventArgs e)
    {
        var product = _db.Products.Local.First();
        var route = _db.TechRoutes.Local.FirstOrDefault(item => item.ProductId == product.Id && item.IsActive);
        if (route is null)
        {
            MessageBox.Show("Для продукции не задан технологический маршрут.");
            return;
        }

        var operations = _db.TechOperations.Local.Where(item => item.TechRouteId == route.Id)
            .OrderBy(item => item.Sequence).ToList();
        if (operations.Count == 0)
        {
            MessageBox.Show("В маршруте нет операций.");
            return;
        }

        var order = new ProductionOrder
        {
            Number = NextNumber("PROD", _db.ProductionOrders.Local.Select(item => item.Number)),
            ClientId = _db.Clients.Local.First().Id,
            ProductId = product.Id,
            Quantity = 1,
            PriorityId = _db.Priorities.Local.First(item => item.Name == "Обычный").Id,
            Deadline = DateTime.UtcNow.Date.AddDays(14),
            StatusId = Id("planned"),
            TechRouteId = route.Id
        };
        _db.Add(order);
        _db.SaveChanges();

        foreach (var operation in operations)
        {
            _db.Add(new ProductionStage
            {
                ProductionOrderId = order.Id,
                OperationId = operation.OperationId,
                Sequence = operation.Sequence,
                StatusId = Id("pending")
            });
        }
        _db.SaveChanges();
        ProductionOrdersGrid.SelectedItem = order;
        _productionId = order.Id;
        RefreshProductionDetails();
        StatusText.Text = "Создан производственный заказ";
    }

    private ProductionOrder? SelectedProduction => ProductionOrdersGrid.SelectedItem as ProductionOrder;

    private void StartProductionButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProduction is not ProductionOrder order)
            return;

        try
        {
            if (order.StatusId == Id("planned"))
            {
                IssueMaterials(order);
                var firstStage = _db.ProductionStages.Local
                    .Where(item => item.ProductionOrderId == order.Id)
                    .OrderBy(item => item.Sequence).FirstOrDefault();
                if (firstStage is not null && firstStage.StatusId == Id("pending"))
                    firstStage.StatusId = Id("in_progress");
            }

            order.StatusId = Id("in_progress");
            _db.SaveChanges();
            StatusText.Text = "Заказ запущен в работу";
        }
        catch (Exception exception)
        {
            ErrorLog.Write(exception);
            MessageBox.Show(ErrorText.Describe(exception), "Запуск производства",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void IssueMaterials(ProductionOrder order)
    {
        var main = _db.Warehouses.Local.FirstOrDefault(item => item.Code == "MAIN")
                   ?? throw new InvalidOperationException("Не найден основной склад.");
        var boms = _db.BillOfMaterials.Local.Where(item => item.ProductId == order.ProductId).ToList();
        foreach (var bom in boms)
        {
            var need = bom.Quantity * order.Quantity;
            var balance = _db.StockBalances.Local
                .FirstOrDefault(item => item.WarehouseId == main.Id && item.MaterialId == bom.MaterialId);
            if (balance is null || balance.Quantity < need)
                throw new InvalidOperationException("Недостаточно материала на основном складе. Материал ID: " + bom.MaterialId);
            balance.Quantity -= need;
        }
    }

    private void SetProductionStatus(string code, Func<ProductionOrder, string?>? validate = null)
    {
        if (SelectedProduction is not ProductionOrder order)
            return;

        var error = validate?.Invoke(order);
        if (error is not null)
        {
            MessageBox.Show(error);
            return;
        }

        order.StatusId = Id(code);
        _db.SaveChanges();
    }

    private void QualityProductionButton_Click(object sender, RoutedEventArgs e) =>
        SetProductionStatus("quality_control", order =>
            _db.ProductionStages.Local.Any(item => item.ProductionOrderId == order.Id && item.StatusId != Id("completed"))
                ? "Сначала завершите все этапы."
                : null);

    private void ReadyProductionButton_Click(object sender, RoutedEventArgs e) =>
        SetProductionStatus("ready_to_ship", order =>
            _db.QualityDefects.Local.Any(item => item.ProductionOrderId == order.Id &&
                                                 (item.StatusId == Id("open") || item.StatusId == Id("in_rework")))
                ? "Есть открытые дефекты."
                : null);

    private void ShipProductionButton_Click(object sender, RoutedEventArgs e) => SetProductionStatus("shipped");

    private void PauseProductionButton_Click(object sender, RoutedEventArgs e) => SetProductionStatus("paused");

    private void ReworkProductionButton_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedProduction is not ProductionOrder order)
            return;

        order.StatusId = Id("rework");
        foreach (var stage in _db.ProductionStages.Local.Where(item => item.ProductionOrderId == order.Id))
        {
            var hasDefect = _db.QualityDefects.Local.Any(item =>
                item.ProductionStageId == stage.Id && (item.StatusId == Id("open") || item.StatusId == Id("in_rework")));
            if (hasDefect)
                stage.StatusId = Id("rework");
        }
        _db.SaveChanges();
    }

    private void CancelProductionButton_Click(object sender, RoutedEventArgs e) => SetProductionStatus("cancelled");

    private void SetStageStatus(string code)
    {
        if (StagesGrid.SelectedItem is ProductionStage stage)
        {
            stage.StatusId = Id(code);
            _db.SaveChanges();
        }
    }

    private void StartStageButton_Click(object sender, RoutedEventArgs e) => SetStageStatus("in_progress");

    private void CompleteStageButton_Click(object sender, RoutedEventArgs e)
    {
        if (StagesGrid.SelectedItem is not ProductionStage stage)
            return;

        CommitGrid();
        stage.StatusId = Id("completed");
        if (stage.QuantityDefect > 0)
        {
            _db.Add(new QualityDefect
            {
                ProductionOrderId = stage.ProductionOrderId,
                ProductionStageId = stage.Id,
                DefectTypeId = _db.DefectTypes.Local.First().Id,
                Description = "Брак на этапе",
                Quantity = stage.QuantityDefect,
                StatusId = Id("open"),
                DetectedAt = DateTime.UtcNow
            });
        }
        _db.SaveChanges();
        RefreshProductionDetails();
    }

    private void AcceptStageButton_Click(object sender, RoutedEventArgs e) => SetStageStatus("completed");

    // ---------- Качество ----------
    private void DefectToReworkButton_Click(object sender, RoutedEventArgs e)
    {
        if (QualityDefectsGrid.SelectedItem is not QualityDefect defect)
            return;

        defect.StatusId = Id("in_rework");
        var order = _db.ProductionOrders.Local.FirstOrDefault(item => item.Id == defect.ProductionOrderId);
        if (order is not null)
            order.StatusId = Id("rework");
        if (defect.ProductionStageId is int stageId)
        {
            var stage = _db.ProductionStages.Local.FirstOrDefault(item => item.Id == stageId);
            if (stage is not null)
                stage.StatusId = Id("rework");
        }
        _db.SaveChanges();
    }

    private void SetDefectStatus(string code)
    {
        if (QualityDefectsGrid.SelectedItem is QualityDefect defect)
        {
            defect.StatusId = Id(code);
            _db.SaveChanges();
        }
    }

    private void AcceptDefectButton_Click(object sender, RoutedEventArgs e) => SetDefectStatus("accepted");

    private void RejectDefectButton_Click(object sender, RoutedEventArgs e) => SetDefectStatus("rejected");
}
