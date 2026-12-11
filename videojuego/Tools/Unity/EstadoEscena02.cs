using System.Collections.Generic;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class EstadoEscena02
{
    public static string Execute()
    {
        StringBuilder sb = new StringBuilder();
        string original = SceneManager.GetActiveScene().path;
        EditorSceneManager.OpenScene("Assets/Scenes/Niveles/02_ProblemasDeHardware.unity", OpenSceneMode.Single);

        GameObject solidos = GameObject.Find("Grid/Tilemap_Solidos");
        Tilemap mapaSolidos = solidos != null ? solidos.GetComponent<Tilemap>() : null;
        TilemapCollider2D colSolidos = solidos != null ? solidos.GetComponent<TilemapCollider2D>() : null;
        if (colSolidos != null) colSolidos.ProcessTilemapChanges();

        sb.AppendLine("== Taller (Oficina N1) x -10..-2  y 10..16");
        for (int y = 16; y >= 10; y--)
        {
            sb.Append(y.ToString().PadLeft(3));
            sb.Append(" ");
            for (int x = -10; x <= -2; x++)
            {
                Vector3 centro = new Vector3(x + 0.5f, y + 0.5f, 0f);
                bool esMuro = mapaSolidos != null && mapaSolidos.HasTile(mapaSolidos.WorldToCell(centro));
                Collider2D[] otros = Physics2D.OverlapPointAll(new Vector2(centro.x, centro.y));
                bool hayOtro = false;
                foreach (Collider2D c in otros)
                {
                    if (c == null) continue;
                    if (solidos != null && c.transform.IsChildOf(solidos.transform)) continue;
                    hayOtro = true;
                }
                if (esMuro) sb.Append('#');
                else if (hayOtro) sb.Append('o');
                else sb.Append('.');
            }
            sb.AppendLine();
        }
        sb.AppendLine("     (# muro, o otro collider, . libre)");

        sb.AppendLine();
        sb.AppendLine("== Gameplay");
        GameObject gameplay = GameObject.Find("Gameplay");
        if (gameplay != null)
        {
            for (int i = 0; i < gameplay.transform.childCount; i++)
            {
                Transform t = gameplay.transform.GetChild(i);
                sb.AppendLine("   " + t.name + " pos=" + t.position.ToString("F2") + " activo=" + t.gameObject.activeSelf + " hijos=" + t.childCount);
            }
        }

        sb.AppendLine();
        sb.AppendLine("== NPCs");
        NpcInteractable[] npcs = Object.FindObjectsByType<NpcInteractable>(FindObjectsSortMode.None);
        foreach (NpcInteractable npc in npcs)
            sb.AppendLine("   " + npc.nombre + " pos=" + npc.transform.position.ToString("F2") + " nivelDialogo=" + (npc.GetComponent<LevelNpcDialogue>() != null));

        sb.AppendLine();
        sb.AppendLine("== Interactivos");
        InteractableBase[] interactivos = Object.FindObjectsByType<InteractableBase>(FindObjectsSortMode.None);
        foreach (InteractableBase it in interactivos)
            sb.AppendLine("   " + it.GetType().Name + " " + Ruta(it.transform) + " pos=" + it.transform.position.ToString("F2") + " activo=" + it.gameObject.activeInHierarchy);

        sb.AppendLine();
        sb.AppendLine("== IntegracionPersonajes");
        GameObject integ = GameObject.Find("IntegracionPersonajes");
        if (integ != null)
        {
            Component[] comps = integ.GetComponents<Component>();
            foreach (Component c in comps) sb.AppendLine("   " + c.GetType().Name);
        }

        sb.AppendLine();
        PlayerMovement jugador = Object.FindFirstObjectByType<PlayerMovement>();
        sb.AppendLine("Jugador: " + (jugador != null ? jugador.transform.position.ToString("F2") : "sin jugador"));

        if (!string.IsNullOrEmpty(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single);
        return sb.ToString();
    }

    private static string Ruta(Transform t)
    {
        List<string> partes = new List<string>();
        Transform actual = t;
        while (actual != null)
        {
            partes.Insert(0, actual.name);
            actual = actual.parent;
        }
        return string.Join("/", partes.ToArray());
    }
}
