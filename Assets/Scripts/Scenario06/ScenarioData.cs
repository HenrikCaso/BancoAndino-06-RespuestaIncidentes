using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Scenario06Data", menuName = "Banco Andino/Escenario 06")]
public sealed class ScenarioData : ScriptableObject
{
    public int scenarioNumber = 6;
    public string bankName = "BANCO ANDINO";
    public string scenarioTitle = "Respuesta a incidentes";
    public IncidentDayData[] days = Array.Empty<IncidentDayData>();

    public IncidentDayData FindDay(string id)
    {
        if (days == null)
            return null;

        for (var i = 0; i < days.Length; i++)
        {
            if (days[i] != null && string.Equals(days[i].id, id, StringComparison.OrdinalIgnoreCase))
                return days[i];
        }

        return null;
    }
}

[Serializable]
public sealed class IncidentDayData
{
    public string id;
    public string dayLabel;
    public string timestamp;
    public string headline;
    [TextArea(2, 5)] public string narrative;
    [TextArea(2, 4)] public string technicalAnalysis;
    [TextArea(2, 3)] public string responseGuidance;
    public string evidenceLabel;
    public string[] actionChoices = Array.Empty<string>();
    [TextArea(2, 4)] public string[] actionConsequences = Array.Empty<string>();
    public string[] roleChoices = Array.Empty<string>();
    public int recommendedActionIndex;
    public int recommendedRoleIndex;
    public int elapsedMinutesFromFirstSignal;
    public bool elapsedTimeApproximate;
}
