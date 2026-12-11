using System.Collections.Generic;
using UnityEngine;

/// <summary>Iconos de 32 px dibujados en una sola textura Point, compartida por la portada.</summary>
internal sealed class IconosMenuNovaTech
{
    internal enum Icono { Misiones, Jugar, Ajustes, Musica, Sonido, Perfil, Intro, Salir, Portatil, Servidor, Candado }
    private const int Lado = 32;
    private const int Columnas = 4;
    private const int Filas = 3;
    private readonly Color32[] pixeles = new Color32[Lado * Lado * Columnas * Filas];
    private int indice;
    internal Texture2D Textura { get; }

    internal IconosMenuNovaTech()
    {
        indice = (int)Icono.Misiones;
        Trazo(3, 21, 12, 18); Trazo(12, 18, 20, 21); Trazo(20, 21, 28, 18);
        Trazo(3, 21, 1, 28); Trazo(1, 28, 11, 25); Trazo(11, 25, 20, 28); Trazo(20, 28, 30, 25); Trazo(30, 25, 28, 18);
        Trazo(12, 19, 11, 25, 1); Trazo(20, 20, 20, 28, 1);
        Circulo(16, 9, 7); Poligono(new Vector2Int(10, 10), new Vector2Int(22, 10), new Vector2Int(16, 22)); Circulo(16, 9, 3, false);
        indice = (int)Icono.Jugar;
        Poligono(new Vector2Int(7, 3), new Vector2Int(10, 3), new Vector2Int(28, 14), new Vector2Int(28, 17), new Vector2Int(10, 28), new Vector2Int(7, 28), new Vector2Int(5, 26), new Vector2Int(5, 5));
        indice = (int)Icono.Ajustes;
        Circulo(16, 16, 11);
        for (int i = 0; i < 8; i++)
        {
            float angulo = i * Mathf.PI / 4f;
            int x = Mathf.RoundToInt(16 + Mathf.Cos(angulo) * 12);
            int y = Mathf.RoundToInt(16 + Mathf.Sin(angulo) * 12);
            Caja(x - 2, y - 2, 5, 5);
        }
        Circulo(16, 16, 5, false);
        indice = (int)Icono.Musica;
        Caja(11, 8, 3, 17); Caja(23, 5, 3, 17); Trazo(12, 8, 24, 5, 4);
        Circulo(9, 24, 4); Circulo(21, 21, 4);
        indice = (int)Icono.Sonido;
        Caja(3, 11, 5, 10); Poligono(new Vector2Int(7, 11), new Vector2Int(15, 5), new Vector2Int(15, 26), new Vector2Int(7, 20));
        Trazo(19, 11, 22, 15); Trazo(22, 15, 22, 18); Trazo(22, 18, 19, 21);
        Trazo(24, 7, 28, 12); Trazo(28, 12, 28, 20); Trazo(28, 20, 24, 25);
        indice = (int)Icono.Perfil;
        Circulo(16, 9, 6); Poligono(new Vector2Int(5, 26), new Vector2Int(5, 22), new Vector2Int(10, 17), new Vector2Int(22, 17), new Vector2Int(27, 22), new Vector2Int(27, 26));
        indice = (int)Icono.Intro;
        Caja(3, 7, 26, 19); Caja(7, 10, 18, 13, false);
        for (int y = 9; y <= 24; y += 5) { Pixel(5, y, false); Pixel(27, y, false); }
        Poligono(new Vector2Int(13, 11), new Vector2Int(21, 16), new Vector2Int(13, 21));
        indice = (int)Icono.Salir;
        Caja(4, 5, 13, 22); Caja(7, 8, 10, 16, false); Caja(15, 10, 2, 12, false);
        Trazo(12, 16, 26, 16, 3); Trazo(22, 11, 27, 16, 2); Trazo(27, 16, 22, 21, 2);
        indice = (int)Icono.Portatil;
        Caja(5, 4, 22, 19); Caja(8, 7, 16, 13, false);
        Poligono(new Vector2Int(6, 23), new Vector2Int(26, 23), new Vector2Int(30, 27), new Vector2Int(2, 27));
        Trazo(12, 16, 12, 10); Trazo(12, 10, 19, 16); Trazo(19, 16, 19, 10);
        indice = (int)Icono.Servidor;
        for (int y = 4; y < 27; y += 8)
        {
            Caja(4, y, 24, 6); Caja(7, y + 2, 2, 2, false); Caja(12, y + 2, 11, 2, false);
        }
        indice = (int)Icono.Candado;
        Circulo(16, 12, 8); Circulo(16, 12, 5, false); Caja(6, 14, 20, 14);
        Circulo(16, 19, 2, false); Caja(15, 19, 2, 5, false);

        Textura = new Texture2D(Lado * Columnas, Lado * Filas, TextureFormat.RGBA32, false)
        {
            name = "Iconos pixel · NovaTech", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };
        Textura.SetPixels32(pixeles);
        Textura.Apply(false, true);
    }

    internal static Rect UV(Icono icono)
    {
        int celda = (int)icono;
        return new Rect((float)(celda % Columnas) / Columnas, (float)(celda / Columnas) / Filas, 1f / Columnas, 1f / Filas);
    }

    private void Pixel(int x, int y, bool pintar = true)
    {
        if (x < 0 || x >= Lado || y < 0 || y >= Lado) return;
        int columna = (indice % Columnas) * Lado + x;
        int fila = (indice / Columnas) * Lado + (Lado - 1 - y);
        pixeles[fila * Lado * Columnas + columna] = pintar ? new Color32(255, 255, 255, 255) : default;
    }

    private void Caja(int x, int y, int ancho, int alto, bool pintar = true)
    {
        for (int i = 0; i < ancho; ++i)
            for (int j = 0; j < alto; ++j) Pixel(x + i, y + j, pintar);
    }

    private void Circulo(int x, int y, int radio, bool pintar = true)
    {
        for (int i = -radio; i <= radio; ++i)
            for (int j = -radio; j <= radio; ++j)
                if (i * i + j * j <= radio * radio) Pixel(x + i, y + j, pintar);
    }

    private void Trazo(int x, int y, int x2, int y2, int grosor = 2)
    {
        int pasos = Mathf.Max(Mathf.Abs(x2 - x), Mathf.Abs(y2 - y));
        for (int i = 0; i <= pasos; i++)
        {
            float t = pasos == 0 ? 0 : (float)i / pasos;
            Caja(Mathf.RoundToInt(Mathf.Lerp(x, x2, t)) - grosor / 2, Mathf.RoundToInt(Mathf.Lerp(y, y2, t)) - grosor / 2, grosor, grosor);
        }
    }

    private void Poligono(params Vector2Int[] vertices)
    {
        for (int y = 0; y < Lado; ++y)
            for (int x = 0; x < Lado; ++x)
            {
                bool dentro = false;
                for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
                {
                    Vector2Int a = vertices[i], b = vertices[j];
                    if ((a.y > y) != (b.y > y) && x < (b.x - a.x) * (float)(y - a.y) / (b.y - a.y) + a.x)
                        dentro = !dentro;
                }
                if (dentro) Pixel(x, y);
            }
    }
}
