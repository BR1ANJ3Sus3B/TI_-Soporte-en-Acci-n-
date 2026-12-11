using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class RenderTaller02
{
    public static string Execute()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);

        int ancho = 900;
        int alto = 700;
        float mitad = 3.6f;
        var centro = new Vector2(-5.8f, 13.2f);

        var go = new GameObject("__TallerCam__");
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = mitad;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.06f, 0.16f, 0.10f, 1f);
        cam.nearClipPlane = -100f;
        cam.farClipPlane = 100f;
        go.transform.position = new Vector3(centro.x, centro.y, -20f);

        var rt = new RenderTexture(ancho, alto, 24);
        cam.targetTexture = rt;
        cam.Render();

        RenderTexture.active = rt;
        var tex = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
        tex.Apply();
        RenderTexture.active = null;

        Directory.CreateDirectory("Tools/ref");
        File.WriteAllBytes("Tools/ref/taller02.png", tex.EncodeToPNG());

        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(go);

        return "OK Tools/ref/taller02.png";
    }
}
