using System.Globalization;
using System.IO;
using ClosedXML.Excel;
using ClosedXML.Graphics;using WpfApp1.Db;
using WpfApp1.Model;
using WpfApp1.Model.Dictionary;

namespace WpfApp1.Service;

public class ImportDataWithExcel
{
    private string _importFolder = Path.Combine(AppContext.BaseDirectory, "ImportFIles");

    
    private readonly string _tovarExcelPath;
    private readonly string _usersExcelPath;
    private readonly string _ordersExcelPath;
    private readonly string _pvzExcelPath;
    private readonly MyDbContext _dbContext;

    public ImportDataWithExcel(MyDbContext dbContext)
    {
        EnsureGraphicEngine();
        _dbContext = dbContext;
        _tovarExcelPath = Path.Combine(_importFolder, "Tovar.xlsx");
        _usersExcelPath = Path.Combine(_importFolder, "user_import.xlsx");
        _ordersExcelPath = Path.Combine(_importFolder, "Заказ_import.xlsx");
        _pvzExcelPath = Path.Combine(_importFolder, "Пункты выдачи_import.xlsx");
    }
    
    private static void EnsureGraphicEngine()
    {
        var arialPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            "arial.ttf");

        using var fontStream = new MemoryStream(File.ReadAllBytes(arialPath));
        LoadOptions.DefaultGraphicEngine = DefaultGraphicEngine.CreateOnlyWithFonts(fontStream);
    }

    public void ImportTovarData()
    {
        if (!File.Exists(_tovarExcelPath))
            throw new FileNotFoundException("Не найден файл товаров", _tovarExcelPath);

        var workbook = new XLWorkbook(_tovarExcelPath);
        
        if(!_dbContext.Tovars.Any())
        {
            var worksheet = workbook.Worksheet(1);
            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                try
                {
                    var newTovar = new Tovar()
                    {
                        Articul = GetRowValue(row, 1, "String"),
                        Name = GetRowValue(row, 2, "String"),
                        UnitMeasure = GetRowValue(row, 3, "String"),
                        Price = GetRowValue(row, 4, "Double"),
                        Postavshik = GetRowValue(row, 5, "String"),
                        Manufacturer = GetRowValue(row, 6, "String"),
                        Category = TovarCategoryDictionary.StringForTovarType[GetRowValue(row, 7, "String")],
                        ActualSale = GetRowValue(row, 8, "Int"),
                        CountWithSclad = GetRowValue(row, 9, "Int"),
                        Description = GetRowValue(row, 10, "String"),
                        PhotoPath = String.IsNullOrEmpty(GetRowValue(row, 11, "String"))
                            ? null
                            : Path.Combine(_importFolder, GetRowValue(row, 11, "String")),
                    };
                    _dbContext.Tovars.Add(newTovar);
                    
                    _dbContext.Tovars.Where(t => t.Name.Contains("Хуй")).Select(t => t.Name).ToList();
                }
                catch(Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            _dbContext.SaveChanges();
        }
    }
    
    public void ImportUsersData()
    {
        if (!File.Exists(_usersExcelPath))
            throw new FileNotFoundException("Не найден файл пользователей", _usersExcelPath);

        var workbook = new XLWorkbook(_usersExcelPath);
        
        if(!_dbContext.Users.Any())
        {
            var worksheet = workbook.Worksheet(1);
            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                try
                {
                    var newUser = new User()
                    {
                        Role = UserRoleDictionary.StringForUserRole[GetRowValue(row, 1, "String")],
                        FullName = GetRowValue(row, 2, "String"),
                        Login = GetRowValue(row, 3, "String"),
                        HashPassword = BCrypt.Net.BCrypt.HashPassword(GetRowValue(row, 4, "String")),
                    };
                    _dbContext.Users.Add(newUser);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            _dbContext.SaveChanges();

        }
    }
    
    public void ImportPvzData()
    {
        if (!File.Exists(_pvzExcelPath))
            throw new FileNotFoundException("Не найден файл ПВЗ", _pvzExcelPath);

        var workbook = new XLWorkbook(_pvzExcelPath);
        
        if(!_dbContext.Pvzs.Any())
        {
            var worksheet = workbook.Worksheet(1);
            foreach (var row in worksheet.RowsUsed())
            {
                try
                {
                    var newPvz = new Pvz()
                    {
                        Adress = GetRowValue(row, 1, "String"),
                    };
                    _dbContext.Pvzs.Add(newPvz);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
            _dbContext.SaveChanges();
        }
    }
    
    public void ImportOrderData()
    {
        if (!File.Exists(_ordersExcelPath))
            throw new FileNotFoundException("Не найден файл заказов", _ordersExcelPath);

        var workbook = new XLWorkbook(_ordersExcelPath);
        
        if(!_dbContext.Orders.Any())
        {
            var worksheet = workbook.Worksheet(1);
            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                try
                {
                    var userId = FindUserIdForOrder( GetRowValue(row, 6, "String"));
                    if (userId is { } uid)
                    {
                        var newOrder = new Order()
                        {
                            Number =  GetRowValue(row, 1, "Int"),
                            Date = GetRowValue(row, 3, "Date"),
                            DeliveryDate = GetRowValue(row, 4, "Date"),
                            UserId = uid,
                            PvzId = GetRowValue(row, 5, "Int"),
                            CodeForGetting = GetRowValue(row, 7, "String"),
                            Status = OrderStatusDictionary.StringForOrderStatus[GetRowValue(row, 8, "String")],
                        };
                        _dbContext.Orders.Add(newOrder);
                        _dbContext.SaveChanges();
                        CreateOrderItem(GetRowValue(row, 2, "String"), newOrder.Id);
                    }
                    else Console.WriteLine("Не найден пользователь для заказа");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
    }

    private void CreateOrderItem(string articulOrder, int orderId)
    {
        var parts = articulOrder.Split(',', StringSplitOptions.TrimEntries);
        for (int i = 0; i < parts.Length; i += 2)
        {
            try
            {
                var articul = parts[i];
                var count = int.Parse(parts[i + 1]);
                var tovar = _dbContext.Tovars.FirstOrDefault(x => x.Articul == articul);
                if (tovar == null)
                    continue;
                _dbContext.OrderItems.Add(new OrderItem
                {
                    TovarId = tovar.Id,
                    OrderId = orderId,
                    Count = count,
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
    }
    
    private int? FindUserIdForOrder(string fullName)
    {
        return _dbContext.Users.FirstOrDefault(u => u.FullName == fullName)?.Id;
    }

    private dynamic GetRowValue( IXLRow? row, int columnIndex, string? ValueType)
    {
        return ValueType switch
        {
            "Int" => int.Parse(row.Cell(columnIndex).GetString()),
            "Double" => double.Parse(row.Cell(columnIndex).GetString()),
            "Date" => row.Cell(columnIndex).GetDateTime(),
            _ => row.Cell(columnIndex).GetString().Trim()
        };
    }
}
