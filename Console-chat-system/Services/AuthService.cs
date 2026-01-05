using Console_chat_system.Interfaces;
using Console_chat_system.Models;
using Console_chat_system.Repositories;

namespace Console_chat_system.Services;

public class AuthService : IAuthService
{
    public static User Register()
    {
        User result = AuthRepository.UserInformationForRegister();
        return result;
    }

    public static User Login()
    {
        User result = AuthRepository.UserInformationForLogin();
        return result;
    }
    
    public static void GetAllUsers()
    {
        List<User> users =  AuthRepository.DisplayAllUser();

        if (users == null || users.Count == 0)
        {
            Console.WriteLine("No users found");
        }
        else
        {
            ConsoleService.DisplayListOfUsers(users);
        }
    }
}