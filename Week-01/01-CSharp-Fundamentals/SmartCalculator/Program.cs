// this is a simple calculator pragram for For a sales employee or junior accountant to calculate financial operations (normal calculations,
// or calculate the final price of the invoice after deduction and tax),
// while ensuring that the system does not stop (No Crashes) no matter how wrong or empty the user input is.



namespace SmartCalculator;

public enum MathOperation
{
    Add,
    Subtract,
    Multiply,
    Divide
}
public enum OrderTier
{
    Small,
    Medium,
    Large
}
public class Program
{
    private const double TaxRate = 0.16;
    private static void Main()
    {
      Console.WriteLine("=== Smart Calculator ===");

        while (true)
        {
            Console.WriteLine("\nChoose an option:");
            Console.WriteLine("1. Basic Calculation (+, -, *, /)");
            Console.WriteLine("2. Invoice Calculator (Discount, 16% Tax & Tier)");
            Console.WriteLine("3. Exit");


            string? choice = Console.ReadLine();

            if (choice == "3" || string.Equals(choice, "exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Exiting program. Goodbye!");
                break;
            }

            switch (choice)
            {
                case "1":
                    BasicCalculation();
                    break;
                case "2":
                    InvoiceCalculator();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please select a valid option.");
                    break;
            }

        }

    }

 



    // Basic Calculation Method 
    private static void BasicCalculation()
    {
        double num1 = ReadDouble("Enter the first number: ");
        MathOperation operation = ReadOperation();
        double num2 = ReadDouble("Enter the second number: ");



        if (operation == MathOperation.Divide && num2 == 0)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
            return;
        }



        double result = Calculate(num1, num2, operation);
        Console.WriteLine($"Result: {num1} {GetSymbol(operation)} {num2} = {result:F2}");


    }
    private static string GetSymbol(MathOperation operation)

        => operation switch
        {
            MathOperation.Add => "+",
            MathOperation.Subtract => "-",
            MathOperation.Multiply => "*",
            MathOperation.Divide => "/",
            _ => throw new NotImplementedException()
        };
    private static double Calculate(double firstNumber, double secondNumber, MathOperation operation)
        // Switch Expression
        => operation switch
        {
            MathOperation.Add => firstNumber + secondNumber,
            MathOperation.Subtract => firstNumber - secondNumber,
            MathOperation.Multiply => firstNumber * secondNumber,
            MathOperation.Divide => firstNumber / secondNumber,
            _ => throw new ArgumentOutOfRangeException(nameof(operation), "Invalid math operation.")
    
       };
    private static MathOperation ReadOperation()
    {
        while (true)
        {
            Console.WriteLine("Choose an operation (+, -, *, /):");
            string? input = Console.ReadLine()?.Trim();
            switch (input)
            {
                case "+":
                    return MathOperation.Add;
                case "-":
                    return MathOperation.Subtract;
                case "*":
                    return MathOperation.Multiply;
                case "/":
                    return MathOperation.Divide;
                default:
                    Console.WriteLine("Invalid operation. Please enter one of the following: +, -, *, /.");
                    break;
            }
        }
    }
    private static double ReadDouble(string v)
    {
        while (true)
        {
            Console.WriteLine(v);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && double.TryParse(input, out double value))
            {
                return value;
            }

            Console.WriteLine("Invalid number. Please enter a valid numeric value.");
        }

    }






    // Invoice Calculator Method 
    private static void InvoiceCalculator()
    {
        double basePrice = ReadPostiveDouble("Enter the base price Must be positive + : ");
        double discountPercent = ReadDiscountPercent("Enter discount percentage (0 - 100): ");
        bool isTaxable = ReadYesNo("Apply 16% tax? (y/n): ");
      
        double discountAmount = basePrice * (discountPercent / 100.0);
        double priceAfterDiscount = basePrice - discountAmount;
        double taxAmount = isTaxable ? priceAfterDiscount * TaxRate : 0.0;
        double finalTotal = priceAfterDiscount + taxAmount;

        OrderTier tier = GetOrderTier(finalTotal);
        string tierDescription = GetTierDescription(tier);

        Console.WriteLine("\n--- Invoice Summary ---");
        Console.WriteLine($"Base Price:           {basePrice:F2}");
        Console.WriteLine($"Discount ({discountPercent}%): -{discountAmount:F2}");
        Console.WriteLine($"Price After Discount: {priceAfterDiscount:F2}");
        Console.WriteLine($"Tax (16%):            +{taxAmount:F2}");
        Console.WriteLine($"Final Total:          {finalTotal:F2}");
        Console.WriteLine($"Order Tier:           {tier} ({tierDescription})");

    }

    private static OrderTier GetOrderTier(double total) 
        
        => total switch
    {
        < 50 => OrderTier.Small,
        >= 50 and < 200 => OrderTier.Medium,
        _ => OrderTier.Large
    };

    private static bool ReadYesNo(string v)
    {
        while (true)
        {
            Console.Write(v);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (input is "y" or "yes")
            {
                return true;
            }

            if (input is "n" or "no")
            {
                return false;
            }

            Console.WriteLine("Please enter 'y' or 'n'.");
        }
    }

    private static double ReadDiscountPercent(string v)
    {
        while (true)
        {
            double discount = ReadDouble(v);
            if (discount >= 0 && discount <= 100)
            {
                return discount;
            }

            Console.WriteLine("Discount must be between 0 and 100.");
        }
    }
    private static string GetTierDescription(OrderTier tier) => tier switch
    {
        OrderTier.Small => "Standard small order",
        OrderTier.Medium => "Medium order",
        OrderTier.Large => "Large order - eligible for priority handling",
        _ => "Unknown tier"
    };
    private static double ReadPostiveDouble(string v)
    {
        while (true)
        {
            double value = ReadDouble(v);
            if (value > 0)
            {
                return value;
            }

            Console.WriteLine("Value must be greater than 0.");
        }
    }
}











