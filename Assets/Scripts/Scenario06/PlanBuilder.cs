using System.Text;
using UnityEngine;

public sealed class PlanBuilder : MonoBehaviour
{
    public ActionPicker actionPicker;

    public string BuildSummary(ScenarioData data)
    {
        if (data == null || data.days == null || actionPicker == null)
            return "No se pudo generar el plan.";

        var builder = new StringBuilder("PLAN DE RESPUESTA\n");
        for (var i = 0; i < data.days.Length; i++)
        {
            var day = data.days[i];
            var choice = actionPicker.GetChoice(day.id);
            if (choice == null)
            {
                builder.Append("• ").Append(day.dayLabel).Append(": pendiente\n");
                continue;
            }

            var action = choice.actionIndex >= 0 && choice.actionIndex < day.actionChoices.Length
                ? day.actionChoices[choice.actionIndex]
                : "acción no disponible";
            var role = choice.roleIndex >= 0 && choice.roleIndex < day.roleChoices.Length
                ? day.roleChoices[choice.roleIndex]
                : "responsable no asignado";
            builder.Append(actionPicker.IsCorrect(day) ? "✓ " : "• ")
                .Append(day.dayLabel).Append(": ").Append(action)
                .Append(" — ").Append(role).Append('\n');
        }

        return builder.ToString().TrimEnd();
    }
}
