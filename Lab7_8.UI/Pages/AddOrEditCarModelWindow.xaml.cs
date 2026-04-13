namespace Lab7_8.UI.Pages;

public partial class AddOrEditCarModelWindow : ContentPage
{
    public AddOrEditCarModelWindow(ViewModels.AddOrEditCarModelViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}