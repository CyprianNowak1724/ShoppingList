using ShoppingList.Controllers;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList;

public partial class App : Application
{
    public App()
    {
        LoadData();

        InitializeComponent();

        UserAppTheme = AppTheme.Light;
    }
    
    void LoadData()
    {
        ShoppingData data = StorageService.Load();

        if (data == null)
        {
            CategoryController.AddDefaultCategories();
            RecipeController.AddDefaultRecipes();
        }
        else
        {
            CategoryController.Categories = data.Categories;
            ProductController.Products = data.Products;
            RecipeController.Recipes = data.Recipes;
        }

        ProductController.CheckCategories();
        StorageService.Save();
    }

    protected override Window CreateWindow(IActivationState activationState)
    {
        return new Window(new AppShell());
    }
}
