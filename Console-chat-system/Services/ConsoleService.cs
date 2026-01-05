using Console_chat_system.Interfaces;
using Console_chat_system.Models;
using Console_chat_system.Repositories;

namespace Console_chat_system.Services;

public class ConsoleService : IConsoleService
{
    public static void DisplayLoginOptions()
    {
        List<string> authOptions = new List<string>()
        {
            "1. Register",
            "2. Login",
            "3. Exit"
        };
        ConsoleRepository.DisplayOptions(authOptions);
    }

    public static void DisplayChatOptions(string username)
    {
        Console.WriteLine($"Welcome {username}");
        List<string> authOptions = new List<string>()
        {
            "1. Display all users",
            "2. Display all users that you are chatting",
            "3. chat",
            "4. Logout"
        };
        ConsoleRepository.DisplayOptions(authOptions);
    }

    public static void DisplayListOfUsers(List<User> users)
    {
        int skip = 0;
        int take = 5;
        bool displayAllUsers = false;
        int userInput;
        
        if (users.Count <= 5)
        {
            ConsoleRepository.DisplayUsers(users);
        }
        else
        {
            while (!displayAllUsers)
            {
                userInput = ConsoleRepository.AcceptUserInput();
                List<string> options = new List<string>()
                {
                    "1. Previous",
                    "2. Next",
                    "3. Exit"
                };
                ConsoleRepository.DisplayOptions(options);

                switch (userInput)
                {
                    case 1:
                        if (skip == 0)
                        {
                            Console.WriteLine("Cannot use the previous option now");
                        }
                        else
                        {
                            skip -= 5;
                            take -= 5;
                            ConsoleRepository.DisplayListOfUsers(users, skip, take);
                        }
                        break;
                    case 2:
                        if (take >= users.Count)
                        {
                            Console.WriteLine("Cannot use the Next option now"); 
                        }
                        else
                        {
                            skip += 5;
                            take += 5;
                            ConsoleRepository.DisplayListOfUsers(users, skip, take);
                        }
                        break;
                    case 3:
                        displayAllUsers = true;
                        break;
                }
            }
        }
    }

    public static void DisplayListOfMessages(List<Message> messages, string senderId)
    {
        if (messages == null || messages.Count == 0)
        {
            Console.WriteLine("No messages found");
        }
        else
        {
            ConsoleRepository.DisplayMessages(messages, senderId);
        }
    }

    public static void DisplayChat(string senderId)
    {
        bool activeChat = false;
        Console.WriteLine("Input the receiverId");
        string receiverId = Console.ReadLine();

        if (string.IsNullOrEmpty(receiverId))
        {
            throw new Exception("ReceiverId is required");
        }
        
        User validateReceiverId = AuthRepository.GetUserByUserId(receiverId);
        if (validateReceiverId  == null)
        {
            throw  new Exception("Receiver not found");
        }
        
        Console.WriteLine("if you want to quit chatting press q");

        while (!activeChat)
        {
            activeChat = ChatService.SendMessage(senderId, receiverId);
        }
        
    }
}