using System;
using System.IO;
using UnityEngine;

// Põe no Player. Em Play, carrega F12 para tirar um screenshot.
// As imagens ficam na pasta "Screenshots" do projeto (ao lado de Assets).
public class ScreenshotTaker : MonoBehaviour
{
    public KeyCode tecla = KeyCode.F12;
    public int largura = 1920;
    public int altura = 1080;
    public Camera cam; // se ficar vazio, usa a Main Camera

    void Update()
    {
        if (Input.GetKeyDown(tecla))
            TirarScreenshot();
    }

    public void TirarScreenshot()
    {
        if (cam == null) cam = Camera.main;

        // Renderiza a câmara para uma textura com a resolução escolhida
        RenderTexture rt = new RenderTexture(largura, altura, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        Texture2D img = new Texture2D(largura, altura, TextureFormat.RGB24, false);
        img.ReadPixels(new Rect(0, 0, largura, altura), 0, 0);
        img.Apply();

        cam.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        // Guarda o PNG
        string pasta = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
        Directory.CreateDirectory(pasta);
        string caminho = Path.Combine(pasta, $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png");
        File.WriteAllBytes(caminho, img.EncodeToPNG());
        Destroy(img);

        Debug.Log("Screenshot guardado: " + caminho);
    }
}
