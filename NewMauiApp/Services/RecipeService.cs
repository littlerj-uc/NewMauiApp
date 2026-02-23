using System.Collections.Generic;
using System.Threading.Tasks;
using NewMauiApp.Models;

namespace NewMauiApp.Services
{
    public class RecipeService : IRecipeService
    {
        public Task<IList<Recipe>> GetRecipesAsync()
        {
            var items = new List<Recipe>
            {
                new Recipe
                {
                    Title = "Strawberry Parfait",
                    Category = "Dessert",
                    PrepTime = "15 minutes",
                    ImageName = "strawberry.png",
                    Description = "Layers of yogurt, strawberries, and granola.",
                    Ingredients = new List<string>{
                        "1 cup strawberries, sliced",
                        "1 cup vanilla yogurt",
                        "1/3 cup granola"
                    },
                    Instructions = new List<string>{
                        "Layer yogurt, strawberries, and granola in a glass.",
                        "Repeat layers and serve immediately."
                    }
                },
                new Recipe
                {
                    Title = "Mango Smoothie",
                    Category = "Breakfast",
                    PrepTime = "5 minutes",
                    ImageName = "mango.png",
                    Description = "A quick tropical smoothie that’s creamy and refreshing.",
                    Ingredients = new List<string>{
                        "1 ripe mango, peeled and cubed",
                        "1/2 cup milk (or dairy-free)",
                        "1/2 cup yogurt",
                        "4–5 ice cubes"
                    },
                    Instructions = new List<string>{
                        "Add mango, milk, yogurt, and ice to a blender.",
                        "Blend on high until smooth.",
                        "Pour into a chilled glass and enjoy."
                    }
                },
                new Recipe
                {
                    Title = "Kiwi Lime Salad",
                    Category = "Salad",
                    PrepTime = "10 minutes",
                    ImageName = "kiwi.png",
                    Description = "A tangy-sweet fruit salad balanced with lime and mint.",
                    Ingredients = new List<string>{
                        "3 kiwis, peeled and sliced",
                        "1 tbsp lime juice",
                        "1 tsp honey",
                        "Fresh mint leaves"
                    },
                    Instructions = new List<string>{
                        "Whisk lime juice and honey.",
                        "Combine kiwi slices in a bowl.",
                        "Toss with dressing and top with torn mint."
                    }
                },
                new Recipe
                {
                    Title = "Orange Oat Bowls",
                    Category = "Breakfast",
                    PrepTime = "12 minutes",
                    ImageName = "orange.png",
                    Description = "Zesty oats with bright citrus flavor to start your day.",
                    Ingredients = new List<string>{
                        "1 cup rolled oats",
                        "2 cups water or milk",
                        "Zest of 1 orange",
                        "Orange segments for topping"
                    },
                    Instructions = new List<string>{
                        "Simmer oats in water/milk until creamy.",
                        "Stir in orange zest.",
                        "Serve with orange segments on top."
                    }
                },
                new Recipe
                {
                    Title = "Grape & Goat Cheese Crostini",
                    Category = "Appetizer",
                    PrepTime = "20 minutes",
                    ImageName = "grapes.png",
                    Description = "Toasted crostini with creamy cheese and roasted grapes.",
                    Ingredients = new List<string>{
                        "Baguette slices",
                        "4 oz goat cheese",
                        "1 cup seedless grapes",
                        "Olive oil, salt, pepper"
                    },
                    Instructions = new List<string>{
                        "Toss grapes with oil, salt, and pepper; roast at 400°F (200°C) for 10–12 minutes.",
                        "Toast baguette slices until crisp.",
                        "Spread goat cheese on crostini and top with warm grapes."
                    }
                }
            };

            return Task.FromResult<IList<Recipe>>(items);
        }
    }
}
