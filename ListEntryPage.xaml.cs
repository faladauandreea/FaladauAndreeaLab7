
using FaladauAndreeaLab7.Data;
using FaladauAndreeaLab7.Models;

namespace FaladauAndreeaLab7;

public partial class ListEntryPage : ContentPage
{
    private readonly IShopListService shopListService;

    public ListEntryPage(IShopListService shopListService)
    {
        InitializeComponent();
        this.shopListService = shopListService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadShopListsAsync(searchBar.Text);
    }

    private async Task LoadShopListsAsync(string? text)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                collectionView.ItemsSource =
                    await shopListService.GetShopListsAsync();
            }
            else
            {
                collectionView.ItemsSource =
                    await shopListService.SearchShopListsAsync(text);
            }
        }
        catch (HttpRequestException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Nu se poate realiza conexiunea la server.",
                "OK");
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Serverul nu a răspuns la timp.",
                "OK");
        }
        finally
        {
            refreshView.IsRefreshing = false;
        }
    }

    async void OnRefreshing(object? sender, EventArgs e)
    {
        await LoadShopListsAsync(searchBar.Text);
    }

    async void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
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
