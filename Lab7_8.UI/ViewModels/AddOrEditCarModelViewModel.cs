using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lab7_8.Application.CarBrandUseCases.Queries;
using Lab7_8.Application.CarModelUseCases.Commands;
using Lab7_8.Domain.Entities;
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
    [ObservableProperty] string imagePath = DEFAULT_IMAGE;

    [ObservableProperty] string selectedCondition = "Б/У";
    [ObservableProperty] string selectedTransmission = "Автомат";
    [ObservableProperty] string selectedFuelType = "Бензин";

    public List<string> ConditionsList { get; } = new() { "Новая", "Б/У" };
    public List<string> TransmissionsList { get; } = new() { "Автомат", "Ручная" };
    public List<string> FuelTypesList { get; } = new() { "Бензин", "Дизель", "Электро", "Гибрид" };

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
        Year = _request.CarModel.Year == 0 ? DateTime.Now.Year : _request.CarModel.Year;
        EngineVolume = _request.CarModel.EngineVolume;
        ImagePath = string.IsNullOrEmpty(_request.CarModel.ImagePath) ? DEFAULT_IMAGE : _request.CarModel.ImagePath;

        SelectedCondition = _request.CarModel.Condition == CarCondition.New ? "Новая" : "Б/У";
        SelectedTransmission = _request.CarModel.Transmission == Transmission.Manual ? "Ручная" : "Автомат";
        SelectedFuelType = _request.CarModel.FuelType switch
        {
            FuelType.Diesel => "Дизель",
            FuelType.Electric => "Электро",
            FuelType.Hybrid => "Гибрид",
            _ => "Бензин"
        };

    
        await GetBrands();

        
        if (_request.CarModel.CarBrandId != 0)
        {

            SelectedCarBrand = CarBrands.FirstOrDefault(b => b.Id == _request.CarModel.CarBrandId);

            if (string.IsNullOrEmpty(_request.CarModel.Name))
            {
              
                IsBrandIdChangeable = false;
                PickerTitle = "Марка авто зафиксирована";
            }
            else
            {
                
                PickerTitle = "Марка автомобиля";
            }
        }
        else
        {
            PickerTitle = "Выберите марку авто";
        }
    }

    [RelayCommand]
    public async Task GetBrands()
    {
        var brands = await mediator.Send(new GetAllCarBrandsRequest());
        
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            CarBrands.Clear();
            foreach (var b in brands) 
            {
                CarBrands.Add(b);
            }
        });
    }

    [RelayCommand]
    public async Task AddOrEditCarModel()
    {
        if (SelectedCarBrand == null) { await Shell.Current.DisplayAlert("Ошибка", "Выберите марку автомобиля", "OK"); return; }
        if (string.IsNullOrWhiteSpace(Name)) { await Shell.Current.DisplayAlert("Ошибка", "Имя не может быть пустым", "OK"); return; }
        if (Price <= 0) { await Shell.Current.DisplayAlert("Ошибка", "Цена должна быть больше нуля", "OK"); return; }
        if (Year < 1900 || Year > DateTime.Now.Year + 1) { await Shell.Current.DisplayAlert("Ошибка", "Введите корректный год выпуска", "OK"); return; }
        if (EngineVolume <= 0) { await Shell.Current.DisplayAlert("Ошибка", "Объем двигателя должен быть больше нуля", "OK"); return; }
        
        _request.CarModel.Name = Name;
        _request.CarModel.Price = Price;
        _request.CarModel.Year = Year;
        _request.CarModel.EngineVolume = EngineVolume;
        _request.CarModel.ImagePath = ImagePath;
        _request.CarModel.CarBrandId = SelectedCarBrand.Id;

        _request.CarModel.Condition = SelectedCondition == "Новая" ? CarCondition.New : CarCondition.Used;
        _request.CarModel.Transmission = SelectedTransmission == "Ручная" ? Transmission.Manual : Transmission.Automatic;
        _request.CarModel.FuelType = SelectedFuelType switch
        {
            "Дизель" => FuelType.Diesel,
            "Электро" => FuelType.Electric,
            "Гибрид" => FuelType.Hybrid,
            _ => FuelType.Petrol
        };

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