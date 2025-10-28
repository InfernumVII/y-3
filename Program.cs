using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

/*
1. Task 1 шт C#
2. Search  in LINQ

3a.Сохранить данные в текстовый файл, если впадлу(save/load)
3b. postgresql (пункта Lists<Entity> data нет)

3 класса
class Entity
class DataCollection
Lists<Entity> data

public List<> Find(...) {
}
*/
class Program
{
    private static readonly MeteorologicalDataManager dataManager = new MeteorologicalDataManager();

    static void Main(string[] args)
    {
        bool keepRunning = true;
        while (keepRunning)
        {
            Console.Clear();
            Console.WriteLine("Meteorological Data Journal");
            Console.WriteLine("---------------------------");
            Console.WriteLine("1. Add new data item");
            Console.WriteLine("2. Delete items by date");
            Console.WriteLine("3. Show data by month");
            Console.WriteLine("4. Show last 10 meteo");
            Console.WriteLine("5. Exit");
            Console.Write("\nPlease select an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddNewItem();
                    break;
                case "2":
                    DeleteItemByDate();
                    break;
                case "3":
                    ShowDataByMonth();
                    break;
                case "4":
                    ShowLastTenMeteo();
                    break;
                case "5":
                    keepRunning = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            if (keepRunning)
            {
                Console.WriteLine("\nPress any key to return to the menu...");
                Console.ReadKey();
            }
        }
    }

    private static void ShowLastTenMeteo()
    {
        try
        {
            dataManager.GetData(10).ForEach(item =>
            {
                Console.WriteLine(item.ToString());
            });
        } catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void AddNewItem()
    {
        try {
            Console.WriteLine("\nAdding New Meteorological Data");
            MeteorologicalData meteorologicalData = new();
            var newData = new MeteorologicalData()
            {
                ObservationDateTime = UserInput.GetDateTimeFromUser("Enter observation date and time (yyyy-MM-dd HH:mm):"),
                TemperatureC = UserInput.GetDoubleFromUser("Enter Temperature (°C):"),
                PressureHpa = UserInput.GetDoubleFromUser("Enter Pressure (hPa):"),
                RainfallMm = UserInput.GetDoubleFromUser("Enter Rainfall (mm) (0 if none):"),
                SnowfallCm = UserInput.GetDoubleFromUser("Enter Snowfall (cm) (0 if none):")
            };
            
            dataManager.AddData(newData);
            Console.WriteLine("\nData successfully added!");
        }
        catch (Exception ex) {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static void DeleteItemByDate()
    {
        try {
            Console.WriteLine("\nDeleting Meteorological Data by Date");
            DateTime dateToDelete = UserInput.GetDateTimeFromUser("Enter the date for which to delete records (yyyy-MM-dd):", "yyyy-MM-dd");

            int deleted = dataManager.DeleteDataByDate(dateToDelete);

            if (deleted > 0) {
                Console.WriteLine($"\nSuccessfully deleted {deleted} MeteoData for {dateToDelete.ToLocalTime():yyyy-MM-dd}.");
            }
            else {
                Console.WriteLine($"\nNo data found for {dateToDelete.ToLocalTime():yyyy-MM-dd}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    private static void ShowDataByMonth()
    {
        try
        {
            Console.WriteLine("\nShowing Meteorological Data by Month");
            Console.Write("Enter year (example, 2025): ");
            int year = int.Parse(Console.ReadLine()!);
            
            Console.Write("Enter month (1-12): ");
            int month = int.Parse(Console.ReadLine()!);

            if (month < 1 || month > 12) {
                Console.WriteLine("Invalid month. Please enter a number between 1 and 12.");
                return;
            }

            List<MeteorologicalData> data = dataManager.GetDataByMonth(year, month);

            if (data.Any()) {
                Console.WriteLine($"\nData for {year}-{month:00}:");
                data.ForEach(item => {
                    Console.WriteLine(item.ToString());
                });
            } else {
                Console.WriteLine($"\nNo data found for {year}-{month:00}.");
            }
        }
        catch (FormatException fe) {
            Console.WriteLine("Invalid format. Please enter numbers for year and month.");
        }
        catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    
}