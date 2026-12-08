using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class AddProductPage : ContentPage
{
    public AddProductPage()
    {
        InitializeComponent();

        foreach (string unit in ProductController.Units)
        {
            unitPicker.Items.Add(unit);
        }
        unitPicker.SelectedIndex = 0;

        foreach (Category category in CategoryController.Categories)
        {
            categoryPicker.Items.Add(category.Name);
        }
        if (categoryPicker.Items.Count > 0)
        {
            categoryPicker.SelectedIndex = 0;
        }

        storePicker.Items.Add("Dowolny sklep");
        foreach (string store in StoreController.Stores)
        {
            storePicker.Items.Add(store);
        }
        storePicker.SelectedIndex = 0;
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        double value = ProductController.ReadNumber(quantityEntry.Text);
        if (value < 0)
        {
            value = 0;
        }
        quantityEntry.Text = (value + 1).ToString();
    }

    private void Minus_Clicked(object sender, EventArgs e)
    {
        double value = ProductController.ReadNumber(quantityEntry.Text);
        if (value - 1 > 0)
        {
            quantityEntry.Text = (value - 1).ToString();
        }
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        string name = nameEntry.Text;
        double quantity = ProductController.ReadNumber(quantityEntry.Text);

        if (string.IsNullOrWhiteSpace(name))
        {
            await DisplayAlert("Błąd", "Wpisz nazwę produktu.", "OK");
            return;
        }
        if (quantity <= 0)
        {
            await DisplayAlert("Błąd", "Ilość musi być liczbą większą od zera.", "OK");
            return;
        }
        if (unitPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Błąd", "Wybierz jednostkę.", "OK");
            return;
        }
        if (!ProductController.IsWholeNumberOk(unitPicker.Items[unitPicker.SelectedIndex], quantity))
        {
            await DisplayAlert("Błąd", ProductController.WholeNumberMessage, "OK");
            return;
        }
        if (categoryPicker.SelectedIndex < 0)
        {
            await DisplayAlert("Błąd", "Najpierw dodaj lub wybierz kategorię.", "OK");
            return;
        }

        Product product = new Product();
        product.Name = name.Trim();
        product.Quantity = quantity;
        product.Unit = unitPicker.Items[unitPicker.SelectedIndex];
        product.CategoryName = categoryPicker.Items[categoryPicker.SelectedIndex];
        product.Optional = optionalSwitch.IsToggled;

        if (storePicker.SelectedIndex > 0)
        {
            product.Store = storePicker.Items[storePicker.SelectedIndex];
        }

        Button button = (Button)sender;
        button.IsEnabled = false;

        ProductController.Add(product);
        await DisplayAlert("Gotowe", "Produkt został dodany do listy.", "OK");
        await Navigation.PopAsync();
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count <= 1)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await Navigation.PopAsync();
            return;
        }

        bool yes = await DisplayAlert("Anulowanie", "Czy na pewno anulować dodawanie produktu?", "Tak", "Nie");
        if (yes)
        {
            await Navigation.PopAsync();
        }
    }
}
