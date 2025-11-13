namespace MonkeyApp.Views;

public partial class StartingPage : ContentPage
{
    public StartingPage()
    {
        InitializeComponent();
    }

    private async void OnLetsGoClicked(object sender, EventArgs e)
    {
        // Navigate to MainPage
        await Shell.Current.GoToAsync("///MainPage");
    }
}
