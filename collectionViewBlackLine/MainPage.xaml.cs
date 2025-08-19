using collectionViewBlackLine.ViewModels;

namespace collectionViewBlackLine;

public partial class MainPage : ContentPage
{
    public readonly CountryListPageViewModel _viewModel;
    public MainPage(CountryListPageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    private void OnItemTapped(object? sender, TappedEventArgs e)
    {
        throw new NotImplementedException();
    }
}