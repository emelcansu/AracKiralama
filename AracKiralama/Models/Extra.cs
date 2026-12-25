namespace AracKiralama.Models;

public class Extra
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal DailyPrice { get; set; }
}

public class BookingExtra
{
    public string BookingId { get; set; } = "";
    public string ExtraId { get; set; } = "";
    public Extra? Extra { get; set; }
    public decimal DailyPriceAtBooking { get; set; }
}
