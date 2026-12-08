using UnityEngine;

/// <summary>
/// Genera en tiempo de ejecución los sprites auxiliares que el proyecto no tiene como
/// asset: el marcador flotante que señala un objetivo y el cable suelto del incidente.
/// Se generan una sola vez y se comparten.
/// </summary>
public static class Iconos
{
    private static Sprite marcador;
    private static Sprite cable;
    private static Sprite teclado;
    private static Sprite mostrador;

    /// <summary>Anillo blanco; el color real lo pone el SpriteRenderer del marcador.</summary>
    public static Sprite Marcador
    {
        get
        {
            if (marcador == null) marcador = GenerarMarcador(64);
            return marcador;
        }
    }

    /// <summary>Cable de alimentación con enchufe, usado por el objeto interactivo.</summary>
    public static Sprite Cable
    {
        get
        {
            if (cable == null) cable = GenerarCable(48);
            return cable;
        }
    }

    /// <summary>Teclado con la tecla Bloq Mayús resaltada.</summary>
    public static Sprite Teclado
    {
        get
        {
            if (teclado == null) teclado = GenerarTeclado(48, 34);
            return teclado;
        }
    }

    /// <summary>Mostrador de recepción con su terminal de consulta.</summary>
    public static Sprite Mostrador
    {
        get
        {
            if (mostrador == null) mostrador = GenerarMostrador(48, 34);
            return mostrador;
        }
    }

    private static Sprite GenerarMarcador(int lado)
    {
        var pixeles = new Color[lado * lado];
        float centro = (lado - 1) * 0.5f;
        float exterior = lado * 0.46f;
        float interior = lado * 0.33f;

        for (int y = 0; y < lado; y++)
            for (int x = 0; x < lado; x++)
            {
                float dx = x - centro;
                float dy = y - centro;
                float distancia = Mathf.Sqrt(dx * dx + dy * dy);

                float alfa = 0f;
                if (distancia <= exterior && distancia >= interior) alfa = 1f;

                // Punta hacia abajo, para que el anillo apunte al objeto que señala.
                if (y < centro - lado * 0.02f && y > centro - lado * 0.30f)
                {
                    float ancho = Mathf.Lerp(lado * 0.22f, 0f, (centro - lado * 0.02f - y) / (lado * 0.28f));
                    if (Mathf.Abs(dx) <= ancho) alfa = 1f;
                }

                pixeles[y * lado + x] = new Color(1f, 1f, 1f, alfa);
            }

        return Construir(pixeles, lado, lado, lado, "Icono_Marcador");
    }

    private static Sprite GenerarCable(int lado)
    {
        var pixeles = new Color[lado * lado];
        var vacio = new Color(0f, 0f, 0f, 0f);
        for (int i = 0; i < pixeles.Length; i++) pixeles[i] = vacio;

        var cuerpo = new Color(0.14f, 0.15f, 0.18f, 1f);
        var brillo = new Color(0.34f, 0.36f, 0.40f, 1f);

        // Tramo de cable ondulado.
        for (int x = 4; x < 37; x++)
        {
            float t = (x - 4) / 33f;
            float y = 15f + Mathf.Sin(t * Mathf.PI * 1.7f) * 7.5f;
            for (int d = -1; d <= 1; d++)
            {
                int yy = Mathf.RoundToInt(y) + d;
                if (yy < 0 || yy >= lado) continue;
                pixeles[yy * lado + x] = d == 0 ? cuerpo : brillo;
            }
        }

        // Enchufe en el extremo.
        var carcasa = new Color(0.86f, 0.88f, 0.91f, 1f);
        var clavija = new Color(0.55f, 0.58f, 0.63f, 1f);
        for (int y = 8; y < 24; y++)
            for (int x = 36; x < 45; x++)
            {
                bool dentro = y > 8 && y < 23 && x > 36 && x < 44;
                if (!dentro) continue;
                pixeles[y * lado + x] = y >= 13 && y <= 18 ? clavija : carcasa;
            }

        return Construir(pixeles, lado, lado, lado, "Icono_Cable");
    }

    private static Sprite GenerarTeclado(int ancho, int alto)
    {
        var pixeles = new Color[ancho * alto];
        for (int i = 0; i < pixeles.Length; i++) pixeles[i] = new Color(0f, 0f, 0f, 0f);

        var carcasa = new Color(0.20f, 0.22f, 0.27f, 1f);
        var borde = new Color(0.42f, 0.46f, 0.52f, 1f);
        var tecla = new Color(0.38f, 0.41f, 0.47f, 1f);
        var caps = new Color(1f, 0.72f, 0.18f, 1f);

        // Carcasa del teclado.
        for (int y = 5; y < alto - 4; y++)
            for (int x = 2; x < ancho - 2; x++)
                pixeles[y * ancho + x] = carcasa;
        for (int x = 2; x < ancho - 2; x++)
        {
            pixeles[5 * ancho + x] = borde;
            pixeles[(alto - 5) * ancho + x] = borde;
        }

        // Filas de teclas.
        for (int fila = 0; fila < 3; fila++)
            for (int col = 0; col < 10; col++)
            {
                int x0 = 5 + col * 4;
                int y0 = 8 + fila * 6;
                for (int dy = 0; dy < 4 && y0 + dy < alto - 5; dy++)
                    for (int dx = 0; dx < 3 && x0 + dx < ancho - 3; dx++)
                        pixeles[(y0 + dy) * ancho + (x0 + dx)] = tecla;
            }

        // Tecla Bloq Mayús resaltada en la esquina inferior izquierda.
        for (int y = 20; y <= 25 && y < alto; y++)
            for (int x = 5; x <= 13 && x < ancho; x++)
                pixeles[y * ancho + x] = caps;
        for (int x = 5; x <= 13 && x < ancho; x++)
            pixeles[23 * ancho + x] = new Color(0.55f, 0.36f, 0.05f, 1f);

        return Construir(pixeles, ancho, alto, ancho, "Icono_Teclado");
    }

    private static Sprite GenerarMostrador(int ancho, int alto)
    {
        var pixeles = new Color[ancho * alto];
        for (int i = 0; i < pixeles.Length; i++) pixeles[i] = new Color(0f, 0f, 0f, 0f);

        var cuerpo = new Color(0.30f, 0.34f, 0.40f, 1f);
        var encimera = new Color(0.62f, 0.68f, 0.75f, 1f);
        var panel = new Color(0.14f, 0.16f, 0.20f, 1f);
        var pantalla = new Color(0.29f, 0.90f, 1f, 1f);

        // Cuerpo del mostrador.
        for (int y = 4; y <= 17; y++)
            for (int x = 2; x < ancho - 2; x++)
                pixeles[y * ancho + x] = cuerpo;

        // Encimera.
        for (int x = 1; x < ancho - 1; x++)
            for (int y = 18; y <= 20; y++)
                pixeles[y * ancho + x] = encimera;

        // Terminal sobre la encimera.
        for (int y = 21; y <= 29; y++)
            for (int x = 26; x <= 45; x++)
                pixeles[y * ancho + x] = panel;
        for (int y = 23; y <= 27; y++)
            for (int x = 28; x <= 43; x++)
                pixeles[y * ancho + x] = pantalla;

        // Detalle del frontal.
        for (int x = 6; x <= 20; x++)
            pixeles[10 * ancho + x] = encimera;

        return Construir(pixeles, ancho, alto, ancho, "Icono_Mostrador");
    }

    private static Sprite Construir(Color[] pixeles, int ancho, int alto, float pixelesPorUnidad, string nombre)
    {
        var textura = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
        textura.name = nombre + "_Tex";
        textura.filterMode = FilterMode.Bilinear;
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.SetPixels(pixeles);
        textura.Apply();

        var sprite = Sprite.Create(textura, new Rect(0, 0, ancho, alto),
            new Vector2(0.5f, 0.5f), pixelesPorUnidad);
        sprite.name = nombre;
        return sprite;
    }
}
