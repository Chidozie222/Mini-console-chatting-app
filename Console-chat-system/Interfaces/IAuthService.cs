using Console_chat_system.Models;

namespace Console_chat_system.Interfaces;

public interface IAuthService
{
    public static abstract User Register();
    public static abstract User Login();
    public static abstract void GetAllUsers();
}