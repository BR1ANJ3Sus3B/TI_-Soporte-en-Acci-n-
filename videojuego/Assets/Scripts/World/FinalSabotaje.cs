using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Desenlace jugable de Código rojo y puesta en escena del arresto.</summary>
public sealed class FinalSabotaje : MonoBehaviour
{
    private SecretRoomDoor puerta;
    private Transform saboteador;
    private Transform consola;
    private SpriteRenderer uniformeBase;
    private bool arrestoEnCurso;
    private static FinalSabotaje instancia;

    private SaveData Datos => ProgressService.Instancia?.Datos;
    private bool EvidenciaLista => Datos?.objetivos?.Contains(CampanaNovaTech.Evidencia) == true;
    private bool Arrestado => CampanaNovaTech.FinalResuelto(Datos);
    public static bool CinematicaActiva => instancia != null && instancia.arrestoEnCurso;

    public void Configurar(SecretRoomDoor entrada)
    {
        instancia = this;
        puerta = entrada;
        saboteador = transform.Find("Saboteador");
        consola = transform.Find("Escritorio_Sabotaje");
        if (saboteador == null || consola == null || puerta == null)
        {
            Debug.LogError("El final de NovaTech necesita la puerta, el escritorio y el saboteador.", this);
            return;
        }

        if (saboteador.TryGetComponent<ObjetoExaminable>(out var anterior)) anterior.enabled = false;
        consola.gameObject.AddComponent<PuntoFinalSabotaje>().Configurar("Resguardar los registros",
            () => PuedeActuar() && !EvidenciaLista, RecogerEvidencia);
        saboteador.gameObject.AddComponent<PuntoFinalSabotaje>().Configurar("Enfrentar al saboteador",
            () => PuedeActuar() && EvidenciaLista, Enfrentar);
    }

    private void Start()
    {
        var modelo = GameObject.Find("NPC_Richard");
        if (modelo != null) uniformeBase = modelo.GetComponentInChildren<SpriteRenderer>();
        if (Arrestado && saboteador != null) saboteador.gameObject.SetActive(false);
        var efecto = GetComponentInChildren<EfectoSabotaje>();
        if (Arrestado && efecto != null) efecto.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
    }

    private bool PuedeActuar() => puerta != null && puerta.Desbloqueada &&
        CampanaNovaTech.PuedeInvestigar(Datos) && !Arrestado && !arrestoEnCurso;

    public static void MostrarObjetivoActual()
    {
        var final = instancia;
        var ui = GameUI.Instancia;
        if (ui == null) return;
        var datos = ProgressService.Instancia?.Datos;
        if (CampanaNovaTech.FinalResuelto(datos))
            ui.MostrarObjetivo("EXPEDIENTE CERRADO", "La policía se llevó al saboteador. Puedes regresar al menú desde Pausa.");
        else if (!CampanaNovaTech.PuedeInvestigar(datos))
            ui.MostrarObjetivo("EXPEDIENTE INCOMPLETO", "Vuelve a Misiones y completa los reportes pendientes para revelar el escondite.");
        else if (final != null && final.puerta != null && final.puerta.Desbloqueada)
            ui.MostrarObjetivo("EL ESCONDITE", final.EvidenciaLista
                ? "La evidencia está a salvo. Enfrenta al saboteador."
                : "Examina la consola del escondite y resguarda sus registros.");
        else
            ui.MostrarObjetivo("ÚLTIMA PISTA", "Busca la pared falsa al fondo del laboratorio de redes, en el lado este.");
    }

    private void RecogerEvidencia()
    {
        GameUI.Instancia?.MostrarDecision("La consola vincula los cuatro incidentes. ¿Qué haces con el registro?",
            new[] { "Resguardar una copia y dejar el original intacto", "Borrar el registro para detenerlo", "Enfrentarlo sin guardar la evidencia" },
            respuesta =>
            {
                if (respuesta != 0)
                {
                    AudioManager.Error();
                    GameUI.Instancia?.MostrarAviso("Necesitas conservar la evidencia. Puedes volver a intentarlo.", Color.white);
                    return;
                }

                ProgressService.Instancia?.MarcarObjetivo(CampanaNovaTech.Evidencia);
                AudioManager.Exito();
                Conversar(new[] {
                    new DialogueLine("Alex", "Los cuatro reportes coinciden con los registros de esta consola. Ya hay una copia fuera del equipo."),
                    new DialogueLine("Martín · Radio", "Recibido. La policía está en camino. No te pongas en riesgo, Alex.")
                }, MostrarObjetivoActual);
            });
    }

    private void Enfrentar()
    {
        Conversar(new[] {
            new DialogueLine("Saboteador", "Solo iba a ser un corte. No pensé que el equipo de soporte revisaría cada fallo. Todavía puedo borrar el rastro."),
            new DialogueLine("Alex", "Ya guardé una copia. Sé lo que hiciste desde el primer día.")
        }, () => GameUI.Instancia?.MostrarDecision("El saboteador se gira hacia la consola. ¿Cómo lo detienes?",
            new[] { "Pulsar el aislamiento del equipo y avisar por radio", "Dar un paso atrás y dejar que borre los registros", "Irme sin avisar a Martín" },
            respuesta =>
            {
                if (respuesta == 0) StartCoroutine(Arrestar());
                else
                {
                    AudioManager.Error();
                    GameUI.Instancia?.MostrarAviso("No has detenido el intento. Vuelve a enfrentarlo.", Color.white);
                }
            }));
    }

    private IEnumerator Arrestar()
    {
        arrestoEnCurso = true;
        var efecto = GetComponentInChildren<EfectoSabotaje>();
        if (efecto != null) efecto.gameObject.SetActive(false);
        GameUI.Instancia?.MostrarObjetivo("SABOTAJE DETENIDO", "El equipo quedó aislado. La policía está entrando.");
        var entrada = puerta.transform.position;
        var pasillo = entrada + new Vector3(-1.15f, 0, 0);
        var interior = entrada + new Vector3(2.2f, 0, 0);
        var segundoInterior = interior + new Vector3(0.7f, 0, 0);
        var frenteEscritorio = new Vector3(saboteador.position.x - 0.7f, interior.y, saboteador.position.z);
        var agente1 = CrearAgente("Agente 1", pasillo);
        var agente2 = CrearAgente("Agente 2", pasillo - new Vector3(0.65f, 0, 0));
        var renderer = saboteador.GetComponent<SpriteRenderer>();
        if (renderer != null) renderer.sortingOrder = 13;
        yield return Mover(agente1, interior, agente2, interior - new Vector3(0.75f, 0, 0), 1.3f);
        yield return Mover(agente1, segundoInterior, agente2, interior, 0.4f);

        bool conversacionTerminada = false;
        Conversar(new[] {
            new DialogueLine("Agente de policía", "Aléjese de la consola. Queda detenido por el sabotaje a NovaTech."),
            new DialogueLine("Saboteador", "Está bien. Ya no puedo hacer nada."),
            new DialogueLine("Agente de policía", "Alex, recibimos el expediente. Nosotros nos encargamos desde aquí.")
        }, () => conversacionTerminada = true);
        yield return new WaitUntil(() => conversacionTerminada);

        yield return Mover(saboteador, frenteEscritorio, agente1, segundoInterior, 0.58f);
        yield return Mover(saboteador, interior, agente1, interior + new Vector3(0.75f, 0, 0), 0.6f);
        yield return Mover(saboteador, pasillo, agente1, pasillo + new Vector3(0.55f, 0, 0), 1.4f,
            agente2, pasillo - new Vector3(0.6f, 0, 0));
        saboteador.gameObject.SetActive(false);
        Destroy(agente1.gameObject);
        Destroy(agente2.gameObject);

        ProgressService.Instancia?.MarcarObjetivo(CampanaNovaTech.Arresto);
        ProgressService.Instancia?.OtorgarInsignia("sabotaje_detenido");
        AudioManager.Exito();
        arrestoEnCurso = false;
        MostrarObjetivoActual();
        Conversar(new[] {
            new DialogueLine("Martín · Radio", "Los servicios están en pie y la policía se lo llevó. Buen primer turno, Alex. Ya puedes cerrar el expediente.")
        }, () => GameUI.Instancia?.MostrarBanner("NOVATECH A SALVO",
            "4 misiones completadas · Evidencia preservada · Saboteador detenido\nInsignia obtenida: Sabotaje detenido",
            () => SceneManager.LoadScene("MainMenu")));
    }

    private static void Conversar(DialogueLine[] lineas, Action alTerminar)
    {
        if (DialogueRunner.Instancia != null) DialogueRunner.Instancia.Reproducir(lineas, alTerminar);
        else alTerminar?.Invoke();
    }

    private Transform CrearAgente(string nombre, Vector3 posicion)
    {
        var actor = new GameObject(nombre);
        actor.transform.SetParent(transform, true);
        actor.transform.position = posicion;
        var visual = actor.AddComponent<SpriteRenderer>();
        var modelo = uniformeBase != null ? uniformeBase : saboteador.GetComponent<SpriteRenderer>();
        if (modelo != null)
        {
            visual.sprite = modelo.sprite;
            visual.sortingLayerID = modelo.sortingLayerID;
            actor.transform.localScale = modelo.transform.lossyScale;
        }
        visual.color = new Color(0.61f, 0.77f, 1f);
        visual.sortingOrder = 14;
        var rotulo = new GameObject("Identificación policial");
        rotulo.transform.SetParent(actor.transform, false);
        rotulo.transform.localPosition = new Vector3(0, 0.83f, 0);
        var texto = rotulo.AddComponent<TextMesh>();
        texto.text = "POLICÍA";
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 36;
        texto.characterSize = 0.044f;
        texto.anchor = TextAnchor.MiddleCenter;
        texto.alignment = TextAlignment.Center;
        texto.color = new Color(0.52f, 0.86f, 1f);
        var render = rotulo.GetComponent<MeshRenderer>();
        render.sharedMaterial = texto.font.material;
        render.sortingLayerID = visual.sortingLayerID;
        render.sortingOrder = 15;
        return actor.transform;
    }

    private static IEnumerator Mover(Transform a, Vector3 finA, Transform b, Vector3 finB, float tiempo,
        Transform c = null, Vector3 finC = default)
    {
        Vector3 inicioA = a.position, inicioB = b.position, inicioC = c != null ? c.position : default;
        for (float t = 0; t < tiempo; t += Time.unscaledDeltaTime)
        {
            float avance = t / tiempo;
            a.position = Vector3.Lerp(inicioA, finA, avance);
            b.position = Vector3.Lerp(inicioB, finB, avance);
            if (c != null) c.position = Vector3.Lerp(inicioC, finC, avance);
            yield return null;
        }
        a.position = finA;
        b.position = finB;
        if (c != null) c.position = finC;
    }
}
