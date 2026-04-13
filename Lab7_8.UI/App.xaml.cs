namespace Lab7_8.UI;

public partial class App : Microsoft.Maui.Controls.Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();

        Routing.RegisterRoute(nameof(Pages.CarModelDetailsWindow), typeof(Pages.CarModelDetailsWindow));
        Routing.RegisterRoute(nameof(Pages.AddOrEditCarBrandWindow), typeof(Pages.AddOrEditCarBrandWindow));
        Routing.RegisterRoute(nameof(Pages.AddOrEditCarModelWindow), typeof(Pages.AddOrEditCarModelWindow));
    }
}