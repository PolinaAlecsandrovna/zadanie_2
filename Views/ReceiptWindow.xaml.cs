using System.Windows;
using System.Windows.Controls;

namespace ProdLogMinimal;

public partial class ReceiptWindow : Window
{
    private readonly PurchaseOrder _order;
    private readonly List<PurchaseOrderLine> _lines;
    private readonly AppDbContext _db;
    private readonly List<ReceiptRow> _rows = [];

    public ReceiptWindow(PurchaseOrder order, List<PurchaseOrderLine> lines, AppDbContext db)
    {
        InitializeComponent();
        _order = order;
        _lines = lines;
        _db = db;

        var supplier = db.Suppliers.Local.FirstOrDefault(item => item.Id == order.SupplierId);
        OrderText.Text = $"{order.Number} · {supplier?.Name}";

        WarehouseBox.ItemsSource = db.Warehouses.Local.ToList();
        WarehouseBox.SelectedItem = db.Warehouses.Local.FirstOrDefault(item => item.Code == "MAIN")
                                     ?? db.Warehouses.Local.FirstOrDefault();

        foreach (var line in lines)
        {
            var material = db.Materials.Local.FirstOrDefault(item => item.Id == line.MaterialId);
            _rows.Add(new ReceiptRow
            {
                Line = line,
                MaterialName = material is null ? $"Материал #{line.MaterialId}" : $"{material.Code} · {material.Name}",
                Ordered = line.Quantity,
                Received = line.Received
            });
        }
        LinesGrid.ItemsSource = _rows;
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            LinesGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            LinesGrid.CommitEdit(DataGridEditingUnit.Row, true);

            if (WarehouseBox.SelectedItem is not Warehouse warehouse)
                throw new InvalidOperationException("Выберите склад приёмки.");

            var activeRows = _rows.Where(item => item.Quantity > 0).ToList();
            if (activeRows.Count == 0)
                throw new InvalidOperationException("Укажите количество хотя бы по одной строке.");

            foreach (var row in activeRows)
            {
                if (row.Quantity < 0 || row.Defect < 0 || row.Defect > row.Quantity)
                    throw new InvalidOperationException("Некорректное количество или брак.");
                if (row.Received + row.Quantity > row.Ordered + 0.0005m)
                    throw new InvalidOperationException($"По материалу «{row.MaterialName}» принято больше, чем заказано.");
            }

            var receipt = new PurchaseReceipt
            {
                Number = $"PR-{DateTime.UtcNow.Year}-{_db.PurchaseReceipts.Local.Count + 1:0000}",
                PurchaseOrderId = _order.Id,
                WarehouseId = warehouse.Id,
                Date = DateTime.UtcNow.Date
            };
            _db.Add(receipt);
            _db.SaveChanges();

            var defectWarehouse = _db.Warehouses.Local.FirstOrDefault(item => item.Code == "DEFECT");
            foreach (var row in activeRows)
            {
                var good = row.Quantity - row.Defect;
                row.Line.Received += row.Quantity;
                row.Line.Defect += row.Defect;
                _db.Add(new PurchaseReceiptLine
                {
                    PurchaseReceiptId = receipt.Id,
                    PurchaseOrderLineId = row.Line.Id,
                    Quantity = row.Quantity,
                    Defect = row.Defect
                });

                AddStock(warehouse.Id, row.Line.MaterialId, good);
                if (row.Defect > 0 && defectWarehouse is not null)
                    AddStock(defectWarehouse.Id, row.Line.MaterialId, row.Defect);
            }

            var receivedStatus = _db.Statuses.Local.First(item => item.Code == "received").Id;
            var partialStatus = _db.Statuses.Local.First(item => item.Code == "partially_received").Id;
            _order.StatusId = _lines.All(item => item.Received + 0.0005m >= item.Quantity)
                ? receivedStatus
                : partialStatus;

            _db.SaveChanges();
            DialogResult = true;
        }
        catch (Exception exception)
        {
            ErrorLog.Write(exception);
            MessageBox.Show(ErrorText.Describe(exception), "Приёмка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddStock(int warehouseId, int materialId, decimal quantity)
    {
        if (quantity == 0)
            return;

        var balance = _db.StockBalances.Local
            .FirstOrDefault(item => item.WarehouseId == warehouseId && item.MaterialId == materialId);
        if (balance is null)
        {
            balance = new StockBalance { WarehouseId = warehouseId, MaterialId = materialId };
            _db.Add(balance);
        }
        balance.Quantity += quantity;
    }

    private sealed class ReceiptRow
    {
        public PurchaseOrderLine Line { get; init; } = null!;
        public string MaterialName { get; init; } = "";
        public decimal Ordered { get; init; }
        public decimal Received { get; init; }
        public decimal Quantity { get; set; }
        public decimal Defect { get; set; }
    }
}
