using System; charlessdkjasd


public class SimpleCalculator
{

    public static void Main(string[] args)
    {

        Console.Title = "Simple C# Calculator";
        bool runAgain = true;


        while (runAgain)
        {
            try
            {

                Console.Clear();
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("        Simple C# Calculator");
                Console.WriteLine("-----------------------------------");


                Console.Write("Enter the first number: ");

                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("\nError: Invalid input for the first number. Please enter a valid number.");
                    WaitForUser();
                    continue;
                }


                Console.WriteLine("\nChoose an operation:");
                Console.WriteLine("[+] Addition");
                Console.WriteLine("[-] Subtraction");
                Console.WriteLine("[*] Multiplication");
                Console.WriteLine("[/] Division");
                Console.Write("Enter your choice (+, -, *, /): ");
                string operation = Console.ReadLine();


                Console.Write("\nEnter the second number: ");
                if (!double.TryParse(Console.ReadLine(), out double num2))
                {
                    Console.WriteLine("\nError: Invalid input for the second number. Please enter a valid number.");
                    WaitForUser();
                    continue;
                }

                double result = 0;
                bool validOperation = true;


                switch (operation)
                {
                    case "+":
                        result = num1 + num2;
                        break;
                    case "-":
                        result = num1 - num2;
                        break;
                    case "*":
                        result = num1 * num2;
                        break;
                    case "/":

                        if (num2 == 0)
                        {
                            Console.WriteLine("\nError: Cannot divide by zero!");
                            validOperation = false;
                        }
                        else
                        {
                            result = num1 / num2;
                        }
                        break;
                    default:
                        Console.WriteLine("\nError: Invalid operation selected.");
                        validOperation = false;
                        break;
                }


                if (validOperation)
                {
                    Console.WriteLine($"\nResult: {num1} {operation} {num2} = {result:F2}");
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
            }


            Console.Write("\nDo you want to perform another calculation? (y/n): ");
            string choice = Console.ReadLine().ToLower();


            if (choice != "y")
            {
                runAgain = false;
                Console.WriteLine("\nThank you for using the Simple C# Calculator. Goodbye!");
            }

            WaitForUser();
        }
    }


    private static void WaitForUser()
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}
