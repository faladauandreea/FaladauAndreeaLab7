
using System.Net.Http.Json;
using FaladauAndreeaLab7.Models;

namespace FaladauAndreeaLab7.Data;

public class RestShopListService : IShopListService
{
    private readonly HttpClient _httpClient;

    public RestShopListService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await _httpClient.GetFromJsonAsync<List<ShopList>>(
            "api/ShopLists") ?? new List<ShopList>();
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return await GetShopListsAsync();

        string query = Uri.EscapeDataString(text);

        return await _httpClient.GetFromJsonAsync<List<ShopList>>(
            $"api/ShopLists/search?text={query}") ?? new List<ShopList>();
    }

    public async Task SaveShopListAsync(ShopList shopList)
    {
        HttpResponseMessage response;

        if (shopList.ID == 0)
        {
            response = await _httpClient.PostAsJsonAsync(
                "api/ShopLists", shopList);
        }
        else
        {
            response = await _httpClient.PutAsJsonAsync(
                $"api/ShopLists/{shopList.ID}", shopList);
        }

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteShopListAsync(ShopList shopList)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/ShopLists/{shopList.ID}");

        response.EnsureSuccessStatusCode();
    }
}
