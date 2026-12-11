using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Audio global del juego: música de fondo con fundido cruzado entre áreas y efectos
/// cortos (pasos, interacción, acierto y error). El objeto se crea solo al arrancar y
/// sobrevive a los cambios de escena, de modo que cualquier nivel tiene sonido sin
/// asignar clips en el inspector: los archivos viven en <c>Resources/Audio</c>.
/// </summary>
[DisallowMultipleComponent]
public sealed class AudioManager : MonoBehaviour
{
    private const string RutaMenu = "Audio/Musica/Menu";
    private const string RutaIntroduccion = "Audio/Musica/Introduccion";
    private const string RutaOficina = "Audio/Musica/Oficina";
    private const string RutaRedes = "Audio/Musica/Redes";
    private const string RutaPaso = "Audio/Sfx/Paso";
    private const string RutaInteraccion = "Audio/Sfx/Interacto";
    private const string RutaExito = "Audio/Sfx/Exito";
    private const string RutaError = "Audio/Sfx/Error";

    private const string PrefMusica = "novatech_volumen_musica";
    private const string PrefSonido = "novatech_volumen_sonido";

    private const float MusicaPorDefecto = 0.45f;
    private const float SonidoPorDefecto = 0.8f;
    private const float FactorAtenuacion = 0.45f;
    private const float VelocidadFundido = 0.9f;

    private static AudioManager instancia;
    private static float volumenMusicaPrevio = MusicaPorDefecto;
    private static float volumenSonidoPrevio = SonidoPorDefecto;

    private readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    private AudioSource fuenteA;
    private AudioSource fuenteB;
    private AudioSource fuenteEfectos;
    private AudioSource musicaActual;
    private AudioSource musicaSaliente;
    private AudioClip temaActual;
    private bool atenuarFondo;

    /// <summary>Volumen de la música (0 a 1). Se guarda en PlayerPrefs.</summary>
    public static float VolumenMusica { get; private set; } = MusicaPorDefecto;

    /// <summary>Volumen de los efectos de sonido (0 a 1). Se guarda en PlayerPrefs.</summary>
    public static float VolumenSonido { get; private set; } = SonidoPorDefecto;

    public static bool MusicaActiva => VolumenMusica > 0.01f;
    public static bool SonidoActivo => VolumenSonido > 0.01f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CrearAlArrancar()
    {
        if (instancia != null) return;

        var go = new GameObject("Audio Global");
        UnityEngine.Object.DontDestroyOnLoad(go);
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;

        VolumenMusica = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefMusica, MusicaPorDefecto));
        VolumenSonido = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefSonido, SonidoPorDefecto));
        volumenMusicaPrevio = VolumenMusica > 0.01f ? VolumenMusica : MusicaPorDefecto;
        volumenSonidoPrevio = VolumenSonido > 0.01f ? VolumenSonido : SonidoPorDefecto;

        fuenteA = CrearFuente("Musica A", true);
        fuenteB = CrearFuente("Musica B", true);
        fuenteEfectos = CrearFuente("Efectos", false);

        // La primera petición de tema cambia a la otra fuente y arranca con fundido.
        musicaActual = fuenteB;

        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void Start()
    {
        // Cubre la primera escena del juego si el aviso de carga no llegó antes.
        if (temaActual == null) PonerTema(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            instancia = null;
        }
    }

    private void Update()
    {
        float objetivo = VolumenMusica * (atenuarFondo ? FactorAtenuacion : 1f);

        if (musicaActual != null)
            musicaActual.volume = Mathf.MoveTowards(
                musicaActual.volume, objetivo, VelocidadFundido * Time.unscaledDeltaTime);

        if (musicaSaliente == null) return;

        musicaSaliente.volume = Mathf.MoveTowards(
            musicaSaliente.volume, 0f, VelocidadFundido * Time.unscaledDeltaTime);

        if (musicaSaliente.volume <= 0.001f)
        {
            musicaSaliente.Stop();
            musicaSaliente = null;
        }
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        PonerTema(escena.name);
    }

    // --------------------------------------------------------------- Música

    private static string TemaDe(string escena)
    {
        switch (escena)
        {
            case "MainMenu": return RutaMenu;
            case "03_SinConexion":
            case "04_CodigoRojo": return RutaRedes;
            default: return RutaOficina;
        }
    }

    public static void ReproducirIntroduccion()
    {
        if (instancia != null) instancia.CambiarTema(RutaIntroduccion);
    }

    public static void RestaurarTemaDeEscena()
    {
        if (instancia != null) instancia.PonerTema(SceneManager.GetActiveScene().name);
    }

    private void PonerTema(string escena) => CambiarTema(TemaDe(escena));

    private void CambiarTema(string ruta)
    {
        var clip = CargarClip(ruta);
        if (clip == null || clip == temaActual) return;

        temaActual = clip;

        musicaSaliente = musicaActual;
        musicaActual = musicaActual == fuenteA ? fuenteB : fuenteA;
        musicaActual.clip = clip;
        musicaActual.volume = 0f;
        musicaActual.Play();
    }

    /// <summary>Baja la música mientras hay un panel, un diálogo o un reporte abierto.</summary>
    public static void AtenuarFondo(bool atenuar)
    {
        if (instancia == null) return;
        instancia.atenuarFondo = atenuar;
    }

    public static void CambiarMusica(float delta)
    {
        VolumenMusica = Mathf.Clamp01(Mathf.Round((VolumenMusica + delta) * 20f) / 20f);
        if (VolumenMusica > 0.01f) volumenMusicaPrevio = VolumenMusica;
        PlayerPrefs.SetFloat(PrefMusica, VolumenMusica);
        PlayerPrefs.Save();
    }

    public static void CambiarSonido(float delta)
    {
        VolumenSonido = Mathf.Clamp01(Mathf.Round((VolumenSonido + delta) * 20f) / 20f);
        if (VolumenSonido > 0.01f) volumenSonidoPrevio = VolumenSonido;
        PlayerPrefs.SetFloat(PrefSonido, VolumenSonido);
        PlayerPrefs.Save();
    }

    public static void AlternarMusica()
    {
        if (VolumenMusica > 0.01f)
        {
            volumenMusicaPrevio = VolumenMusica;
            VolumenMusica = 0f;
        }
        else
        {
            VolumenMusica = volumenMusicaPrevio > 0.01f ? volumenMusicaPrevio : MusicaPorDefecto;
        }

        PlayerPrefs.SetFloat(PrefMusica, VolumenMusica);
        PlayerPrefs.Save();
    }

    public static void AlternarSonido()
    {
        if (VolumenSonido > 0.01f)
        {
            volumenSonidoPrevio = VolumenSonido;
            VolumenSonido = 0f;
        }
        else
        {
            VolumenSonido = volumenSonidoPrevio > 0.01f ? volumenSonidoPrevio : SonidoPorDefecto;
        }

        PlayerPrefs.SetFloat(PrefSonido, VolumenSonido);
        PlayerPrefs.Save();
    }

    // -------------------------------------------------------------- Efectos

    /// <summary>Paso de Alex al caminar o correr.</summary>
    public static void Paso()
    {
        if (instancia == null) return;
        instancia.Efecto(RutaPaso, 0.35f, 0.08f);
    }

    /// <summary>Confirmación de interfaz: abrir un panel, elegir una opción, interactuar.</summary>
    public static void Interaccion()
    {
        if (instancia == null) return;
        instancia.Efecto(RutaInteraccion, 0.45f);
    }

    /// <summary>Acierto o misión completada.</summary>
    public static void Exito()
    {
        if (instancia == null) return;
        instancia.Efecto(RutaExito, 0.7f);
    }

    /// <summary>Respuesta incorrecta o acción bloqueada.</summary>
    public static void Error()
    {
        if (instancia == null) return;
        instancia.Efecto(RutaError, 0.55f);
    }

    private void Efecto(string ruta, float volumen, float variacionTono = 0f)
    {
        if (fuenteEfectos == null || VolumenSonido <= 0.001f) return;

        var clip = CargarClip(ruta);
        if (clip == null) return;

        fuenteEfectos.pitch = 1f + Random.Range(-variacionTono, variacionTono);
        fuenteEfectos.PlayOneShot(clip, Mathf.Clamp01(volumen) * VolumenSonido);
    }

    // -------------------------------------------------------------- Utilidad

    private AudioSource CrearFuente(string nombre, bool esMusica)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(transform, false);

        var fuente = go.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = esMusica;
        fuente.spatialBlend = 0f;
        fuente.volume = 0f;
        return fuente;
    }

    private AudioClip CargarClip(string ruta)
    {
        if (string.IsNullOrEmpty(ruta)) return null;

        if (cache.TryGetValue(ruta, out var guardado) && guardado != null) return guardado;

        var clip = Resources.Load<AudioClip>(ruta);
        if (clip == null)
        {
            Debug.LogWarning("AudioManager: no se encontró el clip " + ruta);
            return null;
        }

        cache[ruta] = clip;
        return clip;
    }
}
