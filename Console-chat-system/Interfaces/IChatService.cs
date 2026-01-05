namespace Console_chat_system.Interfaces;

public interface IChatService
{
    public static abstract bool SendMessage(string senderId, string receiverId);
    public static abstract void Contacts(string senderId);
}