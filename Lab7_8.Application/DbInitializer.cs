using Microsoft.Extensions.DependencyInjection;

namespace Lab7_8.Application;

public static class DbInitializer
{
    public static async Task Initialize(IServiceProvider services)
    {
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();
        await unitOfWork.DeleteDataBaseAsync();
        await unitOfWork.CreateDataBaseAsync();
        var random = new Random();

        for (int i = 1; i <= 3; i++)
        {
            await unitOfWork.CarBrandRepository.AddAsync(new CarBrand
            {
                Id = i,
                Name = $"Марка {i}",
                Country = "Германия",
                Models = new()
            });
        }
        await unitOfWork.SaveAllAsync();

        string[] conditions = { "Новая", "Б/У" };
        string[] transmissions = { "Автомат", "Ручная" };
        string[] fuels = { "Бензин", "Дизель", "Электро" };

        for (int i = 1; i <= 3; ++i)
        {
            for (int j = 0; j < 5; ++j)
            {
                await unitOfWork.CarModelRepository.AddAsync(new CarModel()
                {
                    Id = (i - 1) * 5 + (j + 1),
                    CarBrandId = i,
                    Name = $"Модель {j + 1}",
                    Price = random.Next(5000, 50000), // Цена
                    Year = random.Next(2010, 2024), // Год
                    EngineVolume = Math.Round(random.NextDouble() * (5.0 - 1.0) + 1.0, 1), // Объем
                    Condition = conditions[random.Next(conditions.Length)],
                    Transmission = transmissions[random.Next(transmissions.Length)],
                    FuelType = fuels[random.Next(fuels.Length)],
                    ImagePath = "default_image.jpg"
                });
            }
        }
        await unitOfWork.SaveAllAsync();
    }
}