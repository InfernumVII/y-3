using System.Globalization;

public class UserInput
{
    public static double GetDoubleFromUser(string prompt)
    {
        double value;
        Console.Write(prompt + " ");
        while (!double.TryParse(Console.ReadLine(), out value)) {
            Console.Write("Invalid input. Please enter a valid number: ");
        }
        return value;
    }
    
    public static DateTime GetDateTimeFromUser(string prompt, string format = "yyyy-MM-dd HH:mm")
    {
        DateTime value;
        Console.WriteLine(prompt);
        while (!DateTime.TryParseExact(Console.ReadLine(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out value)) {
            Console.Write($"Invalid format. Please use the format '{format}': ");
        }
        return value.ToUniversalTime();
    }
}