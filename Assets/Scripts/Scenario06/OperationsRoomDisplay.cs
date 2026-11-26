using UnityEngine;

/// <summary>Projects the selected incident and response mode onto the room's command wall.</summary>
public sealed class OperationsRoomDisplay : MonoBehaviour
{
    public GameManager gameManager;
    public ActionPicker actionPicker;
    public Renderer[] stationScreens = new Renderer[4];
    public TextMesh[] stationTextDisplays = new TextMesh[4];
    public Renderer[] stationIndicators = new Renderer[4];
    public Renderer modeBeacon;
    public TextMesh wallDisplay;
    public Color[] eventColors =
    {
        new Color(1f, 0.27f, 0.20f),
        new Color(1f, 0.68f, 0.16f),
        new Color(0.22f, 0.62f, 1f),
        new Color(1f, 0.27f, 0.20f)
    };

    static readonly Color Idle = new Color(0.045f, 0.075f, 0.085f);
    static readonly Color DefenseGreen = new Color(0.16f, 0.92f, 0.48f);

    void Start()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager == null)
            return;

        if (actionPicker == null)
            actionPicker = FindFirstObjectByType<ActionPicker>();
        gameManager.DaySelected += OnDaySelected;
        gameManager.StateChanged += RefreshDisplay;
        if (actionPicker != null)
            actionPicker.ChoiceChanged += RefreshDisplay;
        RefreshDisplay();
    }

    void OnDestroy()
    {
        if (gameManager == null)
            return;
        gameManager.DaySelected -= OnDaySelected;
        gameManager.StateChanged -= RefreshDisplay;
        if (actionPicker != null)
            actionPicker.ChoiceChanged -= RefreshDisplay;
    }

    void OnDaySelected(IncidentDayData _)
    {
        RefreshDisplay();
    }

    void RefreshDisplay()
    {
        if (gameManager == null)
            return;

        var day = gameManager.CurrentDay;
        var selectedIndex = 0;
        if (day != null && gameManager.data != null && gameManager.data.days != null)
        {
            for (var i = 0; i < gameManager.data.days.Length; i++)
            {
                if (gameManager.data.days[i] != null && gameManager.data.days[i].id == day.id)
                {
                    selectedIndex = i;
                    break;
                }
            }
        }

        for (var i = 0; i < stationScreens.Length; i++)
        {
            var stationDay = gameManager.data != null && gameManager.data.days != null && i < gameManager.data.days.Length
                ? gameManager.data.days[i]
                : null;
            var completedCorrectly = stationDay != null && actionPicker != null && actionPicker.IsCorrect(stationDay);
            var stationColor = completedCorrectly && gameManager.mode == SimMode.Defensa
                ? DefenseGreen
                : eventColors[i % eventColors.Length];
            var renderer = stationScreens[i];
            if (renderer != null)
                SetScreenEmission(renderer, completedCorrectly && gameManager.mode == SimMode.Defensa
                    ? stationColor
                    : (i == selectedIndex ? stationColor : Idle),
                    completedCorrectly && gameManager.mode == SimMode.Defensa ? 0.28f : (i == selectedIndex ? 0.12f : 0.012f));

            if (stationTextDisplays != null && i < stationTextDisplays.Length && stationTextDisplays[i] != null)
            {
                stationTextDisplays[i].color = completedCorrectly && gameManager.mode == SimMode.Defensa
                    ? DefenseGreen
                    : (i == selectedIndex
                    ? Color.Lerp(stationColor, Color.white, 0.20f)
                    : new Color(0.36f, 0.50f, 0.56f, 1f));
                stationTextDisplays[i].fontStyle = i == selectedIndex || completedCorrectly ? FontStyle.Bold : FontStyle.Normal;
            }

            if (stationIndicators != null && i < stationIndicators.Length && stationIndicators[i] != null)
                SetEmission(stationIndicators[i], completedCorrectly ? DefenseGreen : eventColors[i % eventColors.Length],
                    completedCorrectly ? 0.85f : 0.20f);
        }

        if (modeBeacon != null)
        {
            var modeColor = gameManager.mode == SimMode.Defensa ? DefenseGreen : eventColors[selectedIndex % eventColors.Length];
            SetEmission(modeBeacon, modeColor, 0.65f);
        }

        if (wallDisplay != null)
        {
            var modeLabel = gameManager.mode == SimMode.Defensa ? "CON DEFENSA · CONTROLES ACTIVOS" : "ATAQUE 2016 · RESPUESTA TARDÍA";
            var headline = day != null ? day.headline : "Selecciona una señal";
            var timestamp = day != null ? day.dayLabel + " · " + day.timestamp : "ESCENARIO 06";
            // The bank identity and SOC title are fixed above the display; keep the live panel to three readable lines.
            wallDisplay.text = timestamp + "\n" + headline.ToUpperInvariant() + "\n" + modeLabel;
            // Headlines vary by incident. Scale the whole live label to its longest line so no case spills
            // over the central screen's frame when a longer event is selected.
            var longestLine = 0;
            var lineLength = 0;
            for (var i = 0; i < wallDisplay.text.Length; i++)
            {
                if (wallDisplay.text[i] == '\n')
                {
                    if (lineLength > longestLine) longestLine = lineLength;
                    lineLength = 0;
                }
                else
                {
                    lineLength++;
                }
            }
            if (lineLength > longestLine) longestLine = lineLength;
            wallDisplay.characterSize = 0.052f * Mathf.Clamp(36f / Mathf.Max(1, longestLine), 0.62f, 1f);
            wallDisplay.color = gameManager.mode == SimMode.Defensa ? DefenseGreen : new Color(1f, 0.72f, 0.56f);
        }
    }

    static void SetEmission(Renderer renderer, Color color, float intensity)
    {
        var material = renderer.material;
        material.color = color;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * intensity);
    }

    static void SetScreenEmission(Renderer renderer, Color alertColor, float intensity)
    {
        var material = renderer.material;
        material.color = new Color(0.025f, 0.045f, 0.052f, 1f);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", alertColor * intensity);
    }
}
