using Console_chat_system.FileStorage;
using Console_chat_system.Interfaces;
using Console_chat_system.Models;

namespace Console_chat_system.Repositories;

public class AuthRepository : IAuthRepository
{
    private static List<User> _users = new List<User>();

    public AuthRepository()
    {
        _users = AuthFileStorage.Load();
    }
    
    private static string GenerateUniqueId()
    {
        string uniqueId = Guid.NewGuid().ToString();
        User CheckUserExists = GetUserByUserId(uniqueId);
        if (CheckUserExists != null)
        {
            GenerateUniqueId();
        }
        return uniqueId;
    }
    public static User UserInformationForRegister()
    {
        string UserId, FullName, Email, PhoneNumber, userName, Password;
        
        Console.Write("Input Full Name: ");
        FullName = Console.ReadLine();
        Console.Write("Input Email: ");
        Email = Console.ReadLine();
        Console.Write("Input Phone Number: ");
        PhoneNumber = Console.ReadLine();
        Console.Write("Input Username: ");
        userName = Console.ReadLine();
        Console.Write("Input Password: ");
        Password = Console.ReadLine();

        if (string.IsNullOrEmpty(FullName) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(PhoneNumber) || string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(Password))
        {
            throw new Exception("Please enter all fields");
        }
        
        UserId = GenerateUniqueId();
        
        User data = _users.FirstOrDefault(u => u.UserName == userName);
        if (data != null)
        {
            throw new Exception("Username already exists");
        }

        User res = new User()
        {
            UserId = UserId,
            FullName = FullName,
            Email = Email,
            PhoneNumber = PhoneNumber,
            Password = Password,
            UserName = userName
        };
        
        bool result = Register(res);

        if (result)
        {
            return res;
        }
        else
        {
            throw new Exception("Registration failed");
        }
    }

    public static User UserInformationForLogin()
    {
        string userName, Password;
        
        Console.Write("Input Username: "); 
        userName = Console.ReadLine();
        Console.Write("Input Password: ");
        Password = Console.ReadLine();

        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(Password))
        {
            throw new Exception("Please enter all fields");
        }

        User result = Login(userName, Password);

        if (result == null)
        {
            throw new Exception("Username or password is incorrect");
        }
        
        return result;
    }

    public static User GetUserByUsername(string username)
    {
        User res = _users.FirstOrDefault(u => u.UserName == username);
        return res;
    }

    public static User GetUserByUserId(string UserId)
    {
        User user = _users.FirstOrDefault(u => u.UserId == UserId);
        return user;
    }

    public static bool Register(User user)
    {
        _users.Add(user);
        AuthFileStorage.Save(_users);
        return true;
    }

    public static User Login(string username, string password)
    {
        User res = _users.FirstOrDefault(u => u.UserName == username);

        bool ValidatePassword = res.Password == password;

        if (ValidatePassword)
        {
            Console.WriteLine("Login Successful");
            return  res;
        }
        else
        {
            Console.WriteLine("Login Failed");
            return null;
        }
    }

    public static List<User> DisplayAllUser()
    {
        return _users;
    }
}