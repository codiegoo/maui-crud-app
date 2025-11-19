using maui_crud_app.ViewModels;

namespace maui_crud_app;

public partial class MainPage : ContentPage
{
    public MainPage(DiegoFlores23020026VM vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

}
