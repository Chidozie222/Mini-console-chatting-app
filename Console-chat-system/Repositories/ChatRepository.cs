using Console_chat_system.FileStorage;
using Console_chat_system.Interfaces;
using Console_chat_system.Models;

namespace Console_chat_system.Repositories;

public class ChatRepository : IChatRepository
{
    private static List<Message> _messages;

    public ChatRepository()
    {
        _messages = MessageFileStorage.Load();
    }
    
    private static string GenerateUniqueId()
    {
        string uniqueId = Guid.NewGuid().ToString();
        Message CheckUserExists = _messages.FirstOrDefault(mse => mse.MessageId == uniqueId);
        if (CheckUserExists != null)
        {
            GenerateUniqueId();
        }
        return uniqueId;
    }
    public static void CreateChat(string senderId, string receiverId, string content)
    {
        string uniqueId = GenerateUniqueId();

        Message message = new Message()
        {
            MessageId = uniqueId,
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content
        };
        
        _messages.Add(message);
        MessageFileStorage.Save(_messages);
    }

    public static List<Message> ChatHistory(string senderId, string receiverId)
    {
        List<Message> messages = _messages.FindAll(mse =>
        {
            bool first = mse.SenderId == senderId && mse.ReceiverId == receiverId;
            bool second = mse.SenderId == receiverId && mse.ReceiverId == senderId;
            return  first || second;
        });
        
        return messages;
    }

    public static List<Message> GetContacts(string senderId)
    {
        List<Message> messages = _messages.FindAll(mse => mse.SenderId == senderId || mse.ReceiverId == senderId);
        
        return messages;
    }
}