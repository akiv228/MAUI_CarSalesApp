namespace Lab7_8.UI.Pages;

public partial class CarModelDetailsWindow : ContentPage
{
    public CarModelDetailsWindow(ViewModels.CarModelDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}