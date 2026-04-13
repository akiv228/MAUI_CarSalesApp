namespace Lab7_8.Domain.Entities;

public class CarBrand : Entity
{
    public string Name { get; set; }
    public string Country { get; set; }
    public List<CarModel> Models { get; set; } = new();
}