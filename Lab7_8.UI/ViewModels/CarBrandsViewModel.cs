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

    public ObservableCollection<CarBrand> Brands { get; set; } = new();
    public ObservableCollection<CarModel> Models { get; set; } = new();

    [ObservableProperty]
    CarBrand? selectedCarBrand;

    [RelayCommand]
    public async Task UpdateGroupList()
    {
        int? currentBrandId = SelectedCarBrand?.Id;
        
        await GetBrands();

        if (currentBrandId.HasValue)
        {
            SelectedCarBrand = Brands.FirstOrDefault(b => b.Id == currentBrandId.Value);
            await GetModels();
        }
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

    private async Task GetBrands()
    {
        var brands = await _mediator.Send(new GetAllCarBrandsRequest());
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Brands.Clear();
            foreach (var b in brands) Brands.Add(b);
        });
    }

    private async Task GetModels()
    {
        if (SelectedCarBrand == null) 
        {
            await MainThread.InvokeOnMainThreadAsync(() => Models.Clear());
            return;
        }

        var models = await _mediator.Send(new GetByBrandCarModelsRequest(SelectedCarBrand.Id));
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Models.Clear();
            foreach (var m in models) Models.Add(m);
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