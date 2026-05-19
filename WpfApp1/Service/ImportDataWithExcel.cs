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
                        Articul = row.Cell(1).GetString(),
                        Name = row.Cell(2).GetString(),
                        UnitMeasure = row.Cell(3).GetString(),
                        Price = row.Cell(4).GetString(),
                        Postavshik = row.Cell(5).GetString(),
                        Manufacturer = row.Cell(6).GetString(),
                        Category = TovarCategoryDictionary.StringForTovarType[row.Cell(7).GetString()],
                        ActualSale = Int32.Parse(row.Cell(8).GetString()),
                        CountWithSclad = Int32.Parse(row.Cell(9).GetString()),
                        Description = row.Cell(10).GetString(),
                        PhotoPath = String.IsNullOrEmpty(row.Cell(11).GetString())
                            ? null
                            : Path.Combine(_importFolder, row.Cell(11).GetString()),
                    };
                    _dbContext.Tovars.Add(newTovar);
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
                        Role = UserRoleDictionary.StringForUserRole[row.Cell(1).GetString()],
                        FullName = row.Cell(2).GetString(),
                        Login = row.Cell(3).GetString(),
                        HashPassword = BCrypt.Net.BCrypt.HashPassword(row.Cell(4).GetString()),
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
                        Adress = row.Cell(1).GetString(),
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
                    var userId = FindUserIdForOrder(row.Cell(6).GetString());
                    if (userId is { } uid)
                    {
                        var newOrder = new Order()
                        {
                            Number = Int32.Parse(row.Cell(1).GetString()),
                            Date = row.Cell(3).GetDateTime(),
                            DeliveryDate = row.Cell(4).GetDateTime(),
                            UserId = uid,
                            PvzId = Int32.Parse(row.Cell(5).GetString()),
                            CodeForGetting = row.Cell(7).GetString(),
                            Status = OrderStatusDictionary.StringForOrderStatus[row.Cell(8).GetString().Trim()],
                        };
                        _dbContext.Orders.Add(newOrder);
                        _dbContext.SaveChanges();
                        CreateOrderItem(row.Cell(2).GetString(), newOrder.Id);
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
}
