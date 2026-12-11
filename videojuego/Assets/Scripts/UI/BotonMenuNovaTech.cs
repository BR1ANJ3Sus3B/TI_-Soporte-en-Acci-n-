using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Estados visuales del botón nativo uGUI; conserva navegación, ratón y tacto.</summary>
[RequireComponent(typeof(GraficoMenuNovaTech))]
internal sealed class BotonMenuNovaTech : Button
{
    private GraficoMenuNovaTech marco;
    private RawImage glifo;
    private Color acento, inactivo;
    private Func<string> descripcion;
    private Action<BotonMenuNovaTech, string> tooltip;
    private Color objetivo;
    private float escala = 1f, destinoEscala = 1f, brillo, destinoBrillo;
    private Color origen;
    private float origenEscala, origenBrillo, reloj;
    private bool pulso, tieneCursor, enfocado;

    internal void Preparar(RawImage icono, Color color, Color deshabilitado, bool esPrincipal,
        Func<string> ayuda, Action<BotonMenuNovaTech, string> mostrarAyuda)
    {
        marco = GetComponent<GraficoMenuNovaTech>();
        targetGraphic = marco;
        transition = Transition.None;
        glifo = icono;
        acento = color;
        inactivo = deshabilitado;
        pulso = esPrincipal;
        descripcion = ayuda;
        tooltip = mostrarAyuda;
        DoStateTransition(currentSelectionState, true);
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        if (marco == null) return;
        origen = marco.Acento;
        origenEscala = escala;
        origenBrillo = brillo;
        objetivo = state == SelectionState.Disabled ? inactivo : acento;
        destinoEscala = state == SelectionState.Highlighted ? 1.045f : state == SelectionState.Pressed ? .972f :
            state == SelectionState.Selected ? 1.026f : 1f;
        destinoBrillo = state == SelectionState.Highlighted ? .92f : state == SelectionState.Pressed ? .17f :
            state == SelectionState.Selected ? .78f : state == SelectionState.Disabled ? 0f : pulso ? .58f : .35f;
        reloj = instant ? .19f : 0f;
        if (instant) Aplicar(1f);
        if (state == SelectionState.Disabled) tooltip?.Invoke(this, null);
    }

    private void Update()
    {
        if (marco == null || (reloj >= .19f && !pulso)) return;
        reloj = Mathf.Min(.19f, reloj + Time.unscaledDeltaTime);
        float t = Mathf.SmoothStep(0f, 1f, reloj / .19f);
        Aplicar(t);
    }

    private void Aplicar(float t)
    {
        escala = Mathf.Lerp(origenEscala, destinoEscala, t);
        brillo = Mathf.Lerp(origenBrillo, destinoBrillo, t);
        transform.localScale = Vector3.one * escala;
        marco.Acento = Color.Lerp(origen, objetivo, t);
        marco.Luz = brillo + (pulso && IsInteractable() ? .07f * Mathf.Sin(Time.unscaledTime * 2f) : 0f);
        marco.SetVerticesDirty();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        base.OnPointerDown(eventData);
        if (eventData.button == PointerEventData.InputButton.Left && IsInteractable()) AudioManager.Interaccion();
    }

    public override void OnSubmit(BaseEventData eventData)
    {
        if (IsInteractable()) AudioManager.Interaccion();
        base.OnSubmit(eventData);
    }

    public override void OnPointerEnter(PointerEventData eventData) { base.OnPointerEnter(eventData); tieneCursor = true; RefrescarTooltip(); }
    public override void OnPointerExit(PointerEventData eventData) { base.OnPointerExit(eventData); tieneCursor = false; RefrescarTooltip(); }
    public override void OnSelect(BaseEventData eventData) { base.OnSelect(eventData); enfocado = true; RefrescarTooltip(); }
    public override void OnDeselect(BaseEventData eventData) { base.OnDeselect(eventData); enfocado = false; RefrescarTooltip(); }

    protected override void OnDisable()
    {
        tieneCursor = enfocado = false;
        tooltip?.Invoke(this, null);
        base.OnDisable();
    }

    internal void RefrescarTooltip() => tooltip?.Invoke(this, IsInteractable() && (tieneCursor || enfocado) ? descripcion?.Invoke() : null);
}
