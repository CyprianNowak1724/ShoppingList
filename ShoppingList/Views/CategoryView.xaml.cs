using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class CategoryView : ContentView
{
    Category category;
    string searchText;
    ListPage listPage;

    public CategoryView(Category category, string searchText, ListPage listPage)
    {
        InitializeComponent();
        this.category = category;
        this.searchText = searchText;
        this.listPage = listPage;

        bool expanded = category.Expanded;
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            expanded = true;
        }

        nameLabel.Text = category.Name;
        itemsCard.IsVisible = expanded;
        toggleLabel.Text = CategoryController.GetToggleText(expanded);

        ShowProducts();
    }

    public void ShowProducts()
    {
        List<Product> products = ProductController.GetProductsInCategory(category, searchText);

        int all = ProductController.CountInCategory(category, false);
        int bought = ProductController.CountInCategory(category, true);
        counterLabel.Text = "kupione " + bought + " z " + all;

        emptyLabel.IsVisible = products.Count == 0;
        actionsLayout.IsVisible = products.Count > 0;
        removeBoughtButton.IsEnabled = bought > 0;

        itemsLayout.Children.Clear();
        for (int i = 0; i < products.Count; i++)
        {
            bool showLine = i < products.Count - 1;
            itemsLayout.Children.Add(new ProductView(products[i], showLine, this, null));
        }

        listPage.UpdateCounter();
    }

    private void Header_Tapped(object sender, TappedEventArgs e)
    {
        bool expanded = !itemsCard.IsVisible;
        CategoryController.SetExpanded(category, expanded);

        itemsCard.IsVisible = expanded;
        toggleLabel.Text = CategoryController.GetToggleText(expanded);
    }

    private async void RemoveBought_Clicked(object sender, EventArgs e)
    {
        int count = ProductController.CountInCategory(category, true);
        string question = "Usunąć kupione produkty z kategorii „" + category.Name + "”? Liczba produktów: " + count + ".";

        bool yes = await listPage.DisplayAlert("Usuwanie", question, "Usuń", "Anuluj");
        if (yes)
        {
            ProductController.RemoveFromCategory(category, true);
            ShowProducts();
        }
    }

    private async void RemoveAll_Clicked(object sender, EventArgs e)
    {
        int count = ProductController.CountInCategory(category, false);
        string question = "Usunąć wszystkie produkty z kategorii „" + category.Name + "”? Liczba produktów: " + count + ".";

        bool yes = await listPage.DisplayAlert("Usuwanie", question, "Usuń", "Anuluj");
        if (yes)
        {
            ProductController.RemoveFromCategory(category, false);
            ShowProducts();
        }
    }
}
