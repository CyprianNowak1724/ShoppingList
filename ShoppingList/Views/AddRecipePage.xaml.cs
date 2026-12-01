using ShoppingList.Controllers;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Views;

public partial class AddRecipePage : ContentPage
{
    List<Ingredient> ingredients = new List<Ingredient>();

    public AddRecipePage()
    {
        InitializeComponent();

        foreach (string unit in DataStore.Units)
        {
            unitPicker.Items.Add(unit);
        }
        unitPicker.SelectedIndex = 0;

        foreach (Category category in DataStore.Data.Categories)
        {
            categoryPicker.Items.Add(category.Name);
        }
        if (categoryPicker.Items.Count > 0)
        {
            categoryPicker.SelectedIndex = 0;
        }

        ShowIngredients();
    }

    void ShowIngredients()
    {
        BindableLayout.SetItemsSource(ingredientsLayout, new List<Ingredient>(ingredients));
        noIngredientsLabel.IsVisible = ingredients.Count == 0;
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        double value = ShoppingController.ReadNumber(quantityEntry.Text);
        if (value < 0)
        {
            value = 0;
        }
        quantityEntry.Text = (value + 1).ToString();
    }

    private void Minus_Clicked(object sender, EventArgs e)
    {
        double value = ShoppingController.ReadNumber(quantityEntry.Text);
        if (value - 1 > 0)
        {
            quantityEntry.Text = (value - 1).ToString();
        }
    }

    private async void AddIngredient_Clicked(object sender, EventArgs e)
    {
        string name = ingredientNameEntry.Text;
        double quantity = ShoppingController.ReadNumber(quantityEntry.Text);

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Składnik", "Wpisz nazwę składnika.", "OK");
            return;
        }
        if (quantity <= 0)
        {
            await DisplayAlert("Składnik", "Ilość musi być liczbą większą od zera.", "OK");
            return;
        }
        if (unitPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Składnik", "Wybierz jednostkę.", "OK");
            return;
        }
        if (!ShoppingController.IsWholeNumberOk(unitPicker.Items[unitPicker.SelectedIndex], quantity))
        {
            await DisplayAlert("Składnik", ShoppingController.WholeNumberMessage, "OK");
            return;
        }
        if (categoryPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Składnik", "Wybierz kategorię składnika.", "OK");
            return;
        }

        Ingredient ingredient = new Ingredient();
        ingredient.Name = name.Trim();
        ingredient.Quantity = quantity;
        ingredient.Unit = unitPicker.Items[unitPicker.SelectedIndex];
        ingredient.Category = categoryPicker.Items[categoryPicker.SelectedIndex];
        ingredients.Add(ingredient);

        ingredientNameEntry.Text = "";
        quantityEntry.Text = "1";
        ShowIngredients();
    }

    private void RemoveIngredient_Clicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Ingredient ingredient = button.BindingContext as Ingredient;
        if (ingredient == null)
        {
            return;
        }

        ingredients.Remove(ingredient);
        ShowIngredients();
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        string name = nameEntry.Text;

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Przepis", "Wpisz nazwę przepisu.", "OK");
            return;
        }
        if (ingredients.Count == 0)
        {
            await DisplayAlert("Przepis", "Dodaj przynajmniej jeden składnik.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(instructionsEditor.Text))
        {
            await DisplayAlert("Przepis", "Opisz, jak przygotować danie.", "OK");
            return;
        }

        Recipe recipe = new Recipe();
        recipe.Name = name.Trim();
        recipe.Instructions = instructionsEditor.Text.Trim();
        foreach (Ingredient ingredient in ingredients)
        {
            recipe.Ingredients.Add(ingredient);
        }

        Button button = (Button)sender;
        button.IsEnabled = false;

        RecipeController.AddRecipe(recipe);
        await DisplayAlert("Przepis", "Przepis został zapisany.", "OK");
        await Navigation.PopAsync();
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count <= 1)
        {
            return;
        }

        bool nothingTyped = string.IsNullOrWhiteSpace(nameEntry.Text) && ingredients.Count == 0
            && string.IsNullOrWhiteSpace(instructionsEditor.Text);

        if (nothingTyped)
        {
            await Navigation.PopAsync();
            return;
        }

        bool yes = await DisplayAlert("Anulowanie", "Czy na pewno anulować dodawanie przepisu? Wpisane dane nie zostaną zapisane.", "Tak", "Nie");
        if (yes)
        {
            await Navigation.PopAsync();
        }
    }
}
