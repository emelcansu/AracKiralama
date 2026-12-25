using System.ComponentModel.DataAnnotations;

namespace AracKiralama.Models;

public class Car
{
    [Required, StringLength(20)] public string Id { get; set; } = "";
    [Required, StringLength(50)] public string Brand { get; set; } = "";
    [Required, StringLength(50)] public string Model { get; set; } = "";
    [Required, StringLength(30)] public string Category { get; set; } = "";
    [Required, StringLength(20)] public string FuelType { get; set; } = "";
    [Required, StringLength(20)] public string Transmission { get; set; } = "";
    [Range(1, 20)] public int Seats { get; set; }
    [Range(1, 100000)] public decimal DailyPrice { get; set; }
    [StringLength(300)] public string? ImageUrl { get; set; }

    // Finalde "aktif mi" anlamında. Tarih uygunluğu ayrıca hesaplanır.
    public bool IsAvailable { get; set; } = true;
}
