namespace Lab7_8.Domain.Entities;

public class CarModel : Entity
{
    public int CarBrandId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Year { get; set; }
    public double EngineVolume { get; set; }
    public CarCondition Condition { get; set; } 
    public Transmission Transmission { get; set; } 
    public FuelType FuelType { get; set; } 
    
    public string ImagePath { get; set; }
}