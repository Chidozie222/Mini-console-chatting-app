using System.Text.Json;
using Console_chat_system.Models;

namespace Console_chat_system.FileStorage;

public class MessageFileStorage
{
    private static string _messageFileName;
    private static string _messageFilePath;

    private void CreateMessageFile()
    {
        _messageFileName = Path.Combine(_messageFilePath, "messagefile.json");
        if (!File.Exists(_messageFileName))
        {
            Console.WriteLine("Creating file " + _messageFileName);
            var file = File.Create(_messageFileName);
            file.Close();
            File.WriteAllText(_messageFileName, "[]");
        } 
    }
    
    public MessageFileStorage()
    {
        _messageFilePath = Path.Combine(Directory.GetCurrentDirectory(), "store");
        if (!Directory.Exists(_messageFilePath))
        {
            Console.WriteLine("Creating directory " + _messageFilePath);
            Directory.CreateDirectory(_messageFilePath);
            CreateMessageFile();
        }
        else
        {
            CreateMessageFile();
        }
    }
    
    public static void Save(List<Message> messages)
    {
        string json = JsonSerializer.Serialize(messages, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_messageFileName, json);
    }
    
    public static List<Message> Load()
    {
        string data = File.ReadAllText(_messageFileName);
        if (string.IsNullOrWhiteSpace(data))
        {
            return new List<Message>();
        }
        var json = JsonSerializer.Deserialize<List<Message>>(data);
        
        return json ?? new List<Message>();
    }
}