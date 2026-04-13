using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarBrandUseCases.Commands;
using Lab7_8.Application.CarBrandUseCases.Queries;
using Lab7_8.Application.CarModelUseCases.Commands;
using Lab7_8.Application.CarModelUseCases.Queries;
using Lab7_8.UI.Pages;
using System.Collections.ObjectModel;

namespace Lab7_8.UI.ViewModels;

public partial class CarBrandsViewModel(IMediator mediator) : ObservableObject
{
    private readonly IMediator _mediator = mediator;

    [ObservableProperty]
    ObservableCollection<CarBrand> brands = new();

    [ObservableProperty]
    ObservableCollection<CarModel> models = new();

    [ObservableProperty]
    CarBrand? selectedCarBrand;

    [RelayCommand]
    public async Task UpdateGroupList()
    {
        
        int? currentBrandId = SelectedCarBrand?.Id;
        
        var fetchedBrands = await _mediator.Send(new GetAllCarBrandsRequest());
        
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Brands = new ObservableCollection<CarBrand>(fetchedBrands);
            if (currentBrandId.HasValue)
            {
                // на мгновени отвязка старых данных
                SelectedCarBrand = null; 
                
                // сразу привязка обратно
                SelectedCarBrand = Brands.FirstOrDefault(b => b.Id == currentBrandId.Value);
            }
        });
        
        // обновлем список принудительно
        await GetModels();
    }

    [RelayCommand]
    public async Task UpdateMembersList() => await GetModels();

    [RelayCommand]
    public async Task ShowDetails(CarModel model)
    {
        await GotoDetailsPage(model);
    }

    [RelayCommand]
    public async Task AddCarBrand()
    {
        await GoToAddOrEditPage(nameof(AddOrEditCarBrandWindow), new AddCarBrandRequest() { CarBrand = new CarBrand() });
    }

    [RelayCommand]
    public async Task AddCarModel()
    {
        if (SelectedCarBrand is null) return;
        await GoToAddOrEditPage(nameof(AddOrEditCarModelWindow),
               new AddCarModelRequest() { CarModel = new CarModel() { CarBrandId = SelectedCarBrand.Id } });
    }

    private async Task GetModels()
    {
        if (SelectedCarBrand == null) 
        {
            await MainThread.InvokeOnMainThreadAsync(() => Models = new ObservableCollection<CarModel>());
            return;
        }

        var fetchedModels = await _mediator.Send(new GetByBrandCarModelsRequest(SelectedCarBrand.Id));
        
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            // пересоздаем весь объект 
            Models = new ObservableCollection<CarModel>(fetchedModels);
        });
    }

    private async Task GotoDetailsPage(CarModel model)
    {
        IDictionary<string, object> parameters = new Dictionary<string, object>() { { "CarModel", model } };
        await Shell.Current.GoToAsync(nameof(CarModelDetailsWindow), parameters);
    }

    private async Task GoToAddOrEditPage(string route, IRequest request)
    {
        await Shell.Current.GoToAsync(route, new Dictionary<string, object>() { { "Request", request } });
    }
}