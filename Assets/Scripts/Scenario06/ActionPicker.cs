using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class IncidentChoice
{
    public string dayId;
    public int actionIndex;
    public int roleIndex;
}

public sealed class ActionPicker : MonoBehaviour
{
    [SerializeField] List<IncidentChoice> choices = new List<IncidentChoice>();

    public event Action ChoiceChanged;

    public IncidentChoice GetChoice(string dayId)
    {
        return choices.Find(choice => string.Equals(choice.dayId, dayId, StringComparison.OrdinalIgnoreCase));
    }

    public void SaveChoice(string dayId, int actionIndex, int roleIndex)
    {
        if (string.IsNullOrWhiteSpace(dayId))
            return;

        var choice = GetChoice(dayId);
        if (choice == null)
        {
            choice = new IncidentChoice { dayId = dayId };
            choices.Add(choice);
        }

        choice.actionIndex = actionIndex;
        choice.roleIndex = roleIndex;
        ChoiceChanged?.Invoke();
    }

    public bool IsCorrect(IncidentDayData day)
    {
        if (day == null)
            return false;

        var choice = GetChoice(day.id);
        return choice != null &&
               choice.actionIndex == day.recommendedActionIndex &&
               choice.roleIndex == day.recommendedRoleIndex;
    }

    public bool IsCompleteAndCorrect(ScenarioData data)
    {
        if (data == null || data.days == null || data.days.Length == 0)
            return false;

        for (var i = 0; i < data.days.Length; i++)
        {
            if (!IsCorrect(data.days[i]))
                return false;
        }

        return true;
    }

    public int SavedCount
    {
        get { return choices.Count; }
    }
}
