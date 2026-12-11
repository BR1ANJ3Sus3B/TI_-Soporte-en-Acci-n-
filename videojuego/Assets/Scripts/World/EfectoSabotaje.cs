using UnityEngine;

/// <summary>
/// Efecto del escondite del Saboteador: la pantalla del equipo parpadea en rojo y saltan
/// chispas mientras trabaja. El resplandor de la chispa se genera por código, así que no
/// necesita texturas ni partículas nuevas en el proyecto.
/// </summary>
public class EfectoSabotaje : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Copia del sprite del escritorio que se tiñe de rojo al parpadear.")]
    [SerializeField] private SpriteRenderer tinte;

    [Tooltip("Punto alrededor del cual saltan las chispas.")]
    [SerializeField] private Transform origenChispas;

    [Header("Parpadeo de la pantalla")]
    [SerializeField] private Color colorTinte = new Color(1f, 0.22f, 0.18f, 1f);
    [SerializeField, Range(0f, 1f)] private float alfaMinimo = 0.02f;
    [SerializeField, Range(0f, 1f)] private float alfaMaximo = 0.35f;

    [Header("Chispas")]
    [SerializeField] private Vector2 radioChispas = new Vector2(0.55f, 0.28f);
    [SerializeField] private float esperaMinima = 1.6f;
    [SerializeField] private float esperaMaxima = 4.2f;
    [SerializeField] private float duracionChispa = 0.12f;
    [SerializeField, Range(0f, 1f)] private float volumenChispas = 0.35f;

    private SpriteRenderer chispa;
    private AudioSource sonido;
    private AudioClip clipChispas;
    private float proximaChispa;
    private float finChispa;

    private void Awake()
    {
        if (origenChispas == null) origenChispas = transform;

        if (tinte != null)
            tinte.color = new Color(colorTinte.r, colorTinte.g, colorTinte.b, 0f);

        var go = new GameObject("Chispa");
        go.transform.SetParent(transform, false);
        chispa = go.AddComponent<SpriteRenderer>();
        chispa.sprite = CrearResplandor(32);
        chispa.sortingOrder = 12;
        chispa.enabled = false;

        sonido = GetComponent<AudioSource>();
        if (sonido == null) sonido = gameObject.AddComponent<AudioSource>();
        sonido.playOnAwake = false;
        sonido.loop = false;
        sonido.spatialBlend = 1f;
        sonido.minDistance = 2f;
        sonido.maxDistance = 9f;
        sonido.volume = 1f;

        clipChispas = Resources.Load<AudioClip>("Audio/Sfx/Chispas");

        ProgramarSiguienteChispa();
    }

    private void Update()
    {
        if (tinte != null)
        {
            // Parpadeo irregular: el monitor no falla a un ritmo fijo.
            float pulso = Mathf.PerlinNoise(Time.time * 9f, 0.37f);
            float alfa = Mathf.Lerp(alfaMinimo, alfaMaximo, pulso * pulso);
            tinte.color = new Color(colorTinte.r, colorTinte.g, colorTinte.b, alfa);
        }

        if (chispa != null && chispa.enabled && Time.time >= finChispa) chispa.enabled = false;

        if (Time.time >= proximaChispa) DispararChispa();
    }

    private void DispararChispa()
    {
        ProgramarSiguienteChispa();
        if (chispa == null) return;

        var punto = origenChispas.position;
        chispa.transform.position = new Vector3(
            punto.x + Random.Range(-radioChispas.x, radioChispas.x),
            punto.y + Random.Range(-radioChispas.y, radioChispas.y),
            punto.z);

        chispa.transform.localScale = Vector3.one * Random.Range(0.16f, 0.26f);
        chispa.color = new Color(1f, Random.Range(0.85f, 1f), Random.Range(0.55f, 0.85f), 1f);
        chispa.enabled = true;
        finChispa = Time.time + duracionChispa;

        if (sonido != null && clipChispas != null) sonido.PlayOneShot(clipChispas, volumenChispas);
    }

    private void ProgramarSiguienteChispa()
    {
        proximaChispa = Time.time + Random.Range(esperaMinima, esperaMaxima);
    }

    private static Sprite CrearResplandor(int lado)
    {
        var textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.DontSave
        };

        float centro = (lado - 1) * 0.5f;
        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float dx = (x - centro) / centro;
                float dy = (y - centro) / centro;
                float distancia = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, distancia * distancia));
            }
        }

        textura.Apply();
        return Sprite.Create(textura, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), lado);
    }
}
