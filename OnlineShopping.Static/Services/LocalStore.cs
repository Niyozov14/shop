using System.Text.Json;
using Microsoft.JSInterop;

namespace OnlineShopping.Static.Services;

public class LocalStore
{
    private readonly IJSRuntime js;

    public LocalStore(IJSRuntime js) => this.js = js;

    public async Task<T?> GetAsync<T>(string key)
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", key);
            return json is null ? default : JsonSerializer.Deserialize<T>(json);
        }
        catch
        {
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value)
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.setItem", key, JsonSerializer.Serialize(value));
        }
        catch
        {
        }
    }
}
