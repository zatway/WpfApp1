using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WpfApp1.Service;

public static class ImageHelper
{
    public static BitmapImage Load(string path)
    {
        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch (Exception ex)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(Path.Combine(AppContext.BaseDirectory, "ImportFiles", "picture.png"), UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
    }
    
    public static void DeleteImageForPath(string? path)
    {
        try
        {
            if (path == null) return;
            File.Delete(path);
        }
        catch (Exception e)
        {
            MessageBox.Show("Ошибка", e.Message);
        }
    }
}