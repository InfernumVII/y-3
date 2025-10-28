public class MeteorologicalDataManager
{

    public List<MeteorologicalData> GetData(int count)
    {
        using (var db = new ApplicationContext()) {
            return db.MeteorologicalData.OrderByDescending(x => x.Id)
                            .Take(count)
                            .ToList();     
        }
    }
    
    public void AddData(MeteorologicalData data)
    {
        using (var db = new ApplicationContext()) {
            db.MeteorologicalData.Add(data);
            db.SaveChanges();
        }
    }

    public int DeleteDataByDate(DateTime dateToDelete)
    {
        using (var db = new ApplicationContext()) {
            Console.WriteLine(dateToDelete.Date);
            var itemsToDelete = db.MeteorologicalData
                                  .Where(d => d.ObservationDateTime.Date == dateToDelete.Date)
                                  .ToList();

            if (itemsToDelete.Any()) {
                db.MeteorologicalData.RemoveRange(itemsToDelete);
                return db.SaveChanges();
            }
            return 0;
        }
    }
    public List<MeteorologicalData> GetDataByMonth(int year, int month)
    {
        using (var db = new ApplicationContext()) {
            return db.MeteorologicalData
                     .Where(d => d.ObservationDateTime.Year == year && d.ObservationDateTime.Month == month)
                     .OrderBy(d => d.ObservationDateTime)
                     .ToList();
        }
    }
}