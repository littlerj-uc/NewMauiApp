using System.Collections.Generic;
using System.Threading.Tasks;
using NewMauiApp.Models;

namespace NewMauiApp.Services
{
    public interface IRecipeService
    {
        Task<IList<Recipe>> GetRecipesAsync();
    }
}
