
using FaladauAndreeaLab7.Data;
using FaladauAndreeaLab7.Models;

namespace FaladauAndreeaLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (string.IsNullOrWhiteSpace(searchBar.Text))
        {
            collectionView.ItemsSource =
                await database.GetShopListsAsync();
        }
        else
        {
            collectionView.ItemsSource =
                await database.SearchShopListsAsync(searchBar.Text);
        }
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;

        if (string.IsNullOrWhiteSpace(text))
        {
            collectionView.ItemsSource =
                await database.GetShopListsAsync();
        }
        else
        {
            collectionView.ItemsSource =
                await database.SearchShopListsAsync(text);
        }
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(
            nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }
}
