using ShoppingList.Controllers;
using ShoppingList.Models;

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
        List<Category> categories = CategoryController.GetCategoriesToShow(searchEntry.Text);

        categoriesLayout.Children.Clear();
        foreach (Category category in categories)
        {
            categoriesLayout.Children.Add(new CategoryView(category, searchEntry.Text, this));
        }

        bool searching = !string.IsNullOrWhiteSpace(searchEntry.Text);
        noResultsLabel.IsVisible = searching && categories.Count == 0;

        UpdateCounter();
    }

    public void UpdateCounter()
    {
        countLabel.Text = "Do kupienia: " + ProductController.CountToBuy();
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

        if (CategoryController.Add(name))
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
        bool saved = await ProductController.Export();

        if (saved)
        {
            await DisplayAlert("Eksport", "Lista zakupów została zapisana do pliku.", "OK");
        }
    }

    private async void Import_Clicked(object sender, EventArgs e)
    {
        bool yes = await DisplayAlert("Import",
            "Import zastąpi obecną listę produktów produktami z pliku. Kontynuować?", "Tak", "Nie");
        if (!yes)
        {
            return;
        }

        int count = await ProductController.Import();
        if (count == -1)
        {
            await DisplayAlert("Import", "Nie wczytano listy. Wybierz poprawny plik .json z listą zakupów.", "OK");
            return;
        }

        ShowList();
        await DisplayAlert("Import", "Wczytano produktów: " + count, "OK");
    }
}
