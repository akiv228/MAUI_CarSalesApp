using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarBrandUseCases.Queries;
using Lab7_8.Application.CarModelUseCases.Commands;
using System.Collections.ObjectModel;

namespace Lab7_8.UI.ViewModels;

public partial class AddOrEditCarModelViewModel(IMediator mediator) : ObservableObject, IQueryAttributable
{
    IAddOrEditCarModelRequest _request;
    private static int _imagesCounter = 0;
    private const string DEFAULT_IMAGE = "default_image.jpg";

    [ObservableProperty] string name = "";
    [ObservableProperty] decimal price;
    [ObservableProperty] int year = DateTime.Now.Year;
    [ObservableProperty] double engineVolume;
    [ObservableProperty] string condition = "Б/У";
    [ObservableProperty] string transmission = "Автомат";
    [ObservableProperty] string fuelType = "Бензин";
    [ObservableProperty] string imagePath = DEFAULT_IMAGE;

    // ДОБАВЛЕНО СВОЙСТВО:
    [ObservableProperty] string pickerTitle = "Выберите марку авто";

    public ObservableCollection<CarBrand> CarBrands { get; set; } = new();
    [ObservableProperty] CarBrand? selectedCarBrand;
    [ObservableProperty] bool isBrandIdChangeable = true;

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        _request = query["Request"] as IAddOrEditCarModelRequest;
        if (_request == null) return;

        Name = _request.CarModel.Name;
        Price = _request.CarModel.Price;
        Year = _request.CarModel.Year;
        EngineVolume = _request.CarModel.EngineVolume;
        Condition = string.IsNullOrEmpty(_request.CarModel.Condition) ? "Б/У" : _request.CarModel.Condition;
        Transmission = string.IsNullOrEmpty(_request.CarModel.Transmission) ? "Автомат" : _request.CarModel.Transmission;
        FuelType = string.IsNullOrEmpty(_request.CarModel.FuelType) ? "Бензин" : _request.CarModel.FuelType;
        ImagePath = string.IsNullOrEmpty(_request.CarModel.ImagePath) ? DEFAULT_IMAGE : _request.CarModel.ImagePath;

        if (_request.CarModel.CarBrandId != 0 && string.IsNullOrEmpty(_request.CarModel.Name))
        {
            SelectedCarBrand = await mediator.Send(new GetByIdCarBrandRequest(_request.CarModel.CarBrandId));
            IsBrandIdChangeable = false;
            PickerTitle = "Марка авто выбрана"; // Меняем заголовок
        }
        else if (_request.CarModel.CarBrandId != 0)
        {
            PickerTitle = $"Изначально выбрана марка ID: {_request.CarModel.CarBrandId}"; // Меняем заголовок при редактировании
        }

        await GetBrands();
    }

    [RelayCommand]
    public async Task GetBrands()
    {
        var brands = await mediator.Send(new GetAllCarBrandsRequest());
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            CarBrands.Clear();
            foreach (var b in brands) CarBrands.Add(b);
        });
    }

    [RelayCommand]
    public async Task AddOrEditCarModel()
    {
        if (string.IsNullOrEmpty(Name)) { await Shell.Current.DisplayAlert("Ошибка", "Имя не может быть пустым", "OK"); return; }
        if (Price < 0) { await Shell.Current.DisplayAlert("Ошибка", "Цена не может быть отрицательной", "OK"); return; }
        
        _request.CarModel.Name = Name;
        _request.CarModel.Price = Price;
        _request.CarModel.Year = Year;
        _request.CarModel.EngineVolume = EngineVolume;
        _request.CarModel.Condition = Condition;
        _request.CarModel.Transmission = Transmission;
        _request.CarModel.FuelType = FuelType;
        _request.CarModel.ImagePath = ImagePath;
        _request.CarModel.CarBrandId = SelectedCarBrand?.Id ?? _request.CarModel.CarBrandId;

        await mediator.Send(_request);
        await GoBack();
    }

    [RelayCommand]
    async Task SelectImage()
    {
        var result = await FilePicker.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images, PickerTitle = "Выберите фото авто" });
        if (result != null)
        {
            string targetFolder = Path.Combine(FileSystem.AppDataDirectory, "Images");
            Directory.CreateDirectory(targetFolder);
            string targetFile = Path.Combine(targetFolder, $"image{++_imagesCounter}.jpg");
            using (var sourceStream = await result.OpenReadAsync())
            using (var destinationStream = File.Create(targetFile))
            {
                await sourceStream.CopyToAsync(destinationStream);
            }
            ImagePath = targetFile;
        }
    }

    [RelayCommand]
    async Task GoBack() => await Shell.Current.GoToAsync("..");
}