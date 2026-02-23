using System.Collections.Generic;

namespace NewMauiApp.Models
{
    public class Recipe
    {
        public string Id { get; set; } = System.Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // Breakfast, Dessert, etc.
        public string PrepTime { get; set; } = string.Empty; // "25 minutes"
        public List<string> Ingredients { get; set; } = new();
        public List<string> Instructions { get; set; } = new(); // steps
        public string Description { get; set; } = string.Empty; // 1–2 sentences
        public string ImageName { get; set; } = string.Empty; // e.g., strawberry.png
    }
}
