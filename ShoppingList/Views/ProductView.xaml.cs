using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ProductView : ContentView
{
    Product product;

    bool loading = false;

    public ProductView(Product product, bool showCategory, bool showLine)
    {
        InitializeComponent();
        ShowProduct(product, showCategory, showLine);
    }

    public void ShowProduct(Product product, bool showCategory, bool showLine)
    {
        this.product = product;
        IsVisible = true;

        nameLabel.Text = product.Name;
        detailsLabel.Text = BuildDetails(showCategory);
        detailsLabel.IsVisible = detailsLabel.Text != "";
        optionalBadge.IsVisible = product.Optional;
        quantityEntry.Text = product.Quantity.ToString();
        unitLabel.Text = product.Unit;
        lineBox.IsVisible = showLine;

        loading = true;
        boughtCheckBox.IsChecked = product.Bought;
        loading = false;
    }

    string BuildDetails(bool showCategory)
    {
        string text = "";
        if (showCategory)
        {
            text = AddPart(text, product.CategoryName);
        }
        if (product.Store != "")
        {
            text = AddPart(text, product.Store);
        }
        return text;
    }

    string AddPart(string text, string part)
    {
        if (text == "")
        {
            return part;
        }
        return text + ", " + part;
    }

    Page FindPage()
    {
        Element element = Parent;
        while (element != null)
        {
            Page page = element as Page;
            if (page != null)
            {
                return page;
            }
            element = element.Parent;
        }
        return null;
    }

    CategoryView FindCategoryView()
    {
        Element element = Parent;
        while (element != null)
        {
            CategoryView categoryView = element as CategoryView;
            if (categoryView != null)
            {
                return categoryView;
            }
            element = element.Parent;
        }
        return null;
    }

    void RefreshPage()
    {
        Page page = FindPage();

        ListPage listPage = page as ListPage;
        if (listPage != null)
        {
            CategoryView categoryView = FindCategoryView();
            if (categoryView != null)
            {
                categoryView.ShowProducts();
            }
            listPage.UpdateCounter();
        }

        ShopListPage shopListPage = page as ShopListPage;
        if (shopListPage != null)
        {
            shopListPage.UpdateCounter();
        }
    }

    async Task ShowMessage(string title, string text)
    {
        Page page = FindPage();
        if (page != null)
        {
            await page.DisplayAlert(title, text, "OK");
        }
    }

    private void Bought_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (loading || product.Bought == e.Value)
        {
            return;
        }

        ShoppingController.SetBought(product, e.Value);

        ShopListPage shopListPage = FindPage() as ShopListPage;
        if (shopListPage != null && e.Value)
        {
            IsVisible = false;
        }

        Dispatcher.Dispatch(RefreshPage);
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        ShoppingController.ChangeQuantity(product, 1);
        quantityEntry.Text = product.Quantity.ToString();
    }

    private async void Minus_Clicked(object sender, EventArgs e)
    {
        if (ShoppingController.ChangeQuantity(product, -1))
        {
            quantityEntry.Text = product.Quantity.ToString();
        }
        else
        {
            await ShowMessage("Ilość", "Ilość musi być większa od zera. Aby usunąć produkt, naciśnij „Usuń”.");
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
        double value = ShoppingController.ReadNumber(quantityEntry.Text);

        if (value == product.Quantity)
        {
            return;
        }

        if (value <= 0)
        {
            quantityEntry.Text = product.Quantity.ToString();
            await ShowMessage("Ilość", "Wpisz poprawną ilość większą od zera.");
            return;
        }

        if (!ShoppingController.IsWholeNumberOk(product.Unit, value))
        {
            quantityEntry.Text = product.Quantity.ToString();
            await ShowMessage("Ilość", ShoppingController.WholeNumberMessage);
            return;
        }

        ShoppingController.SetQuantity(product, value);
        quantityEntry.Text = product.Quantity.ToString();
    }

    private async void Delete_Clicked(object sender, EventArgs e)
    {
        Page page = FindPage();
        if (page == null)
        {
            return;
        }

        bool yes = await page.DisplayAlert("Usuwanie", "Czy usunąć produkt „" + product.Name + "”?", "Usuń", "Anuluj");
        if (yes)
        {
            ShoppingController.RemoveProduct(product);

            IsVisible = false;
            RefreshPage();
        }
    }
}
