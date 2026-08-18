using System.Text.Json;
using Microsoft.JSInterop;
using SpendLog.Services.Interfaces;

namespace SpendLog.Services.Implementations;

public class LocalStorageService : IStorageService
{
    private readonly IJSRuntime _jsRuntime;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    public LocalStorageService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask<T?> GetItemAsync<T>(string key)
    {
        try
        {
            var json = await _jsRuntime.InvokeAsync<string?>("spendLogStorage.getItem", key);
            if (string.IsNullOrWhiteSpace(json))
                return default;

            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving key {key} from storage: {ex.Message}");
            return default;
        }
    }

    public async ValueTask SetItemAsync<T>(string key, T value)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, JsonOptions);
            await _jsRuntime.InvokeVoidAsync("spendLogStorage.setItem", key, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving key {key} to storage: {ex.Message}");
        }
    }

    public async ValueTask RemoveItemAsync(string key)
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spendLogStorage.removeItem", key);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing key {key} from storage: {ex.Message}");
        }
    }

    public async ValueTask ClearAsync()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("spendLogStorage.clear");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error clearing storage: {ex.Message}");
        }
    }

    public async ValueTask<bool> HasKeyAsync(string key)
    {
        try
        {
            return await _jsRuntime.InvokeAsync<bool>("spendLogStorage.hasKey", key);
        }
        catch
        {
            return false;
        }
    }
}
