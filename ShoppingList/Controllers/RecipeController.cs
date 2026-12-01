using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

public static class RecipeController
{
    public static List<Recipe> GetRecipes()
    {
        return DataStore.Data.Recipes;
    }

    public static void AddRecipe(Recipe recipe)
    {
        DataStore.Data.Recipes.Add(recipe);
        DataStore.Save();
    }

    public static void RemoveRecipe(Recipe recipe)
    {
        DataStore.Data.Recipes.Remove(recipe);
        DataStore.Save();
    }

    public static void AddIngredientsToList(Recipe recipe)
    {
        foreach (Ingredient ingredient in recipe.Ingredients)
        {
            Category category = DataStore.GetCategory(ingredient.Category);

            Product existing = null;
            foreach (Product product in DataStore.Data.Products)
            {
                if (!product.Bought
                    && DataStore.SameText(product.CategoryName, category.Name)
                    && product.Unit == ingredient.Unit
                    && DataStore.SameText(product.Name, ingredient.Name))
                {
                    existing = product;
                }
            }

            if (existing != null)
            {
                existing.Quantity = existing.Quantity + ingredient.Quantity;
            }
            else
            {
                Product product = new Product();
                product.Name = ingredient.Name;
                product.Quantity = ingredient.Quantity;
                product.Unit = ingredient.Unit;
                product.CategoryName = category.Name;
                DataStore.Data.Products.Add(product);
            }
        }

        DataStore.Save();
    }
}
