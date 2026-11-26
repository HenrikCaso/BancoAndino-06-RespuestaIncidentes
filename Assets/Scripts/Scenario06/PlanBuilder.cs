using System.Text;
using UnityEngine;

public sealed class PlanBuilder : MonoBehaviour
{
    public ActionPicker actionPicker;

    public string BuildSummary(ScenarioData data, SimMode mode)
    {
        if (data == null || data.days == null || actionPicker == null)
            return "No se pudo generar el plan.";

        var builder = new StringBuilder(mode == SimMode.Ataque
            ? "ANÁLISIS DEL ATAQUE · ELECCIONES EVALUADAS, NO APLICADAS\n"
            : "PLAN CONTRAFACTUAL DE DEFENSA · CONTROLES REGISTRADOS\n");
        for (var i = 0; i < data.days.Length; i++)
        {
            var day = data.days[i];
            if (day == null)
                continue;

            var actions = day.actionChoices ?? System.Array.Empty<string>();
            var roles = day.roleChoices ?? System.Array.Empty<string>();

            var choice = actionPicker.GetChoice(day.id);
            if (choice == null)
            {
                builder.Append("• ").Append(day.dayLabel).Append(": pendiente\n");
                continue;
            }

            var action = choice.actionIndex >= 0 && choice.actionIndex < actions.Length
                ? actions[choice.actionIndex]
                : "acción no disponible";
            var role = choice.roleIndex >= 0 && choice.roleIndex < roles.Length
                ? roles[choice.roleIndex]
                : "responsable no asignado";
            var rowPrefix = mode == SimMode.Ataque
                ? (actionPicker.IsCorrect(day) ? "[RECOMENDADA] " : "[ANÁLISIS] ")
                : (actionPicker.IsCorrect(day) ? "✓ " : "• ");
            builder.Append(rowPrefix)
                .Append(day.dayLabel).Append(": ").Append(action)
                .Append(" — ").Append(role).Append('\n');
        }

        return builder.ToString().TrimEnd();
    }
}
