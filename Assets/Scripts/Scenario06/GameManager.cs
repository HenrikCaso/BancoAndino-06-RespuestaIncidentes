using System;
using System.Collections.Generic;
using UnityEngine;

public enum SimMode
{
    Ataque,
    Defensa
}

public sealed class GameManager : MonoBehaviour
{
    public static GameManager I { get; private set; }

    public ScenarioData data;
    public SimMode mode = SimMode.Ataque;

    readonly HashSet<string> registeredEvidence = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    readonly HashSet<string> appliedDefenses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public IncidentDayData CurrentDay { get; private set; }
    public event Action<IncidentDayData> DaySelected;
    public event Action StateChanged;

    public int EvidenceCount => registeredEvidence.Count;
    public int EvidenceTotal => data != null && data.days != null ? data.days.Length : 0;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
    }

    void OnDestroy()
    {
        if (I == this)
            I = null;
    }

    public void SetMode(SimMode nextMode)
    {
        mode = nextMode;
        StateChanged?.Invoke();
    }

    public void SelectDay(string id)
    {
        if (data == null)
            return;

        var day = data.FindDay(id);
        if (day == null)
            return;

        CurrentDay = day;
        DaySelected?.Invoke(day);
        StateChanged?.Invoke();
    }

    public void RegisterEvidence(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return;

        if (registeredEvidence.Add(id))
            StateChanged?.Invoke();
    }

    public void ApplyDefense(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return;

        if (appliedDefenses.Add(id))
            StateChanged?.Invoke();
    }

    public bool HasDefense(string id)
    {
        return !string.IsNullOrWhiteSpace(id) && appliedDefenses.Contains(id);
    }

    public string EndScenario(ActionPicker choices)
    {
        if (mode == SimMode.Ataque)
        {
            return "ATAQUE 2016 · La alerta se atendió tarde. Se pagaron US$101 millones y US$66 millones quedaron perdidos.";
        }

        var friday = data != null ? data.FindDay("viernes") : null;
        var fridayStopped = choices != null && friday != null && choices.IsCorrect(friday);
        var allStepsCorrect = choices != null && choices.IsCompleteAndCorrect(data);

        if (fridayStopped)
        {
            ApplyDefense("congelamiento_viernes");
            return allStepsCorrect
                ? "DEFENSA · Plan completo. Los fondos se congelan el viernes antes de salir: US$0 perdidos."
                : "DEFENSA · El bloqueo del viernes detiene la salida de fondos: US$0 perdidos. Completa las otras tarjetas para cerrar el plan.";
        }

        return "DEFENSA INCOMPLETA · No se activó el bloqueo el viernes. La orden llegó el martes a las 9:11 a. m.; el resultado histórico fue US$66 millones perdidos.";
    }
}
