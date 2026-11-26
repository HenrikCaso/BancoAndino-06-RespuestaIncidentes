using UnityEngine;

public sealed class DefenseControl : MonoBehaviour
{
    public bool TryApplyRecommendedResponse(IncidentDayData day, ActionPicker picker)
    {
        if (GameManager.I == null || GameManager.I.mode != SimMode.Defensa || day == null || picker == null)
            return false;

        if (!picker.IsCorrect(day))
            return false;

        GameManager.I.ApplyDefense("respuesta_" + day.id);
        return true;
    }
}
