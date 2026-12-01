using System.Text.Json;
using ShoppingList.Controllers;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Views;

public partial class ListPage : ContentPage
{
    public ListPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShowList();
    }

    public void ShowList()
    {
        List<CategoryGroup> groups = ShoppingController.GetCategoryGroups(searchEntry.Text);

        categoriesLayout.Children.Clear();
        foreach (CategoryGroup group in groups)
        {
            categoriesLayout.Children.Add(new CategoryView(group, searchEntry.Text));
        }

        bool searching = !string.IsNullOrWhiteSpace(searchEntry.Text);
        noResultsLabel.IsVisible = searching && groups.Count == 0;

        UpdateCounter();
    }

    public void UpdateCounter()
    {
        countLabel.Text = "Do kupienia: " + ShoppingController.CountToBuy();
    }

    private void Search_TextChanged(object sender, TextChangedEventArgs e)
    {
        ShowList();
    }

    private async void AddProduct_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1)
        {
            return;
        }
        await Navigation.PushAsync(new AddProductPage());
    }

    private async void AddCategory_Clicked(object sender, EventArgs e)
    {
        string name = categoryEntry.Text;

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Kategoria", "Wpisz nazwę kategorii.", "OK");
            return;
        }

        if (ShoppingController.AddCategory(name))
        {
            categoryEntry.Text = "";
            ShowList();
            await DisplayAlert("Kategoria", "Kategoria została dodana.", "OK");
        }
        else
        {
            await DisplayAlert("Kategoria", "Taka kategoria już istnieje.", "OK");
        }
    }

    private async void Export_Clicked(object sender, EventArgs e)
    {
        try
        {
            string path = await ShareService.Export();

            if (path != "")
            {
                await DisplayAlert("Eksport", "Lista została zapisana w pliku:\n" + path, "OK");
            }
        }
        catch (Exception)
        {
            await DisplayAlert("Eksport", "Nie udało się zapisać pliku z listą.", "OK");
        }
    }

    private async void Import_Clicked(object sender, EventArgs e)
    {
        try
        {
            string message = await ShareService.Import();

            if (message != "")
            {
                ShowList();
                await DisplayAlert("Import", message, "OK");
            }
        }
        catch (JsonException)
        {
            await DisplayAlert("Import", "Ten plik nie jest poprawną listą zakupów.", "OK");
        }
        catch (Exception)
        {
            await DisplayAlert("Import", "Nie udało się odczytać pliku. Spróbuj wybrać inny plik.", "OK");
        }
    }
}
