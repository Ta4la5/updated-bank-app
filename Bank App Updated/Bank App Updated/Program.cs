using System;
using System.Collections.Generic;

namespace Bank_App
{
    // 👇 User class (very important)
    class User
    {
        public int Id;
        public string Username;
        public string Password;
        public long Balance;
        public long Accountnumber;
        public long WithdrawalLimit = 50000; // 👈 optional withdrawal limit
        public long TransferLimit = 10000000; // 👈 optional transfer limit
    }

    internal class Program
    {
        // 👇 List of users (shared data)
        static List<User> users = new List<User>();

        // 👇 Keep track of logged-in user
        static User currentUser;

        static void SeedUsers()
        {
            users.Add(new User { 
                Id = 1,
                Username = "tolu7", 
                Password = "password", 
                Balance = 1000,
                Accountnumber = 1123456789L
            });
            users.Add(new User { 
                Id = 2,
                Username = "tolu8", 
                Password = "pass", 
                Balance = 500,
                Accountnumber = 1234567890L
            });
        }

        static void CreateAccount()
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            // Check if username exists
            foreach (User user in users)
            {
                if (user.Username == username)
                {
                    Console.WriteLine("Username already exists!");
                    CreateAccount();
                    return;
                }
            }

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            Console.Write("Confirm password: ");
            string confirm = Console.ReadLine();

            if (password != confirm)
            {
                Console.WriteLine("Passwords do not match.");
                CreateAccount();
                return;
            }

            users.Add(new User
            {
                Id = users.Count+1,
                Username = username,
                Password = password,
                Balance = 0,
                Accountnumber = Random.Shared.NextInt64(1_000_000_000L, 10_000_000_000L) // 👈 random account number
            });

            Console.WriteLine("Account created successfully!");
            Console.WriteLine("Your Account Number is: " + users[users.Count - 1].Accountnumber);
            Login();
        }

        static void Login()
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    Console.WriteLine("Login successful!");
                    currentUser = user; // 👈 VERY IMPORTANT
                    return;
                }
            }

            Console.WriteLine("Invalid login.");
            Console.Write("Try again or create account? (try/new): ");
            string choice = Console.ReadLine();

            if (choice.ToLower() == "new")
            {
                CreateAccount();
            }
            else
            {
                Login();
            }
        }

        static void Balance()
        {
            Console.WriteLine($"Your balance is: ${currentUser.Balance}");
        }

        static void Deposit()
        {
            Console.Write("Enter amount: ");
            if (long.TryParse(Console.ReadLine(), out long amount))
            {
                currentUser.Balance += amount;
                Console.WriteLine($"Deposit successful! New balance: ${currentUser.Balance}");
            }
            else
            {
                Console.WriteLine("Invalid amount.");
                Deposit();
            }
        }

        static void Withdraw()
        {
            Console.WriteLine($"Your current withdrawal limit is: ${currentUser.WithdrawalLimit}");
            Console.Write("Enter amount: ");
            if (long.TryParse(Console.ReadLine(), out long amount))
            {
                if (amount > currentUser.Balance)
                {
                    Console.WriteLine("Insufficient funds.");
                    Withdraw();
                }
                else if (amount > currentUser.WithdrawalLimit)
                {
                    Console.WriteLine($"Withdrawal limit exceeded. Max: ${currentUser.WithdrawalLimit}");
                    Withdraw();
                }
                else
                {
                    currentUser.Balance -= amount;
                    currentUser.WithdrawalLimit -= amount; // 👈 decrease withdrawal limit
                    Console.WriteLine($"Withdrawal successful! New balance: ${currentUser.Balance}");
                }
            }
            else
            {
                Console.WriteLine("Invalid amount.");
                Withdraw();
            }
        }

        static void Transfer()
        {
            Console.Write("Enter recipient's account number: ");
            if (long.TryParse(Console.ReadLine(), out long accountNumber))
            {
                User recipient = null;
                foreach (User user in users)
                {
                    if (user.Accountnumber == accountNumber)
                    {
                        recipient = user;
                        break;
                    }
                }
                if (recipient == null)
                {
                    Console.WriteLine("Recipient not found.");
                    Transfer();
                    return;
                }
                else if(currentUser.Accountnumber == accountNumber)
                {
                    Console.WriteLine("This is your account number");
                    Transfer();
                    return;
                }
                Console.WriteLine($"Recipient: {recipient.Username}");
                EndOfTransfer:
                Console.WriteLine($"Your current transfer limit is: ${currentUser.TransferLimit}");
                Console.Write("Enter amount: ");
                if (long.TryParse(Console.ReadLine(), out long amount))
                {
                    if (amount > currentUser.Balance)
                    {
                        Console.WriteLine("Insufficient funds.");
                    }
                    else if (amount > currentUser.TransferLimit)
                    {
                        Console.WriteLine($"Transfer limit exceeded. Max: ${currentUser.TransferLimit}");
                        goto EndOfTransfer;
                    }
                    else
                    {
                        currentUser.Balance -= amount;
                        recipient.Balance += amount;
                        currentUser.TransferLimit -= amount; // 👈 decrease transfer limit
                        Console.WriteLine($"Transfer successful! Your new balance: ${currentUser.Balance}");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid amount.");
                    Transfer();
                }
            }
            else
            {
                Console.WriteLine("Invalid account number.");
                Transfer();
            }
        }
        static void Menu()
        {
            while (true)
            {
                Console.WriteLine("\n--- Bank Menu ---");
                Console.WriteLine($"Welcome, {currentUser.Username}!");
                Console.WriteLine($"Account Number: {currentUser.Accountnumber}");
                Console.WriteLine("1. View Balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Logout");
                Console.Write("Choice: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                    Balance();
                else if (choice == "2")
                    Deposit();
                else if (choice == "3")
                    Withdraw();
                else if (choice == "4")
                    Transfer();
                else if (choice == "5")
                {
                    Console.WriteLine("Goodbye!");
                    Main(Array.Empty<string>()); // 👈 restart the app
                    break;
                }
                else
                    Console.WriteLine("Invalid choice.");
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Bank App!");

            SeedUsers(); // 👈 preload users

            Login();
            Menu();
        }
    }
}