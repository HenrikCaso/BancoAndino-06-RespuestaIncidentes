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
        return choices != null
            ? choices.Find(choice => choice != null && string.Equals(choice.dayId, dayId, StringComparison.OrdinalIgnoreCase))
            : null;
    }

    public void SaveChoice(string dayId, int actionIndex, int roleIndex)
    {
        if (string.IsNullOrWhiteSpace(dayId) || actionIndex < 0 || roleIndex < 0)
            return;

        if (choices == null)
            choices = new List<IncidentChoice>();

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

    public void ClearChoices()
    {
        if (choices == null || choices.Count == 0)
            return;

        choices.Clear();
        ChoiceChanged?.Invoke();
    }

    public void ClearChoicesFrom(ScenarioData data, int startIndex)
    {
        if (choices == null || data == null || data.days == null)
            return;

        var changed = false;
        for (var i = Mathf.Clamp(startIndex, 0, data.days.Length); i < data.days.Length; i++)
        {
            var day = data.days[i];
            if (day == null)
                continue;

            changed |= choices.RemoveAll(choice => choice != null &&
                string.Equals(choice.dayId, day.id, StringComparison.OrdinalIgnoreCase)) > 0;
        }

        if (changed)
            ChoiceChanged?.Invoke();
    }

    public bool IsCorrect(IncidentDayData day)
    {
        if (day == null)
            return false;

        if (day.actionChoices == null || day.roleChoices == null ||
            day.recommendedActionIndex < 0 || day.recommendedActionIndex >= day.actionChoices.Length ||
            day.recommendedRoleIndex < 0 || day.recommendedRoleIndex >= day.roleChoices.Length)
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

        var foundDay = false;
        for (var i = 0; i < data.days.Length; i++)
        {
            var day = data.days[i];
            if (day == null)
                continue;

            foundDay = true;
            if (!IsCorrect(day))
                return false;
        }

        return foundDay;
    }

    public int GetCorrectPrefixLength(ScenarioData data)
    {
        if (data == null || data.days == null)
            return 0;

        var count = 0;
        for (var i = 0; i < data.days.Length; i++)
        {
            var day = data.days[i];
            if (day == null)
                continue;
            if (!IsCorrect(day))
                return count;
            count++;
        }

        return count;
    }

    public int SavedCount
    {
        get { return choices != null ? choices.Count : 0; }
    }
}
