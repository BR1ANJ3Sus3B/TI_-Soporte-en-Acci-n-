using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Un objeto identificable de la escena. El alcance es independiente de la física del mobiliario.</summary>
public sealed class RecoleccionNovaTech : InteractableBase
{
    private DefinicionMaletin item;
    private string clave;
    private Transform marca;
    private float fase;
    public override bool PuedeInteractuar => base.PuedeInteractuar && item != null;
    public override string TextoInteraccion => item != null ? "Recoger " + item.nombre : base.TextoInteraccion;

    public override void Interactuar()
    {
        if (!PuedeInteractuar || InventoryService.Instancia?.Recoger(item, clave) != true) return;
        gameObject.SetActive(false);
    }

    private void Update()
    {
        if (marca != null) marca.localPosition = new Vector3(0, .45f + Mathf.Sin(Time.unscaledTime * 2.7f + fase) * .065f, 0);
    }

    public static void Poblar(Scene escena)
    {
        int nivel = -1;
        for (int i = 0; i < CampanaNovaTech.Total; i++) if (CampanaNovaTech.Escena(i) == escena.name) { nivel = i; break; }
        if (nivel < 0) return;
        Tilemap suelo = null, solidos = null;
        foreach (var raiz in escena.GetRootGameObjects())
        {
            if (raiz.name == "Objetos de soporte") return;
            foreach (var mapa in raiz.GetComponentsInChildren<Tilemap>())
            {
                if (mapa.name == "Tilemap_Floor") suelo = mapa;
                else if (mapa.name == "Tilemap_Solidos") solidos = mapa;
            }
        }
        if (suelo == null || solidos == null) return;
        var raizObjetos = new GameObject("Objetos de soporte");
        SceneManager.MoveGameObjectToScene(raizObjetos, escena);
        var ocupadas = new HashSet<Vector3Int>();
        Physics2D.SyncTransforms();
        void EnSala(string id, int x, int y, int num = 1)
        {
            string clave = $"{escena.name}/{id}/{num}";
            var def = CatalogoMaletin.Buscar(id);
            if (def == null || InventoryService.Instancia.YaRecogido(clave)) return;
            var ancla = new Vector3Int(x, y, 0);
            Vector3Int elegida = ancla;
            bool libre = false;
            for (int radio = 0; radio <= 2 && !libre; radio++)
                for (int dy = -radio; dy <= radio && !libre; dy++)
                    for (int dx = -radio; dx <= radio && !libre; dx++)
                    {
                        var c = ancla + new Vector3Int(dx, dy, 0);
                        var centro = suelo.GetCellCenterWorld(c);
                        if (ocupadas.Contains(c) || !suelo.HasTile(c) || solidos.HasTile(solidos.WorldToCell(centro)) ||
                            Physics2D.OverlapCircle(centro, .28f) != null) continue;
                        var vecino = InteractableBase.MasCercano(centro, .8f);
                        if (vecino != null && Vector2.Distance(vecino.PuntoInteraccion, centro) < .95f) continue;
                        elegida = c;
                        libre = true;
                    }
            if (!libre) return;
            ocupadas.Add(elegida);
            var go = new GameObject(def.nombre);
            go.transform.SetParent(raizObjetos.transform, false);
            go.transform.position = suelo.GetCellCenterWorld(elegida);
            var objeto = go.AddComponent<RecoleccionNovaTech>();
            objeto.item = def;
            objeto.clave = clave;
            objeto.radioInteraccion = 1.35f;
            objeto.fase = elegida.x + elegida.y;
            var marca = new GameObject("Indicador de recolección");
            marca.transform.SetParent(go.transform, false);
            objeto.marca = marca.transform;
            var dibujante = marca.AddComponent<SpriteRenderer>();
            dibujante.sprite = def.icono != null ? def.icono : IconoRespaldo();
            dibujante.sortingOrder = 8;
            dibujante.color = new Color(1, 1, 1, .90f);
            float baseSprite = Mathf.Max(dibujante.sprite.bounds.size.x, dibujante.sprite.bounds.size.y);
            marca.transform.localScale = Vector3.one * (.36f / baseSprite);
        }
        switch (nivel)
        {
            case 0:
                EnSala("usb", -18, 12); EnSala("documento", -17, 3); EnSala("reporte_incidente", 17, 3);
                EnSala("ethernet", 5, -5); EnSala("kit_limpieza", 6, 12); EnSala("laptop", 7, -5);
                break;
            case 1:
                EnSala("destornillador", -8, 12); EnSala("multimetro", -5, 14); EnSala("ram_ddr4", -5, 11);
                EnSala("ram_ddr4", -8, 14, 2); EnSala("hdd_sata", -20, 12); EnSala("ssd_sata", -16, 13);
                EnSala("ventilador", -20, 14); EnSala("tarjeta_madre", -16, 11);
                EnSala("procesador", -15, 13); EnSala("pasta_termica", -5, 12); EnSala("kit_reparacion", -8, 11);
                break;
            case 2:
                EnSala("probador_cables", 17, 11); EnSala("ethernet", 17, 14);
                EnSala("rj45", 20, 14); EnSala("router", 17, 13); EnSala("switch_reserva", 20, 12);
                EnSala("adaptador_red", 7, 13);
                break;
            case 3:
                EnSala("tarjeta_acceso", 17, 12); EnSala("registro_servidor", 16, 14);
                EnSala("evidencia_adicional", 19, 14);
                break;
        }
    }

    private static Sprite respaldo;
    private static Sprite IconoRespaldo()
    {
        if (respaldo != null) return respaldo;
        var tex = new Texture2D(12, 12, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        var pixeles = new Color32[144];
        for (int y = 1; y < 11; y++)
            for (int x = 1; x < 11; x++)
                if (Mathf.Abs(x - 5.5f) + Mathf.Abs(y - 5.5f) < 6f)
                    pixeles[y * 12 + x] = y > 5 ? new Color32(122, 237, 255, 245) : new Color32(31, 144, 189, 240);
        tex.SetPixels32(pixeles);
        tex.Apply(false, true);
        respaldo = Sprite.Create(tex, new Rect(0, 0, 12, 12), new Vector2(.5f, .5f), 12);
        return respaldo;
    }
}
