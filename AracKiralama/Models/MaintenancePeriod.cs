namespace AracKiralama.Models;

public class MaintenancePeriod
{
    public int Id { get; set; }
    public string CarId { get; set; } = "";
    public Car? Car { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }   // bitiş günü aralığa dahil değil
    public string Description { get; set; } = "";
}
