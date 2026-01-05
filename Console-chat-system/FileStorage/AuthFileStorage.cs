using System.Text.Json;
using Console_chat_system.Models;

namespace Console_chat_system.FileStorage;

public class AuthFileStorage
{
    
    private static string _authFileName;
    private static string _authFilePath;

    private void CreateAuthFile()
    {
        _authFileName = Path.Combine(_authFilePath, "authfile.json");
        if (!File.Exists(_authFileName))
        {
            Console.WriteLine("Creating file " + _authFileName);
            var file = File.Create(_authFileName);
            file.Close();
            File.WriteAllText(_authFileName, "[]");
        } 
    }

    public AuthFileStorage()
    {
        _authFilePath = Path.Combine(Directory.GetCurrentDirectory(), "store");
        if (!Directory.Exists(_authFilePath))
        {
            Console.WriteLine("Creating directory " + _authFilePath);
            Directory.CreateDirectory(_authFilePath);
            CreateAuthFile();
        }
        else
        {
            CreateAuthFile();
        }
    }
    
    public static void Save(List<User> users)
    {
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(_authFileName, json);
    }

    public static List<User> Load()
    {
        string data = File.ReadAllText(_authFileName);
        if (string.IsNullOrWhiteSpace(data))
        {
            return new List<User>();
        }
        var json = JsonSerializer.Deserialize<List<User>>(data);
        
        return json ?? new List<User>();
    }
}