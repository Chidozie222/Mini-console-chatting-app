using Console_chat_system.Models;

namespace Console_chat_system.Interfaces;

public interface IChatRepository
{
    public static abstract void CreateChat(string senderId, string receiverId, string content);
    public static abstract List<Message> ChatHistory(string senderId, string receiverId);
    public static abstract List<Message> GetContacts(string senderId);
}