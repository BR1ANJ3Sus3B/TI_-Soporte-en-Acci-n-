using System.Text;
using UnityEngine;

/// <summary>Verifica en Play Mode al Saboteador, su efecto y la apertura de la pared falsa.</summary>
public static class VerificarSaboteadorPlay
{
    public static string Execute()
    {
        var sb = new StringBuilder();

        var jugador = Object.FindAnyObjectByType<PlayerMovement>();
        if (jugador == null) return "sin jugador";
        sb.AppendLine("jugador=" + jugador.transform.position.ToString("F2"));

        // Llevar a Alex al interior de la sala oculta.
        var destino = new Vector3(25.0f, 13.5f, 0f);
        jugador.transform.position = destino;
        var cuerpo = jugador.GetComponent<Rigidbody2D>();
        if (cuerpo != null) cuerpo.position = destino;

        var cercano = InteractableBase.MasCercano(destino, 1.9f);
        sb.AppendLine("masCercano=" + (cercano != null
            ? cercano.GetType().Name + " \"" + cercano.TextoInteraccion + "\""
            : "NINGUNO"));

        var saboteador = GameObject.Find("Gameplay/Escondite_Saboteador/Saboteador");
        sb.AppendLine("saboteador=" + (saboteador != null ? saboteador.transform.position.ToString("F2") : "FALTA"));

        if (saboteador != null)
        {
            var examinable = saboteador.GetComponent<ObjetoExaminable>();
            examinable.Interactuar();
            var runner = Object.FindAnyObjectByType<DialogueRunner>();
            sb.AppendLine("dialogoActivo=" + (runner != null && runner.Activo));
        }

        var pantalla = GameObject.Find("Gameplay/Escondite_Saboteador/Escritorio_Sabotaje/Pantalla_Sabotaje");
        if (pantalla != null)
        {
            var re = pantalla.GetComponent<SpriteRenderer>();
            sb.AppendLine("alfaPantalla=" + re.color.a.ToString("0.00") + " orden=" + re.sortingOrder);
        }

        var efecto = Object.FindAnyObjectByType<EfectoSabotaje>();
        sb.AppendLine("efecto=" + (efecto != null) + " chispa=" + (efecto != null && efecto.transform.Find("Chispa") != null));
        sb.AppendLine("clipChispas=" + (Resources.Load<AudioClip>("Audio/Sfx/Chispas") != null) +
            " tiempo=" + Time.time.ToString("F1"));

        var pared = GameObject.Find("Gameplay/Pared_Falsa");
        var puerta = pared != null ? pared.GetComponent<SecretRoomDoor>() : null;
        if (puerta != null)
        {
            sb.AppendLine("desbloqueadaAntes=" + puerta.Desbloqueada);
            puerta.Interactuar();
            var col = pared.GetComponent<Collider2D>();
            sb.AppendLine("desbloqueadaDespues=" + puerta.Desbloqueada +
                " colliderActivo=" + (col != null && col.enabled));
        }

        return sb.ToString();
    }
}
