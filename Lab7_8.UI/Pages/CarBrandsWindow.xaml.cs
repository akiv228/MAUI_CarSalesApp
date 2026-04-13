namespace Lab7_8.UI.Pages;

public partial class CarBrandsWindow : ContentPage
{
    public CarBrandsWindow(ViewModels.CarBrandsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}