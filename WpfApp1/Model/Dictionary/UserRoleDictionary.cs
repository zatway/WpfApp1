using WpfApp1.Model.Enums;

namespace WpfApp1.Model.Dictionary;

public class UserRoleDictionary
{
    public static Dictionary<string, UserRole> StringForUserRole{ get; } = new Dictionary<string, UserRole>()
    {
        {"Администратор", UserRole.Admin},
        { "Менеджер", UserRole.Manager },
        { "Авторизированный клиент", UserRole.Client },
        { "Не авторизированный клиент", UserRole.Guest },
    }; 
    
    public static Dictionary<UserRole, string> UserRoleForString{ get; } = new Dictionary<UserRole, string>()
    {
        {UserRole.Admin, "Администратор"},
        { UserRole.Manager, "Менеджер" },
        { UserRole.Client, "Авторизированный клиент" },
        { UserRole.Guest, "Не авторизированный клиент" },
    }; 
}