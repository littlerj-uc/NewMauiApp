using System.Collections.ObjectModel;
using System.Windows.Input;
using NewMauiApp.Models;
using Microsoft.Maui.Controls;

namespace NewMauiApp.ViewModels
{
    public class RecipeDetailsViewModel : BaseViewModel
    {
        private Recipe _recipe = new();
        public Recipe Recipe
        {
            get => _recipe;
            set
            {
                if (value == null) return;
                SetProperty(ref _recipe, value);
                BuildNumberedInstructions();
            }
        }

        public ObservableCollection<string> NumberedInstructions { get; } = new();

        public ICommand BackCommand { get; }

        public RecipeDetailsViewModel(Recipe recipe)
        {
            Recipe = recipe;
            BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private void BuildNumberedInstructions()
        {
            NumberedInstructions.Clear();
            if (Recipe?.Instructions == null) return;
            int i = 1;
            foreach (var step in Recipe.Instructions)
                NumberedInstructions.Add($"{i++}. {step}");
        }
    }
}
