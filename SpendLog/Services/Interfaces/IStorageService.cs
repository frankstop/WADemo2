namespace SpendLog.Services.Interfaces;

public interface IStorageService
{
    ValueTask<T?> GetItemAsync<T>(string key);
    ValueTask SetItemAsync<T>(string key, T value);
    ValueTask RemoveItemAsync(string key);
    ValueTask ClearAsync();
    ValueTask<bool> HasKeyAsync(string key);
}
