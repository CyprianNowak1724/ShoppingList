using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Views;

public partial class ShopListPage : ContentPage
{
    public ShopListPage()
    {
        InitializeComponent();

        storePicker.Items.Add("Wszystkie sklepy");
        foreach (string store in StoreController.Stores)
        {
            storePicker.Items.Add(store);
        }
        storePicker.SelectedIndex = 0;

        sortPicker.Items.Add("Według kategorii");
        sortPicker.Items.Add("Według nazwy");
        sortPicker.Items.Add("Według ilości");
        sortPicker.SelectedIndex = 0;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ShowList();
    }

    public void ShowList()
    {
        List<Product> list = ProductController.GetShopList(GetSelectedStore(), GetSortType());

        shopLayout.Children.Clear();
        for (int i = 0; i < list.Count; i++)
        {
            bool showLine = i < list.Count - 1;
            shopLayout.Children.Add(new ProductView(list[i], showLine, null, this));
        }

        countLabel.Text = "Pozycji: " + list.Count;
        listCard.IsVisible = list.Count > 0;
        emptyCard.IsVisible = list.Count == 0;
    }

    string GetSelectedStore()
    {
        if (storePicker.SelectedIndex > 0)
        {
            return storePicker.Items[storePicker.SelectedIndex];
        }
        return "";
    }

    int GetSortType()
    {
        if (sortPicker.SelectedIndex < 0)
        {
            return 0;
        }
        return sortPicker.SelectedIndex;
    }

    private void Picker_SelectedIndexChanged(object sender, EventArgs e)
    {
        ShowList();
    }
}
