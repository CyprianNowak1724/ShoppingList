using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class CategoryView : ContentView
{
    CategoryGroup group;

    string searchText;

    public CategoryView(CategoryGroup group, string searchText)
    {
        InitializeComponent();
        this.group = group;
        this.searchText = searchText;

        nameLabel.Text = group.Name;
        toggleLabel.Text = group.ToggleText;
        itemsCard.IsVisible = group.Expanded;

        ShowProducts();
    }

    public void ShowProducts()
    {
        group = ShoppingController.GetCategoryGroup(group.Category, searchText);

        counterLabel.Text = group.Counter;
        emptyLabel.IsVisible = group.IsEmpty;
        actionsLayout.IsVisible = !group.IsEmpty;
        removeBoughtButton.IsEnabled = ShoppingController.CountInCategory(group.Category, true) > 0;

        while (itemsLayout.Children.Count > group.Products.Count)
        {
            itemsLayout.Children.RemoveAt(itemsLayout.Children.Count - 1);
        }

        for (int i = 0; i < group.Products.Count; i++)
        {
            bool showLine = i < group.Products.Count - 1;

            if (i < itemsLayout.Children.Count)
            {
                ProductView row = (ProductView)itemsLayout.Children[i];
                row.ShowProduct(group.Products[i], false, showLine);
            }
            else
            {
                itemsLayout.Children.Add(new ProductView(group.Products[i], false, showLine));
            }
        }
    }

    private void Header_Tapped(object sender, TappedEventArgs e)
    {
        bool expanded = !itemsCard.IsVisible;
        ShoppingController.SetCategoryExpanded(group.Category, expanded);

        itemsCard.IsVisible = expanded;
        toggleLabel.Text = ShoppingController.GetToggleText(expanded);
    }

    private async void RemoveBought_Clicked(object sender, EventArgs e)
    {
        await RemoveProducts(true);
    }

    private async void RemoveAll_Clicked(object sender, EventArgs e)
    {
        await RemoveProducts(false);
    }

    async Task RemoveProducts(bool onlyBought)
    {
        ListPage page = FindListPage();
        if (page == null)
        {
            return;
        }

        int count = ShoppingController.CountInCategory(group.Category, onlyBought);
        if (count == 0)
        {
            return;
        }

        string question;
        if (onlyBought)
        {
            question = "Usunąć kupione produkty z kategorii „" + group.Name + "”? Liczba produktów: " + count + ".";
        }
        else
        {
            question = "Usunąć wszystkie produkty z kategorii „" + group.Name + "”? Liczba produktów: " + count + ".";
        }

        bool yes = await page.DisplayAlert("Usuwanie", question, "Usuń", "Anuluj");
        if (yes)
        {
            ShoppingController.RemoveProductsInCategory(group.Category, onlyBought);
            ShowProducts();
            page.UpdateCounter();
        }
    }

    ListPage FindListPage()
    {
        Element element = Parent;
        while (element != null)
        {
            ListPage page = element as ListPage;
            if (page != null)
            {
                return page;
            }
            element = element.Parent;
        }
        return null;
    }
}
