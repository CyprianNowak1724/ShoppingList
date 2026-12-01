using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class RecipesPage : ContentPage
{
    public RecipesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShowRecipes();
    }

    void ShowRecipes()
    {
        List<Recipe> recipes = new List<Recipe>(RecipeController.GetRecipes());
        BindableLayout.SetItemsSource(recipesLayout, recipes);
        emptyLabel.IsVisible = recipes.Count == 0;
    }

    private async void NewRecipe_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1)
        {
            return;
        }
        await Navigation.PushAsync(new AddRecipePage());
    }

    private async void AddToList_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Recipe recipe = button.BindingContext as Recipe;
        if (recipe == null)
        {
            return;
        }

        RecipeController.AddIngredientsToList(recipe);
        await DisplayAlert("Przepis", "Składniki przepisu „" + recipe.Name + "” zostały dodane do listy zakupów.", "OK");
    }

    private async void DeleteRecipe_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Recipe recipe = button.BindingContext as Recipe;
        if (recipe == null)
        {
            return;
        }

        bool yes = await DisplayAlert("Usuwanie", "Czy usunąć przepis „" + recipe.Name + "”?", "Usuń", "Anuluj");
        if (yes)
        {
            RecipeController.RemoveRecipe(recipe);
            ShowRecipes();
        }
    }
}
