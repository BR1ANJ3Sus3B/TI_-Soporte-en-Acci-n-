using System.IO;
using UnityEngine;

public static class RenderZoom02
{
    public static string Execute()
    {
        var taller = GameObject.Find("Gameplay/Nivel02");
        var sb = new System.Text.StringBuilder();
        if (taller != null)
            foreach (Transform t in taller.transform)
            {
                var sr = t.GetComponent<SpriteRenderer>();
                sb.AppendLine(t.name + " pos=" + t.position.ToString("F2") +
                              " bounds=" + (sr != null ? sr.bounds.size.ToString("F2") : "-") +
                              " orden=" + (sr != null ? sr.sortingOrder : -999));
            }

        int ancho = 800;
        int alto = 800;
        float mitad = 2.7f;
        var centro = new Vector2(-4.0f, 13.6f);

        var go = new GameObject("__ZoomCam__");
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
        File.WriteAllBytes("Tools/ref/zoom02.png", tex.EncodeToPNG());

        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);
        Object.DestroyImmediate(go);

        return sb.ToString() + "OK Tools/ref/zoom02.png";
    }
}
