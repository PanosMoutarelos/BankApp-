
using System.Text;

namespace BankApp
{
    internal class Program
    {

        static string ReadPin()
        {
            StringBuilder input = new StringBuilder();
            Console.Write("Enter PIN: ");

            while (input.Length < 4)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (char.IsDigit(key.KeyChar))
                {
                    input.Append(key.KeyChar);
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input.Remove(input.Length - 1, 1);
                    Console.Write("\b \b");
                }
            }

            Console.WriteLine();
            return input.ToString();
        }
        static void Main(string[] args)
        {


            Console.Title = "Bank Application - Client Data";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Welcome to the Bank app");
            Console.WriteLine("------------------------\n");
            Console.ResetColor();

            ClientData client = new ClientData(3400);

            Password storedPassword = new Password("1998"); // example stored PIN

        

                while (true)
                {
                    string enteredPin = ReadPin();



                    if (storedPassword.Verify(enteredPin))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Access granted.");
                        Console.ResetColor();
                        break;

                    }
                    else 
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid PIN. PIN must be numeric and 4 digits exactly .");
                        Console.ResetColor();
                        Console.WriteLine($"Attempts left: {storedPassword.AttemptsLeft}");

                    }
                     if (storedPassword.IsLocked)
                    {
                        Console.BackgroundColor = ConsoleColor.Red;
                    Console.ForegroundColor = ConsoleColor.Black;
                        Console.WriteLine("Account locked. Please contact the bank.");
                        Console.ResetColor();
                        Console.ReadKey();
                        return;
                    }
                }

                Console.WriteLine("\nRetrieving Data please wait...\n");
                Thread.Sleep(1000);

                Console.WriteLine("What would you like to do?");

                while (true)
                {
                    Console.WriteLine("\nSelect an option:");
                    Console.WriteLine("1) Deposit");
                    Console.WriteLine("2) Withdraw");
                    Console.WriteLine("3) Check Balance");
                    Console.WriteLine("0) Exit");

                    int input = int.Parse(Console.ReadLine());

                    int ClientSelection = input;
                    switch (ClientSelection)
                    {
                        case 0:
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("Thank you for using the Bank App. Goodbye!");
                            Console.ResetColor();
                            Console.ReadKey();
                            return;

                        case 1:
                            Console.WriteLine("Enter amount to deposit:");

                            if (int.TryParse(Console.ReadLine(), out int amount))
                            {
                                if (client.Deposit(amount))
                                {
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("Deposit complete");
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Invalid amount");
                                }
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.WriteLine("Invalid input");
                            }
                            break;

                        case 2:
                            Console.WriteLine("Enter amount to withdraw:");

                            if (int.TryParse(Console.ReadLine(), out int amoun))
                            {
                                if (client.Withdraw(amoun))
                                {
                                    Console.ForegroundColor = ConsoleColor.Green;
                                    Console.WriteLine("Withdrawal complete");
                                }
                                else
                                {
                                    Console.ForegroundColor = ConsoleColor.Red;
                                    Console.WriteLine("Invalid amount");
                                }
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.WriteLine("Invalid input");
                            }
                            break;

                        case 3:
                            client.GetBalance();
                            break;

                        default:
                            Console.WriteLine("Invalid selection.");
                            break;
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;

                    Console.WriteLine("\nPress Enter to return to main menu");
                    Console.ResetColor();

                }
            }
        }
    }
