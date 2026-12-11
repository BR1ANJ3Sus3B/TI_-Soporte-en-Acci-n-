using UnityEngine;
using UnityEngine.UI;

/// <summary>Marco de geometría biselada dibujado en uGUI, sin texturas ni materiales exclusivos por botón.</summary>
[RequireComponent(typeof(CanvasRenderer))]
internal sealed class GraficoMenuNovaTech : MaskableGraphic
{
    internal Color Acento { get; set; }
    internal Color Superficie { get; set; }
    internal Color Sombra { get; set; }
    internal float Corte { get; set; }
    internal float Borde { get; set; }
    internal float Luz { get; set; }
    internal float Relieve { get; set; }

    protected override void OnPopulateMesh(VertexHelper malla)
    {
        malla.Clear();
        Rect rect = GetPixelAdjustedRect();
        if (rect.width < 8f || rect.height < 8f) return;
        float corte = Mathf.Min(Corte, Mathf.Min(rect.width, rect.height) * .24f);
        float grosor = Mathf.Min(Borde, corte * .5f);
        if (grosor <= 0f) return;

        if (Relieve > 0f)
        {
            var baseRect = rect;
            baseRect.y -= Relieve;
            Disco(malla, baseRect, corte, Sombra, Sombra);
        }
        if (Luz > 0f)
        {
            Anillo(malla, Margen(rect, -7f), corte + 3f, rect, corte, Alfa(Acento, Luz * .19f));
            Anillo(malla, Margen(rect, -13f), corte + 6f, Margen(rect, -7f), corte + 3f, Alfa(Acento, Luz * .07f));
        }
        Rect interior = Margen(rect, grosor);
        Anillo(malla, rect, corte, interior, corte - grosor * .45f, Acento);
        Disco(malla, interior, corte - grosor * .45f, Superficie, Color.Lerp(Superficie, Acento, .16f));
        Rect filo = Margen(rect, grosor + 5f);
        Anillo(malla, filo, corte * .8f, Margen(filo, 1.5f), corte * .78f, Alfa(Acento, .43f));
    }

    public override bool Raycast(Vector2 punto, Camera camara)
    {
        if (!base.Raycast(punto, camara) || !RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, punto, camara, out var local))
            return false;
        Rect rect = rectTransform.rect;
        float corte = Mathf.Min(Corte, Mathf.Min(rect.width, rect.height) * .24f);
        float dx = Mathf.Min(local.x - rect.xMin, rect.xMax - local.x);
        float dy = Mathf.Min(local.y - rect.yMin, rect.yMax - local.y);
        return dx >= 0f && dy >= 0f && dx + dy >= corte;
    }

    private static void Disco(VertexHelper malla, Rect rect, float corte, Color abajo, Color arriba)
    {
        int inicio = malla.currentVertCount;
        malla.AddVert(rect.center, Color.Lerp(abajo, arriba, .48f), Vector2.zero);
        for (int i = 0; i < 8; ++i)
        {
            Vector2 p = Punto(rect, corte, i);
            malla.AddVert(p, Color.Lerp(abajo, arriba, Mathf.InverseLerp(rect.yMin, rect.yMax, p.y)), Vector2.zero);
        }
        for (int i = 0; i < 8; ++i) malla.AddTriangle(inicio, inicio + 1 + i, inicio + 1 + (i + 1) % 8);
    }

    private static void Anillo(VertexHelper malla, Rect a, float corteA, Rect b, float corteB, Color color)
    {
        if (b.width <= 0f || b.height <= 0f) return;
        int inicio = malla.currentVertCount;
        for (int i = 0; i < 8; ++i)
        {
            malla.AddVert(Punto(a, corteA, i), color, Vector2.zero);
            malla.AddVert(Punto(b, corteB, i), color, Vector2.zero);
        }
        for (int i = 0; i < 8; ++i)
        {
            int actual = inicio + 2 * i;
            int siguiente = inicio + 2 * ((i + 1) % 8);
            malla.AddTriangle(actual, actual + 1, siguiente);
            malla.AddTriangle(siguiente, actual + 1, siguiente + 1);
        }
    }

    private static Vector2 Punto(Rect r, float corte, int i)
    {
        float c = Mathf.Clamp(corte, 0f, Mathf.Min(r.width, r.height) * .5f);
        switch (i)
        {
            case 0: return new Vector2(r.xMin + c, r.yMin);
            case 1: return new Vector2(r.xMin, r.yMin + c);
            case 2: return new Vector2(r.xMin, r.yMax - c);
            case 3: return new Vector2(r.xMin + c, r.yMax);
            case 4: return new Vector2(r.xMax - c, r.yMax);
            case 5: return new Vector2(r.xMax, r.yMax - c);
            case 6: return new Vector2(r.xMax, r.yMin + c);
            default: return new Vector2(r.xMax - c, r.yMin);
        }
    }

    private static Rect Margen(Rect r, float cantidad) => Rect.MinMaxRect(r.xMin + cantidad, r.yMin + cantidad, r.xMax - cantidad, r.yMax - cantidad);
    private static Color Alfa(Color c, float alfa) { c.a *= alfa; return c; }
}
