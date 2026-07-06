using UnityEngine;

namespace Kit.Camera
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public class SaveScreenshotCameraScript : MonoBehaviour
    {
        private static SaveScreenshotCameraScript _instance;
        public static SaveScreenshotCameraScript Instance => _instance;

        private UnityEngine.Camera _camera;
        public UnityEngine.Camera Camera => _camera;

        private void Awake()
        {
            _instance = this;
            _camera = GetComponent<UnityEngine.Camera>();
        }

        private Texture2D GetScreenshotTexture()
        {
            RenderTexture screenTexture = new RenderTexture(Screen.width, Screen.height, 16);
            _camera.targetTexture = screenTexture;
            RenderTexture.active = screenTexture;
            _camera.Render();
            Texture2D renderedTexture = new Texture2D(Screen.width, Screen.height);
            renderedTexture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
            RenderTexture.active = null;
            
            // Get rid of transparent pixels
            Color[] pixels = renderedTexture.GetPixels();
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].a < 1f)
                {
                    pixels[i] = new Color(pixels[i].r, pixels[i].g, pixels[i].b, 1f);
                }
            }
            renderedTexture.SetPixels(pixels);
            
            return renderedTexture;
        }

        public void SaveScreenshotAsFile(string fileName)
        {
            Texture2D texture2D = GetScreenshotTexture();
            byte[] bytes = texture2D.EncodeToPNG();
            System.IO.File.WriteAllBytes(fileName, bytes);
        }

        public void SaveScreenshotAsFile(string fileName, int width, int height)
        {
            Texture2D texture2D = GetScreenshotTexture();
            TextureScale.Bilinear(texture2D, width, height);
            byte[] bytes = texture2D.EncodeToPNG();
            System.IO.File.WriteAllBytes(fileName, bytes);
        }
        
        public void SaveScreenshotAsFile(string fileName, float scale)
        {
            Texture2D texture2D = GetScreenshotTexture();
            TextureScale.Bilinear(texture2D, (int)(Screen.width * scale), (int)(Screen.height * scale));
            byte[] bytes = texture2D.EncodeToPNG();
            System.IO.File.WriteAllBytes(fileName, bytes);
        }
    }
}
