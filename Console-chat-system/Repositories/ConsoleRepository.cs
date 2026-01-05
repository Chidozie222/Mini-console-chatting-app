using Console_chat_system.Interfaces;
using Console_chat_system.Models;

namespace Console_chat_system.Repositories;

public class ConsoleRepository : IConsoleRepository
{
    public static int AcceptUserInput()
    {
        string userInput = Console.ReadLine();
        if (string.IsNullOrEmpty(userInput))
        {
            throw new Exception("Please enter a valid input");
        }
        int result = Convert.ToInt32(userInput);
        if (result <= 0)
        {
            throw new Exception("Invalid input");
        }
        return result;
    }

    public static void DisplayOptions(List<string> options)
    {
        if (options == null || options.Count == 0)
        {
            throw new Exception("No options provided");
        }
        
        Console.WriteLine($"select an option from 1 to {options.Count}: ");

        foreach (string option in options)
        {
            Console.WriteLine(option);
        }
    }

    public static void DisplayUsers(List<User> users)
    {
        foreach (var user in users)
        {
            Console.WriteLine($"Name: {user.FullName} and Id: {user.UserId}");
        }
    }

    public static void DisplayListOfUsers(List<User> users, int skip, int take)
    {
        List<User>  userList = users.Skip(skip).Take(take).ToList();

        foreach (var user in userList)
        {
            Console.WriteLine($"Name: {user.FullName} and Id: {user.UserId}"); 
        }
    }

    public static void DisplayMessages(List<Message> messages, string senderId)
    {
        foreach (var message in messages)
        {
            User user = new User();
            string name = null;
            if (message.SenderId == senderId)
            {
                name = "You";
            }
            else
            {
                user = AuthRepository.GetUserByUserId(senderId); 
            }

            string mainName = string.IsNullOrWhiteSpace(name) ? user.FullName : name;
            Console.WriteLine($"{message.CreatedAt}|{mainName}|{message.MessageId}: {message.Content}");
        }
    }
}