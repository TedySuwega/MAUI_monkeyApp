namespace MonkeyApp.Views;

using MonkeyApp.ViewModel;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage(MonkeyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    
    private async void OnBackClicked(object sender, EventArgs e)
    {
        // Navigate to MainPage
        await Shell.Current.GoToAsync("///StartingPage");
    }
}
