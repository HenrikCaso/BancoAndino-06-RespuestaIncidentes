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
        if (mode == nextMode)
            return;

        mode = nextMode;
        appliedDefenses.Clear();
        CurrentDay = null;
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

    public void RemoveDefense(string id)
    {
        if (!string.IsNullOrWhiteSpace(id) && appliedDefenses.Remove(id))
            StateChanged?.Invoke();
    }

    public void ClearDefenseProgressFrom(ScenarioData scenario, int startIndex)
    {
        if (scenario == null || scenario.days == null)
            return;

        var changed = false;
        for (var i = Mathf.Clamp(startIndex, 0, scenario.days.Length); i < scenario.days.Length; i++)
        {
            var day = scenario.days[i];
            if (day != null)
                changed |= appliedDefenses.Remove("respuesta_" + day.id);
        }

        if (changed)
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
            return "ATAQUE 2016 · Cronología histórica fija. Cuatro pagos por US$81,01 millones llegaron a Filipinas; la pérdida aún no recuperada se estima en US$66,4 millones. Tus elecciones no alteran esos hechos.";
        }

        var friday = data != null ? data.FindDay("viernes") : null;
        var fridayStopped = choices != null && friday != null && choices.IsCorrect(friday);
        var tuesday = data != null ? data.FindDay("martes") : null;
        var tuesdayCorrect = choices != null && tuesday != null && choices.IsCorrect(tuesday);
        var allStepsCorrect = choices != null && choices.IsCompleteAndCorrect(data);

        if (fridayStopped)
        {
            if (allStepsCorrect)
                return "PLAN COMPLETO · Controles registrados para los cuatro hitos; confirma el bloqueo con el banco receptor.";

            return "PLAN DE CONTENCIÓN TEMPRANA REGISTRADO · La respuesta es iniciar stop/recall y verificar pagos; la retención depende del acuse del banco receptor.";
        }

        if (tuesdayCorrect)
            return "PLAN DE ESCALAMIENTO TARDÍO REGISTRADO · La lectura de las 09:11 no confirma bloqueo; el expediente reporta un retiro de US$58 millones a las 10:24.";

        return "PLAN INCOMPLETO · No consta una contención temprana ni una verificación efectiva del bloqueo. Revisa el plan y confirma cada control por canal oficial.";
    }

    public string BuildOutcomeDetails(ActionPicker choices)
    {
        var friday = data != null ? data.FindDay("viernes") : null;
        var tuesday = data != null ? data.FindDay("martes") : null;
        var fridayContained = choices != null && friday != null && choices.IsCorrect(friday);
        var tuesdayPlanSaved = choices != null && tuesday != null && choices.IsCorrect(tuesday);
        var allStepsCorrect = choices != null && choices.IsCompleteAndCorrect(data);

        const string historicalReference = "REFERENCIA HISTÓRICA · Bangladesh Bank informa que cuatro instrucciones por US$81,01 millones se acreditaron en Filipinas el 5 de febrero; la hora exacta respecto a la alerta de las 08:45 no está indicada. La orden dirigida a Sri Lanka por US$20 millones fue recuperada. El retiro de US$58 millones a las 10:24 del martes aparece en el expediente del curso.";
        const string financialLimit = "LÍMITE · Esta simulación no recibe confirmaciones de bancos reales y no calcula cuánto dinero habría sido recuperado en una respuesta alternativa. No afirma que los fondos ya acreditados se congelaron el viernes ni que el resultado sea US$0.";

        if (mode == SimMode.Ataque)
            return "ANÁLISIS DEL ATAQUE HISTÓRICO · Las decisiones de esta pantalla se comparan con la respuesta recomendada, pero no ejecutan controles ni cambian el resultado de 2016.\n\n" + historicalReference + "\n\n" +
                   "CORTE ACTUAL · En sus cuentas auditadas al 30 de junio de 2026, Bangladesh Bank informa US$14,60 millones recuperados desde Filipinas y aproximadamente US$66,40 millones pendientes.";

        var defenseSummary = allStepsCorrect
            ? "DEFENSA CONTRAFACTUAL · Las cuatro acciones recomendadas y responsables quedaron registradas en el plan interno. Se propone contener y preservar evidencia; stop/recall y bloqueo efectivo requieren acuse de los bancos receptores."
            : fridayContained
                ? "DEFENSA CONTRAFACTUAL · Se registró la respuesta recomendada para la primera señal. Completa los pasos posteriores; el plan no confirma que el receptor haya retenido fondos."
                : tuesdayPlanSaved
                    ? "DEFENSA CONTRAFACTUAL · No se registró contención temprana. La respuesta recomendada es verificar el bloqueo tras la lectura de las 09:11; el expediente deja 73 minutos hasta el retiro reportado de las 10:24, sin confirmar que el banco ejecutara el bloqueo."
                    : "DEFENSA CONTRAFACTUAL INCOMPLETA · Falta registrar la contención del viernes y/o confirmar el bloqueo efectivo del martes.";

        const string currentRecovery = "CORTE ACTUAL · En sus cuentas auditadas al 30 de junio de 2026, Bangladesh Bank informa US$14,60 millones recuperados desde Filipinas y aproximadamente US$66,40 millones pendientes.";
        return defenseSummary + "\n\n" + historicalReference + "\n\n" + currentRecovery + "\n\n" + financialLimit;
    }
}
