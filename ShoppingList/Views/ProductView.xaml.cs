using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ProductView : ContentView
{
    Product product;

    CategoryView categoryView;
    ShopListPage shopListPage;

    bool loading = false;

    public ProductView(Product product, bool showLine, CategoryView categoryView, ShopListPage shopListPage)
    {
        InitializeComponent();
        this.product = product;
        this.categoryView = categoryView;
        this.shopListPage = shopListPage;

        nameLabel.Text = product.Name;
        optionalBadge.IsVisible = product.Optional;
        quantityEntry.Text = product.Quantity.ToString();
        unitLabel.Text = product.Unit;
        lineBox.IsVisible = showLine;

        string details = "";
        if (shopListPage != null)
        {
            details = product.CategoryName;
        }
        if (product.Store != "")
        {
            if (details != "")
            {
                details = details + ", ";
            }
            details = details + product.Store;
        }
        detailsLabel.Text = details;
        detailsLabel.IsVisible = details != "";

        loading = true;
        boughtCheckBox.IsChecked = product.Bought;
        loading = false;

        ShowBought(product.Bought);
    }

    void ShowBought(bool bought)
    {
        double opacity = 1;
        if (bought)
        {
            opacity = 0.45;
            nameLabel.TextDecorations = TextDecorations.Strikethrough;
        }
        else
        {
            nameLabel.TextDecorations = TextDecorations.None;
        }

        nameLabel.Opacity = opacity;
        detailsLayout.Opacity = opacity;
        quantityLayout.Opacity = opacity;
        unitLabel.Opacity = opacity;
    }

    void RefreshScreen()
    {
        if (categoryView != null)
        {
            categoryView.ShowProducts();
        }
        if (shopListPage != null)
        {
            shopListPage.ShowList();
        }
    }

    private void Bought_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (loading)
        {
            return;
        }

        ProductController.SetBought(product, e.Value);
        ShowBought(e.Value);

        Dispatcher.Dispatch(RefreshScreen);
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        ProductController.ChangeQuantity(product, 1);
        quantityEntry.Text = product.Quantity.ToString();
    }

    private async void Minus_Clicked(object sender, EventArgs e)
    {
        if (ProductController.ChangeQuantity(product, -1))
        {
            quantityEntry.Text = product.Quantity.ToString();
        }
        else
        {
            await Shell.Current.DisplayAlert("Ilość", "Ilość musi być większa od zera. Aby usunąć produkt, naciśnij „Usuń”.", "OK");
        }
    }

    private void Quantity_Completed(object sender, EventArgs e)
    {
        SaveTypedQuantity();
    }

    private void Quantity_Unfocused(object sender, FocusEventArgs e)
    {
        SaveTypedQuantity();
    }

    async void SaveTypedQuantity()
    {
        double value = ProductController.ReadNumber(quantityEntry.Text);

        if (value == product.Quantity)
        {
            return;
        }

        if (value <= 0)
        {
            quantityEntry.Text = product.Quantity.ToString();
            await Shell.Current.DisplayAlert("Ilość", "Wpisz poprawną ilość większą od zera.", "OK");
            return;
        }

        if (!ProductController.IsWholeNumberOk(product.Unit, value))
        {
            quantityEntry.Text = product.Quantity.ToString();
            await Shell.Current.DisplayAlert("Ilość", ProductController.WholeNumberMessage, "OK");
            return;
        }

        ProductController.SetQuantity(product, value);
        quantityEntry.Text = product.Quantity.ToString();
    }

    private async void Delete_Clicked(object sender, EventArgs e)
    {
        bool yes = await Shell.Current.DisplayAlert("Usuwanie", "Czy usunąć produkt „" + product.Name + "”?", "Usuń", "Anuluj");
        if (yes)
        {
            ProductController.Remove(product);
            RefreshScreen();
        }
    }
}
