using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using NewMauiApp.Models;
using NewMauiApp.Services;
using Microsoft.Maui.Controls;

namespace NewMauiApp.ViewModels
{
    public class RecipesViewModel : BaseViewModel
    {
        private readonly IRecipeService _service;

        public ObservableCollection<Recipe> Recipes { get; } = new();

        public ICommand NavigateToDetailsCommand { get; }

        public RecipesViewModel(IRecipeService service)
        {
            _service = service;
            NavigateToDetailsCommand = new Command<Recipe>(async (recipe) =>
            {
                if (recipe is null) return;
                await Shell.Current.GoToAsync(nameof(NewMauiApp.Views.RecipeDetailsPage),
                    new Dictionary<string, object> { { "Recipe", recipe } });
            });
        }

        public async Task LoadAsync()
        {
            if (Recipes.Count > 0) return;
            var items = await _service.GetRecipesAsync();
            foreach (var it in items)
                Recipes.Add(it);
        }
    }
}
