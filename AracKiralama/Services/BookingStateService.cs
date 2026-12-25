namespace AracKiralama.Services;

// Yalnızca sayfalar arasında geçici seçimleri taşır.
// Rezervasyonlar artık ReservationService ile veritabanında tutulur.
public class BookingStateService
{
    public string? SelectedCarId { get; private set; }
    public DateTime? PickupDate { get; private set; }
    public DateTime? ReturnDate { get; private set; }
    public List<string> SelectedExtraIds { get; private set; } = new();

    public void SetRentalSelection(string carId, DateTime? pickupDate,
        DateTime? returnDate, List<string> extraIds)
    {
        SelectedCarId = carId;
        PickupDate = pickupDate;
        ReturnDate = returnDate;
        SelectedExtraIds = extraIds.ToList();
    }
}
