using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.IO;

public class ImageLoader : MonoBehaviour
{
    [System.Serializable]
    public class ButtonInfo
    {
        public Button button;
        public string folderName; // Folder name where image should be loaded from
        public int imageIndex; // Index of the image to load
    }

    [Header("Buttons")]
    public ButtonInfo[] buttonInfos; // Array of buttons with additional info

    void Start()
    {
        StartCoroutine(LoadImages());
    }

    IEnumerator LoadImages()
    {
        for (int i = 0; i < buttonInfos.Length; i++)
        {
            string imagePath;
            string folderPath = Path.Combine(Application.streamingAssetsPath, buttonInfos[i].folderName);

            if (Directory.Exists(folderPath))
            {
                imagePath = Path.Combine(folderPath, (buttonInfos[i].imageIndex + 1) + ".png");
            }
            else
            {
                imagePath = Path.Combine(Application.streamingAssetsPath, (buttonInfos[i].imageIndex + 1) + ".png");
            }

            // Use WWW to load image
            using (WWW www = new WWW(imagePath))
            {
                yield return www;

                if (string.IsNullOrEmpty(www.error))
                {
                    Texture2D texture = www.texture;
                    if (texture != null)
                    {
                        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
                        buttonInfos[i].button.image.sprite = sprite;
                    }
                }
                else
                {
                    Debug.LogError("Failed to load image at path: " + imagePath);
                }
            }
        }
    }
}
