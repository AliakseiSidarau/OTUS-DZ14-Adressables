using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

namespace DefaultNamespace
{
    public class IconLoader: MonoBehaviour
    {
        [Header("Addressable Reference")] public AssetReference IconReference;
        [Header("UI")] public Image iconImage;

        private AssetProvider _assetProvider;

        private void Awake()
        {
            _assetProvider = new AssetProvider();
        }

        public async void LoadIcon()
        {
            Sprite sprite = await _assetProvider.LoadSprite(IconReference);
            iconImage.sprite = sprite;
            Debug.Log("Иконка отображается!");
        }

        public void RemoveIcon()
        {
            iconImage.sprite = null;
            _assetProvider.Release(IconReference);
            Debug.Log("Иконка выгружена!");
        }
    }
}