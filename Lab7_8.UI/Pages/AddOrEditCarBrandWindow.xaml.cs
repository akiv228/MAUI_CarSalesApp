namespace Lab7_8.UI.Pages;

public partial class AddOrEditCarBrandWindow : ContentPage
{
    public AddOrEditCarBrandWindow(ViewModels.AddCarBrandViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}