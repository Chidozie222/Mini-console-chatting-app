using Console_chat_system.Models;

namespace Console_chat_system.Interfaces;

public interface IConsoleRepository
{
    public static abstract int AcceptUserInput();
    public static abstract void DisplayOptions(List<string> options);
    public static abstract void DisplayUsers (List<User> users);
    public static abstract void DisplayListOfUsers(List<User> users, int skip, int take);
    public static abstract void DisplayMessages(List<Message> messages, string senderId);
}