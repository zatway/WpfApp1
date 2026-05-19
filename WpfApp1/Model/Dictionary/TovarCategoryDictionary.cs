using WpfApp1.Model.Enums;

namespace WpfApp1.Model.Dictionary;

public static class TovarCategoryDictionary
{
    public static Dictionary<string, Category> StringForTovarType { get; } = new Dictionary<string, Category>()
    {
        {"Женская обувь", Category.WomanBoots},
        { "Мужская обувь", Category.ManBoots }
    }; 
    
    public static Dictionary<Category, string> TovarTypeForString { get; } = new Dictionary<Category, string>()
    {
        {Category.WomanBoots, "Женская обувь"},
        { Category.ManBoots, "Мужская обувь" }
    };
}