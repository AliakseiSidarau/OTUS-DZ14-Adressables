using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetProvider
{
    private Dictionary<string, AsyncOperationHandle<Sprite>> _spriteHandles
        = new ();

    public async Task<Sprite> LoadSprite(AssetReference assetReference)
    {
        string key = assetReference.AssetGUID;
        if (_spriteHandles.TryGetValue(key, out var cachedHandle))
        {
            if (cachedHandle.IsValid())
            {
                Debug.Log("Спрайт уже загружен");
                return cachedHandle.Result;
            }
            _spriteHandles.Remove(key);
        }

        AsyncOperationHandle<Sprite> handle = assetReference.LoadAssetAsync<Sprite>();

        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            _spriteHandles[key] = handle;
            Debug.Log($"Спрайт загружен - {key}");
            return handle.Result;
        }
        
        Debug.Log($"Ошибка загрузки спрайта - {key}");
        return null;
    }

    public void Release(AssetReference assetReference)
    {
        string key = assetReference.AssetGUID;
        
        if (_spriteHandles.TryGetValue(key, out var handle))
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
                Debug.Log($"Спрайт удален - {key}");
            }
            _spriteHandles.Remove(key);
        }
    }
}
