using UnityEngine;

public sealed class DefenseControl : MonoBehaviour
{
    public bool TryFreezeFundsOnFriday(IncidentDayData day, ActionPicker picker)
    {
        if (GameManager.I == null || GameManager.I.mode != SimMode.Defensa || day == null || picker == null)
            return false;

        if (day.id != "viernes" || !picker.IsCorrect(day))
            return false;

        GameManager.I.ApplyDefense("congelamiento_viernes");
        return true;
    }
}
