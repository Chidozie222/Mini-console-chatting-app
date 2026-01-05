using Console_chat_system.Models;

namespace Console_chat_system.Interfaces;

public interface IAuthRepository
{
    public static abstract User UserInformationForRegister();
    public static abstract User UserInformationForLogin();
    public static abstract User GetUserByUsername(string username);
    public static abstract User GetUserByUserId(string UserId);
    public static abstract bool Register(User user);
    public static abstract User Login(string username, string password);
    public static abstract List<User> DisplayAllUser();
}