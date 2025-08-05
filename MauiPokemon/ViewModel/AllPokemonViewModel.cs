using CommunityToolkit.Mvvm.Input;
using MauiPokemon.Models;
using MauiPokemon.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MauiPokemon.ViewModel
{
    public partial class AllPokemonViewModel : BaseViewModel
    {
        public ICommand MyButtonCommand { get; set; }

        private PokemonDatabaseService _pokemonDatabaseService;
        private ObservableCollection<Pokemon> _pokemons;

        public ObservableCollection<Pokemon> Pokemons
        {
            get { return _pokemons; }
            set
            {
                _pokemons = value;

                OnPropertyChanged();
            }
        }


        public AllPokemonViewModel(PokemonDatabaseService pokemonDatabaseService)
        {
            _pokemonDatabaseService = pokemonDatabaseService;

            MyButtonCommand = new Command(MyButtonAction);
        }

        private void MyButtonAction(object obj)
        {
           
        }

        [RelayCommand]
            public async Task PokemonSelected(Pokemon pokemon)
            {
                var navigationParameter = new Dictionary<string, object>
     {
         { "Pokemon", pokemon }
     };
                await Shell.Current.GoToAsync($"pokemon", navigationParameter);

            }


        public override void OnAppearing()
        {
            base.OnAppearing();

            Pokemons = new ObservableCollection<Pokemon>(_pokemonDatabaseService.GetAllPokemon());

        }
            
    }
}
