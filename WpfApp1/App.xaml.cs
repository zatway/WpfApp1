using System.Configuration;
using System.Data;
using System.Text;
using System.Windows;
using WpfApp1.Db;
using WpfApp1.Service;

namespace WpfApp1;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        var context = new MyDbContext();
        try
        {
            bool wasCreated = context.Database.EnsureCreated();
            if(wasCreated)
            {
                var i = new ImportDataWithExcel(context);
                i.ImportTovarData();
                i.ImportUsersData();
                i.ImportPvzData();
                i.ImportOrderData();
            }
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message);
            throw;
        }
        base.OnStartup(e);
    }
}