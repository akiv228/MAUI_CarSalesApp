using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarModelUseCases.Commands;
using Lab7_8.Application.CarModelUseCases.Queries;
using Lab7_8.Domain.Entities;
using Lab7_8.UI.Pages;

namespace Lab7_8.UI.ViewModels;

[QueryProperty("CarModel", "CarModel")]
public partial class CarModelDetailsViewModel(IMediator mediator) : ObservableObject
{
    [ObservableProperty] private CarModel carModel;

    [ObservableProperty] string name;
    [ObservableProperty] decimal price;
    [ObservableProperty] int year;
    [ObservableProperty] double engineVolume;
    [ObservableProperty] string conditionStr;
    [ObservableProperty] string transmissionStr;
    [ObservableProperty] string fuelTypeStr;
    [ObservableProperty] string imagePath;

    [RelayCommand]
    async Task GetByIdCarModel()
    {
        CarModel = await mediator.Send(new GetByIdCarModelRequest(CarModel.Id));
        Name = CarModel.Name;
        Price = CarModel.Price;
        Year = CarModel.Year;
        EngineVolume = CarModel.EngineVolume;
        ImagePath = CarModel.ImagePath;

        ConditionStr = CarModel.Condition == CarCondition.New ? "Новая" : "Б/У";
        TransmissionStr = CarModel.Transmission == Transmission.Manual ? "Ручная" : "Автомат";
        FuelTypeStr = CarModel.FuelType switch
        {
            FuelType.Diesel => "Дизель",
            FuelType.Electric => "Электро",
            FuelType.Hybrid => "Гибрид",
            _ => "Бензин"
        };
    }

    [RelayCommand]
    async Task EditCarModel()
    {
        await Shell.Current.GoToAsync(nameof(AddOrEditCarModelWindow), new Dictionary<string, object>()
        {
            { "Request", new EditCarModelRequest() { CarModel = CarModel } }
        });
    }

    [RelayCommand]
    async Task DeleteCarModel()
    {
        bool confirm = await Shell.Current.DisplayAlert("Удаление", "Вы точно хотите удалить это объявление?", "Да", "Отмена");
        if (confirm)
        {
            await mediator.Send(new DeleteCarModelRequest(CarModel));
            await Shell.Current.GoToAsync(".."); 
        }
    }
}