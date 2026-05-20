using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace WpfApp1.Service;

public static class DeleteImage
{
    private static string _importFolder = Path.Combine(AppContext.BaseDirectory, "ImportFIles");

    public static void DeleteImageForPath(string? path)
    {
        try
        {
            if (path == null) return;
            File.Delete(Path.Combine(_importFolder, path));
        }
        catch (Exception e)
        {
            MessageBox.Show("Ошибка", e.Message);
        }
    }
}