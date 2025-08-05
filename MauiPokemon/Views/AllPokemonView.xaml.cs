using MauiPokemon.Services;
using MauiPokemon.ViewModel;

namespace MauiPokemon.Views;

public partial class AllPokemonView : ContentPage
{
    public AllPokemonView(AllPokemonViewModel vm)
    {
        InitializeComponent();

        var service = PokemonDatabaseService.GetInstance();

        BindingContext = new AllPokemonViewModel(service);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        ((AllPokemonViewModel)BindingContext).OnAppearing();

        AppShell.SetBackgroundColor(this, Color.FromRgb(255, 0, 0));

    }

 
}