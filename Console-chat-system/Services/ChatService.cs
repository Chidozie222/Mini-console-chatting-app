using Console_chat_system.Interfaces;
using Console_chat_system.Models;
using Console_chat_system.Repositories;

namespace Console_chat_system.Services;

public class ChatService : IChatService
{
    public static bool SendMessage(string senderId, string receiverId)
    {
        string content;
        Console.WriteLine("Enter Message: ");
        content = Console.ReadLine();

        if (string.IsNullOrEmpty(content))
        {
            throw new Exception("Content is required");
        } else if (content == "q")
        {
            return true;
        }
        
        
        // User validateReceiverId = AuthRepository.GetUserByUserId(receiverId);
        // if (validateReceiverId  == null)
        // {
        //     throw  new Exception("Receiver not found");
        // }

        List<Message> messages = ChatRepository.ChatHistory(senderId, receiverId);
        ConsoleService.DisplayListOfMessages(messages, senderId);
        ChatRepository.CreateChat(senderId, receiverId, content);
        return false;
    }

    public static void Contacts(string senderId)
    {
        List<Message> messages = ChatRepository.GetContacts(senderId);
        List<User> users = new List<User>();

        if (messages == null)
        {
            Console.WriteLine("No contacts found");
        }
        else
        {
            foreach (Message message in messages)
            {
                if (message.SenderId == senderId)
                {
                    Console.WriteLine("Done");
                    users.Add(AuthRepository.GetUserByUserId(message.ReceiverId));
                }
                else
                {
                    users.Add(AuthRepository.GetUserByUserId(message.SenderId));
                }
            }
            
            ConsoleService.DisplayListOfUsers(users);
        }
    }
}