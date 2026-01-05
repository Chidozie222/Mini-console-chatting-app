using Console_chat_system.FileStorage;
using Console_chat_system.Models;
using Console_chat_system.Repositories;
using Console_chat_system.Services;

namespace Console_chat_system;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            new AuthFileStorage();
            new MessageFileStorage();
            new AuthRepository();
            new ChatRepository();
            bool isActive = true;
            bool isLoggedIn = false;
            
            User user = new User() ;
            int userInput;
            while (isActive)
            {
                if (!isLoggedIn)
                {
                    ConsoleService.DisplayLoginOptions();
                    userInput = ConsoleRepository.AcceptUserInput();
                    switch (userInput)
                    {
                        case 1:
                            user = AuthService.Register();
                            isLoggedIn = true;
                            Console.WriteLine("Registered");
                            break;
                        case 2:
                            user = AuthService.Login();
                            isLoggedIn = true;
                            Console.WriteLine("Logged in");
                            break;
                        case 3:
                            isActive = false;
                            break;
                    }
                }
                else
                {
                    ConsoleService.DisplayChatOptions(user.FullName);
                    userInput = ConsoleRepository.AcceptUserInput();
                    // Console.WriteLine($"Name: {user.FullName} and ID: {user.UserId}");
                    switch (userInput)
                    {
                        case 1:
                            AuthService.GetAllUsers();
                            break;
                        case 2:
                            ChatService.Contacts(user.UserId);
                            break;
                        case 3:
                            ConsoleService.DisplayChat(user.UserId);
                            break;
                        case 4:
                            isLoggedIn = false;
                            user = null;
                            break;
                            
                    }
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw;
        }
    }
}