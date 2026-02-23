using Microsoft.Maui.Controls;
using NewMauiApp.Models;
using NewMauiApp.ViewModels;

namespace NewMauiApp.Views
{
    [QueryProperty(nameof(Recipe), "Recipe")]
    public partial class RecipeDetailsPage : ContentPage
    {
        private Recipe? _recipe;

        public RecipeDetailsPage()
        {
            InitializeComponent();
        }

        public Recipe? Recipe
        {
            get => _recipe;
            set
            {
                _recipe = value;
                if (_recipe != null)
                    BindingContext = new RecipeDetailsViewModel(_recipe);
            }
        }
    }
}
