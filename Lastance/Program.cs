using System;
using System.Text.RegularExpressions;

class User
{
    private static int _lastId = 0;

    public int Id { get; }
    public string Fullname { get; set; }

    private string _email;
    public string Email
    {
        get => _email;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email can't be empty.");
            _email = value;
        }
    }

    private string _password;
    public string Password
    {
        get => _password;
        set
        {
            if (!PasswordChecker(value))
                throw new ArgumentException("Password does not meet the criteria.");
            _password = value;
        }
    }

    public int Age { get; set; }

    // Constructor
    public User(string email, string password)
    {
        Id = ++_lastId;
        Email = email; // will validate
        Password = password; // will validate
    }

    // Password check method
    public bool PasswordChecker(string password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            return false;

        bool hasUpper = false, hasLower = false, hasDigit = false;
        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;

            if (hasUpper && hasLower && hasDigit)
                return true;
        }
        return false;
    }

    public string GetInfo()
    {
        return $"Id: {Id}, Fullname: {Fullname}, Email: {Email}";
    }
}

class Program
{
    static void Main()
    {
        const int userCount = 3;
        User[] users = new User[userCount];

        for (int i = 0; i < userCount; i++)
        {
            Console.WriteLine($"User {i + 1} information:");

            Console.Write("Fullname: ");
            string fullname = Console.ReadLine();

            string email;
            while (true)
            {
                Console.Write("Email: ");
                email = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(email)) break;
                Console.WriteLine("Email cannot be empty. Please enter again.");
            }

            string password;
            while (true)
            {
                Console.Write("Password: ");
                password = Console.ReadLine();

                try
                {
                    User tempUser = new User(email, password); // password check here
                    // If no exception, password valid
                    users[i] = tempUser;
                    users[i].Fullname = fullname;
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message} Please enter the password again.");
                }
            }

            Console.WriteLine();
        }

        // Menu loop
        while (true)
        {
            Console.WriteLine("Menu:");
            Console.WriteLine("1. Show all users");
            Console.WriteLine("2. Get info by id");
            Console.WriteLine("0. Quit");
            Console.Write("Select an option: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            if (input == "0")
                break;

            if (input == "1")
            {
                foreach (var user in users)
                {
                    Console.WriteLine(user.GetInfo());
                }
                Console.WriteLine();
            }
            else if (input == "2")
            {
                Console.Write("Enter user Id: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    User foundUser = Array.Find(users, u => u.Id == id);
                    if (foundUser != null)
                    {
                        Console.WriteLine(foundUser.GetInfo());
                    }
                    else
                    {
                        Console.WriteLine("User with this Id not found.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Id entered.");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Invalid option, please try again.\n");
            }
        }
    }
}
