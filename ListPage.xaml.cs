
using System.Net;
using FaladauAndreeaLab7.Data;
using FaladauAndreeaLab7.Models;

namespace FaladauAndreeaLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly IShopListService shopListService;

    public ListPage(IShopListService shopListService)
    {
        InitializeComponent();
        this.shopListService = shopListService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
        {
            BindingContext = slist;
        }
        else
        {
            BindingContext = new ShopList();
        }
    }

    async void OnSaveButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");

            return;
        }

        if (slist.Budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Bugetul trebuie să fie un număr pozitiv.",
                "OK");

            return;
        }

        slist.Date = DateTime.Now;

        try
        {
            await shopListService.SaveShopListAsync(slist);
            await Shell.Current.GoToAsync("..");
        }
        catch (HttpRequestException ex)
        {
            if (ex.StatusCode == HttpStatusCode.Conflict)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    "Există deja o listă cu această descriere.",
                    "OK");
            }
            else
            {
                await DisplayAlertAsync(
                    "Eroare de conexiune",
                    "Lista nu a putut fi salvată. Verificați conexiunea la server.",
                    "OK");
            }
        }
        catch (TaskCanceledException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Serverul nu a răspuns la timp.",
                "OK");
        }
    }

    async void OnDeleteButtonClicked(object? sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                $"Ștergeți lista „{slist.Description}”?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            try
            {
                await shopListService.DeleteShopListAsync(slist);
            }
            catch (HttpRequestException)
            {
                await DisplayAlertAsync(
                    "Eroare de conexiune",
                    "Lista nu a putut fi ștearsă. Verificați conexiunea la server.",
                    "OK");

                return;
            }
            catch (TaskCanceledException)
            {
                await DisplayAlertAsync(
                    "Eroare",
                    "Serverul nu a răspuns la timp.",
                    "OK");

                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }
}
