using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.App
{
    public static class ImageLoader
    {
        public static void LoadImage(Image imageObject, string imageNameWithoutExtension)
        {
            string resourcePath = $"Images/{imageNameWithoutExtension}";

            Sprite sprite = Resources.Load<Sprite>(resourcePath);

            if (sprite != null)
            {
                imageObject.sprite = sprite;
                Debug.Log($"Картинка загружена: {resourcePath}");
            }
            else
            {
                Debug.Log($"Картинка не загружена!!: {resourcePath}");
            }
        }
    }
}
