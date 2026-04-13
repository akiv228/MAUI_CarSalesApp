namespace Lab7_8.Domain.Entities;

public class CarModel : Entity
{
    public int CarBrandId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Year { get; set; }
    public double EngineVolume { get; set; }
    public string Condition { get; set; } // Новая или б/у
    public string Transmission { get; set; } // Автомат или ручная
    public string FuelType { get; set; } // Электро, бензин, дизель
    public string ImagePath { get; set; } // Фото объявления
}