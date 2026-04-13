using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarModelUseCases.Commands;
using Lab7_8.Application.CarModelUseCases.Queries;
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
    [ObservableProperty] string condition;
    [ObservableProperty] string transmission;
    [ObservableProperty] string fuelType;
    [ObservableProperty] string imagePath;

    [RelayCommand]
    async Task GetByIdCarModel()
    {
        CarModel = await mediator.Send(new GetByIdCarModelRequest(CarModel.Id));
        Name = CarModel.Name;
        Price = CarModel.Price;
        Year = CarModel.Year;
        EngineVolume = CarModel.EngineVolume;
        Condition = CarModel.Condition;
        Transmission = CarModel.Transmission;
        FuelType = CarModel.FuelType;
        ImagePath = CarModel.ImagePath;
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
            await Shell.Current.GoToAsync(".."); // возврат на главную страницу 
        }
    }
}