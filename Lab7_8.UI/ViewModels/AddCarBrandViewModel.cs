using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarBrandUseCases.Commands;
using Lab7_8.Application.CarBrandUseCases.Queries;

namespace Lab7_8.UI.ViewModels;

public partial class AddCarBrandViewModel(IMediator mediator) : ObservableObject, IQueryAttributable
{
    IAddOrEditCarBrandRequest _request;

    [ObservableProperty] string name = "";
    [ObservableProperty] string country = "";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _request = query["Request"] as IAddOrEditCarBrandRequest;
        if (_request == null) return;
        Name = _request.CarBrand.Name;
        Country = _request.CarBrand.Country;
    }


    [RelayCommand]
    public async Task AddOrEditCarBrand()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Название не может быть пустым.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(Country))
        {
            await Shell.Current.DisplayAlert("Ошибка", "Страна не может быть пустой.", "OK");
            return;
        }

        var allBrands = await mediator.Send(new GetAllCarBrandsRequest());
        var existingBrand = allBrands.FirstOrDefault(b => b.Name.Equals(Name, StringComparison.OrdinalIgnoreCase));

        if (existingBrand != null)
        {
            existingBrand.Country = Country;
            await mediator.Send(new EditCarBrandRequest() { CarBrand = existingBrand });
        }
        else
        {
            _request.CarBrand.Name = Name;
            _request.CarBrand.Country = Country;
            
            // явное приведение типа для Android
            if (_request is AddCarBrandRequest addReq)
            {
                await mediator.Send(addReq);
            }
            else if (_request is EditCarBrandRequest editReq)
            {
                await mediator.Send(editReq);
            }
        }

        await GoBack();
    }

    [RelayCommand]
    async Task GoBack() => await Shell.Current.GoToAsync("..");
}