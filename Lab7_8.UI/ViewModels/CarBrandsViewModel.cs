using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarBrandUseCases.Commands;
using Lab7_8.Application.CarBrandUseCases.Queries;
using Lab7_8.Application.CarModelUseCases.Commands;
using Lab7_8.Application.CarModelUseCases.Queries;
using Lab7_8.Domain.Entities;
using Lab7_8.UI.Pages;
using System.Collections.ObjectModel;

namespace Lab7_8.UI.ViewModels;

public partial class CarBrandsViewModel(IMediator mediator) : ObservableObject
{
    private readonly IMediator _mediator = mediator;

    [ObservableProperty] ObservableCollection<CarBrand> brands = new();
    [ObservableProperty] ObservableCollection<CarModel> models = new();
    [ObservableProperty] CarBrand? selectedCarBrand;

  
    public List<string> SortOptions { get; } = new()
    {
        "Без сортировки",
        "Сначала дешевые",
        "Сначала дорогие",
        "Сначала старые",
        "Сначала новые"
    };

    [ObservableProperty] 
    string selectedSortOption = "Без сортировки";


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
                SelectedCarBrand = null; 
                SelectedCarBrand = Brands.FirstOrDefault(b => b.Id == currentBrandId.Value);
            }
        });
        
        await GetModels();
    }

    [RelayCommand]
    public async Task UpdateMembersList() => await GetModels();

    [RelayCommand]
    public async Task ShowDetails(CarModel model) => await GotoDetailsPage(model);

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


    [RelayCommand]
    public void ApplySort()
    {
        if (Models == null || !Models.Any()) return;
        
    
        var sorted = SortModels(Models);
        Models = new ObservableCollection<CarModel>(sorted);
    }

    private async Task GetModels()
    {
        if (SelectedCarBrand == null) 
        {
            await MainThread.InvokeOnMainThreadAsync(() => Models = new ObservableCollection<CarModel>());
            return;
        }

        var fetchedModels = await _mediator.Send(new GetByBrandCarModelsRequest(SelectedCarBrand.Id));
        
        var sortedModels = SortModels(fetchedModels);

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            Models = new ObservableCollection<CarModel>(sortedModels);
        });
    }

    private IEnumerable<CarModel> SortModels(IEnumerable<CarModel> unsortedModels)
    {
        return SelectedSortOption switch
        {
            "Сначала дешевые" => unsortedModels.OrderBy(m => m.Price),
            "Сначала дорогие" => unsortedModels.OrderByDescending(m => m.Price),
            "Сначала старые" => unsortedModels.OrderBy(m => m.Year),
            "Сначала новые" => unsortedModels.OrderByDescending(m => m.Year),
            _ => unsortedModels.OrderBy(m => m.Id) 
        };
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