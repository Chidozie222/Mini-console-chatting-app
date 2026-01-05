using Console_chat_system.Models;

namespace Console_chat_system.Interfaces;

public interface IConsoleService
{
    public static abstract void DisplayLoginOptions();
    public static abstract void DisplayChatOptions(string username);
    public static abstract void DisplayListOfUsers(List<User> users);
    public static abstract void DisplayListOfMessages(List<Message> messages,string senderId);
    public static abstract void DisplayChat(string senderId);
}