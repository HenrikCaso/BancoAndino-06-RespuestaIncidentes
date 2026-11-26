using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class IncidentAppUI : MonoBehaviour
{
    public static IncidentAppUI SpatialInstance { get; private set; }
    public static bool SpatialConsoleIsOpen => SpatialInstance != null && SpatialInstance.spatialConsoleOpen;

    public GameManager gameManager;
    public ActionPicker actionPicker;
    public PlanBuilder planBuilder;
    public DefenseControl defenseControl;
    public bool spatialMode3D;

    Text dayLabel;
    Text headlineLabel;
    Text narrativeLabel;
    Text technicalAnalysisLabel;
    Text guidanceLabel;
    Text timerLabel;
    Text progressLabel;
    Text statusLabel;
    Text planLabel;
    Text evidenceLabel;
    Text hudContextLabel;
    Text hudStatusLabel;
    Text hudInteractionLabel;
    Image aimReticle;
    Button attackButton;
    Button defenseButton;
    Button replayButton;
    Button listenStepButton;
    Button soundToggleButton;
    Button saveDecisionButton;
    Button openConsoleButton;
    ScrollRect planScroll;
    GameObject spatialConsoleRoot;
    GameObject spatialControlsRoot;
    OperationsRoomVirtualJoystick virtualJoystick;
    readonly Button[] timelineButtons = new Button[4];
    readonly Button[] actionButtons = new Button[3];
    readonly Button[] roleButtons = new Button[4];
    int selectedAction = -1;
    int selectedRole = -1;
    Coroutine replayRoutine;
    Coroutine announcementRoutine;
    bool spatialConsoleOpen;
    bool soundEnabled = true;
    string lastAnnouncedDayId;
    AudioSource announcementSource;
    AudioClip alarmClip;
    readonly AudioClip[] guidanceClips = new AudioClip[4];
    readonly AudioClip[,] consequenceClips = new AudioClip[4, 3];
    int focusedWorkstationIndex = -1;
    string pendingInteractionPrompt;
    static Sprite controllerButtonSprite;

    static readonly Color Dark = new Color(0.035f, 0.055f, 0.075f, 0.98f);
    static readonly Color Green = new Color(0.18f, 0.72f, 0.54f, 1f);
    static readonly Color Pale = new Color(0.84f, 0.90f, 0.94f, 1f);
    static readonly Color Red = new Color(0.79f, 0.25f, 0.23f, 1f);
    static readonly Color Blue = new Color(0.22f, 0.55f, 0.83f, 1f);

    void Start()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
        if (actionPicker == null)
            actionPicker = FindFirstObjectByType<ActionPicker>();
        if (planBuilder == null)
            planBuilder = FindFirstObjectByType<PlanBuilder>();
        if (defenseControl == null)
            defenseControl = FindFirstObjectByType<DefenseControl>();

        if (gameManager == null || gameManager.data == null || gameManager.data.days == null || gameManager.data.days.Length == 0)
        {
            Debug.LogError("Scenario 06 UI needs a GameManager with ScenarioData.");
            return;
        }

        EnsureEventSystem();
        InitializeAudio();
        if (spatialMode3D)
        {
            SpatialInstance = this;
            BuildSpatialInterface();
        }
        else
            BuildCanvas();
        gameManager.DaySelected += RenderDay;
        gameManager.StateChanged += UpdateMetrics;
        gameManager.SelectDay(gameManager.data.days[0].id);
        UpdateModeButtons();
        UpdateMetrics();
    }

    void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.DaySelected -= RenderDay;
            gameManager.StateChanged -= UpdateMetrics;
        }
        if (SpatialInstance == this)
            SpatialInstance = null;
        if (announcementRoutine != null)
            StopCoroutine(announcementRoutine);
        if (announcementSource != null)
            announcementSource.Stop();
    }

    void Update()
    {
        if (!spatialMode3D || gameManager == null || Keyboard.current == null)
            return;

        var keyboard = Keyboard.current;
        if (keyboard.escapeKey.wasPressedThisFrame)
            CloseSpatialConsole();
        if (keyboard.tabKey.wasPressedThisFrame)
            ToggleAttackDefense();
        if (spatialConsoleOpen)
        {
            if (keyboard.enterKey.wasPressedThisFrame)
                SaveDecision();
            if (keyboard.leftArrowKey.wasPressedThisFrame)
                SelectAdjacentDay(-1);
            if (keyboard.rightArrowKey.wasPressedThisFrame)
                SelectAdjacentDay(1);
        }
    }

    void EnsureEventSystem()
    {
        var eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var eventSystemObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem = eventSystemObject.GetComponent<EventSystem>();
        }

        var inputModule = eventSystem.GetComponent<InputSystemUIInputModule>();
        if (inputModule == null)
            inputModule = eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    void BuildCanvas()
    {
        var canvasObject = new GameObject("Scenario06_HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = MakeRect("Panel_Respuesta", canvas.transform);
        panel.anchorMin = new Vector2(0f, 0f);
        panel.anchorMax = new Vector2(0.55f, 1f);
        panel.offsetMin = new Vector2(16f, 16f);
        panel.offsetMax = new Vector2(-10f, -16f);
        panel.gameObject.AddComponent<Image>().color = Dark;
        var vertical = panel.gameObject.AddComponent<VerticalLayoutGroup>();
        vertical.padding = new RectOffset(18, 18, 12, 10);
        vertical.spacing = 4f;
        vertical.childAlignment = TextAnchor.UpperLeft;
        vertical.childControlWidth = true;
        vertical.childControlHeight = true;
        vertical.childForceExpandWidth = true;
        vertical.childForceExpandHeight = false;

        AddText(panel, "BANCO ANDINO  /  RESPUESTA A INCIDENTES", 31, Green, 38, FontStyle.Bold);
        AddText(panel, "ESCENARIO 06  ·  AR CON MARCADORES  ·  SIMULACIÓN FICTICIA", 15, Pale, 22, FontStyle.Normal);
        AddText(panel, "Apunta la cámara a una tarjeta para revisar la señal y armar la respuesta.", 13, Pale, 36, FontStyle.Normal);

        var experienceRow = MakeRow(panel, "CambiarExperiencia", 36, true);
        AddButton(experienceRow, "ABRIR CENTRO DE OPERACIONES 3D", 36, SwitchExperience, Blue, 13);

        var modeRow = MakeRow(panel, "Modos", 42, true);
        attackButton = AddButton(modeRow, "ATAQUE 2016", 42, () => SetMode(SimMode.Ataque), Red, 16);
        defenseButton = AddButton(modeRow, "CON DEFENSA", 42, () => SetMode(SimMode.Defensa), Green, 16);

        progressLabel = AddText(panel, "Marcadores: 0/4", 15, Blue, 24, FontStyle.Bold);
        var dayRow = MakeRow(panel, "Dias", 34, true);
        AddButton(dayRow, "VIE 05", 34, () => gameManager.SelectDay("viernes"), new Color(0.16f, 0.18f, 0.17f), 13);
        AddButton(dayRow, "SÁB 06", 34, () => gameManager.SelectDay("sabado"), new Color(0.16f, 0.18f, 0.17f), 13);
        AddButton(dayRow, "LUN 08", 34, () => gameManager.SelectDay("lunes"), new Color(0.16f, 0.18f, 0.17f), 13);
        AddButton(dayRow, "MAR 09", 34, () => gameManager.SelectDay("martes"), new Color(0.16f, 0.18f, 0.17f), 13);

        dayLabel = AddText(panel, "VIE 05 FEB · 08:45", 21, Blue, 26, FontStyle.Bold);
        headlineLabel = AddText(panel, "Escanea una tarjeta", 21, Color.white, 30, FontStyle.Bold);
        narrativeLabel = AddText(panel, "Apunta la cámara a uno de los cuatro marcadores impresos para revisar las señales y armar la respuesta del BANCO ANDINO.", 15, Pale, 68, FontStyle.Normal);
        AddText(panel, "ANÁLISIS TÉCNICO", 15, Green, 20, FontStyle.Bold);
        technicalAnalysisLabel = AddText(panel, "El análisis técnico de la señal aparecerá aquí.", 14, Pale, 64, FontStyle.Normal);
        guidanceLabel = null;
        timerLabel = AddText(panel, IncidentTimer.Format(0), 15, Green, 24, FontStyle.Bold);

        AddText(panel, "¿QUÉ ACCIÓN Y RESPONSABLE ASIGNAS?", 15, Green, 22, FontStyle.Bold);
        for (var i = 0; i < actionButtons.Length; i++)
        {
            var actionIndex = i;
            actionButtons[i] = AddButton(panel, "Acción " + (i + 1), 44, () => SelectAction(actionIndex), new Color(0.10f, 0.16f, 0.13f), 15);
        }

        AddText(panel, "RESPONSABLE DEL INCIDENTE", 14, Green, 20, FontStyle.Bold);
        var roleRowOne = MakeRow(panel, "Responsables_A", 37, true);
        roleButtons[0] = AddButton(roleRowOne, "SOC 24/7", 37, () => SelectRole(0), new Color(0.10f, 0.16f, 0.13f), 13);
        roleButtons[1] = AddButton(roleRowOne, "Líder de respuesta", 37, () => SelectRole(1), new Color(0.10f, 0.16f, 0.13f), 13);
        var roleRowTwo = MakeRow(panel, "Responsables_B", 37, true);
        roleButtons[2] = AddButton(roleRowTwo, "Operador SWIFT", 37, () => SelectRole(2), new Color(0.10f, 0.16f, 0.13f), 13);
        roleButtons[3] = AddButton(roleRowTwo, "Tesorería / Cumplimiento", 37, () => SelectRole(3), new Color(0.10f, 0.16f, 0.13f), 13);

        replayButton = AddButton(panel, "REPRODUCIR SECUENCIA DEL ATAQUE", 38, ReplayIncident, Red, 14);
        var commandRow = MakeRow(panel, "Acciones", 40, true);
        AddButton(commandRow, "GUARDAR PASO", 40, SaveDecision, Green, 14);
        AddButton(commandRow, "GENERAR PLAN", 40, GeneratePlan, Blue, 14);

        statusLabel = AddText(panel, "Escanea una tarjeta; al primer marcador se abre su evidencia.", 13, Pale, 28, FontStyle.Normal);
        planLabel = AddScrollableLayoutText(panel, "Plan_Resultado",
            "El plan aparecerá aquí. Desliza el panel para leer todos los pasos y resultados.", 13, Pale, 82f, out planScroll);

    }

    void BuildSpatialInterface()
    {
        var canvasObject = new GameObject("SOC_Interfaz_Exploracion", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        BuildExplorationHud(canvas.transform);
        BuildPlayStationControls(canvas.transform);
        BuildWorkstationConsole(canvas.transform);
        UpdateSpatialHud();
    }

    void BuildExplorationHud(Transform canvas)
    {
        MakeAnchoredPanel("HUD_Cabecera", canvas, new Vector2(0.02f, 0.925f), new Vector2(0.98f, 0.985f),
            new Color(0.025f, 0.045f, 0.06f, 0.82f));
        hudContextLabel = AddAnchoredText(canvas, "HUD_Identidad", "BANCO ANDINO  /  SOC · RESPUESTA A INCIDENTES",
            24, Pale, new Vector2(0.035f, 0.936f), new Vector2(0.48f, 0.977f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        hudStatusLabel = AddAnchoredText(canvas, "HUD_Estado", "INCIDENTE 01 / 04  ·  ATAQUE 2016",
            18, Green, new Vector2(0.49f, 0.936f), new Vector2(0.82f, 0.977f), TextAnchor.MiddleRight, FontStyle.Bold, false);
        AddAnchoredButton(canvas, "HUD_AbrirAR", "AR · MARCADORES", new Vector2(0.835f, 0.931f), new Vector2(0.97f, 0.979f),
            SwitchExperience, Blue, 16);

        MakeAnchoredPanel("HUD_Pista", canvas, new Vector2(0.32f, 0.115f), new Vector2(0.68f, 0.165f),
            new Color(0.025f, 0.045f, 0.06f, 0.72f));
        AddAnchoredText(canvas, "HUD_Controles", "JOYSTICK / WASD PARA MOVERTE · MIRA UN MONITOR Y PULSA △ / E",
            15, Pale, new Vector2(0.33f, 0.122f), new Vector2(0.67f, 0.158f), TextAnchor.MiddleCenter, FontStyle.Normal, false);

        var reticleRect = MakeRect("Reticula_Interactiva", canvas);
        reticleRect.anchorMin = new Vector2(0.5f, 0.5f);
        reticleRect.anchorMax = new Vector2(0.5f, 0.5f);
        reticleRect.sizeDelta = new Vector2(12f, 12f);
        aimReticle = reticleRect.gameObject.AddComponent<Image>();
        aimReticle.sprite = GetControllerButtonSprite();
        aimReticle.color = new Color(0.84f, 0.92f, 0.94f, 0.58f);
        aimReticle.raycastTarget = false;
        hudInteractionLabel = AddAnchoredText(canvas, "HUD_Interaccion", "", 18, Green,
            new Vector2(0.26f, 0.45f), new Vector2(0.74f, 0.49f), TextAnchor.MiddleCenter, FontStyle.Bold, false);
    }

    void BuildPlayStationControls(Transform canvas)
    {
        spatialControlsRoot = MakeRect("CONTROLES_TACTILES_GAMEPAD", canvas).gameObject;
        var controlsRect = spatialControlsRoot.GetComponent<RectTransform>();
        controlsRect.anchorMin = Vector2.zero;
        controlsRect.anchorMax = Vector2.one;
        controlsRect.offsetMin = Vector2.zero;
        controlsRect.offsetMax = Vector2.zero;

        var circleSprite = GetControllerButtonSprite();
        var stick = MakeAnchoredPanel("Joystick_Movimiento", spatialControlsRoot.transform,
            new Vector2(0.035f, 0.055f), new Vector2(0.185f, 0.315f), new Color(0.035f, 0.08f, 0.11f, 0.57f));
        var stickImage = stick.GetComponent<Image>();
        stickImage.sprite = circleSprite;
        stickImage.type = Image.Type.Simple;
        var handleRect = MakeRect("Joystick_Pulgar", stick.transform);
        handleRect.anchorMin = new Vector2(0.5f, 0.5f);
        handleRect.anchorMax = new Vector2(0.5f, 0.5f);
        handleRect.sizeDelta = new Vector2(92f, 92f);
        var handleImage = handleRect.gameObject.AddComponent<Image>();
        handleImage.sprite = circleSprite;
        handleImage.color = new Color(0.36f, 0.52f, 0.60f, 0.88f);
        handleImage.raycastTarget = false;
        virtualJoystick = stick.gameObject.AddComponent<OperationsRoomVirtualJoystick>();
        virtualJoystick.handle = handleRect;
        AddAnchoredText(spatialControlsRoot.transform, "Joystick_Etiqueta", "L  ·  MOVER",
            14, Pale, new Vector2(0.035f, 0.025f), new Vector2(0.185f, 0.055f), TextAnchor.MiddleCenter, FontStyle.Bold, false);

        AddAnchoredButton(spatialControlsRoot.transform, "Control_L1", "L1  ·  ANTERIOR",
            new Vector2(0.785f, 0.355f), new Vector2(0.875f, 0.405f), () => SelectAdjacentDay(-1),
            new Color(0.12f, 0.20f, 0.25f, 0.86f), 13);
        AddAnchoredButton(spatialControlsRoot.transform, "Control_R1", "R1  ·  SIGUIENTE",
            new Vector2(0.89f, 0.355f), new Vector2(0.985f, 0.405f), () => SelectAdjacentDay(1),
            new Color(0.12f, 0.20f, 0.25f, 0.86f), 13);

        AddControllerButton(spatialControlsRoot.transform, "Boton_Triangulo", "△\nABRIR",
            new Vector2(0.862f, 0.265f), new Vector2(0.93f, 0.345f), OpenSpatialConsole, new Color(0.18f, 0.61f, 0.43f, 0.86f), circleSprite);
        AddControllerButton(spatialControlsRoot.transform, "Boton_Cuadrado", "□\nMODO",
            new Vector2(0.79f, 0.18f), new Vector2(0.858f, 0.26f), ToggleAttackDefense, new Color(0.65f, 0.30f, 0.63f, 0.86f), circleSprite);
        AddControllerButton(spatialControlsRoot.transform, "Boton_Circulo", "○\nVOLVER",
            new Vector2(0.934f, 0.18f), new Vector2(0.998f, 0.26f), CloseSpatialConsole, new Color(0.76f, 0.29f, 0.30f, 0.86f), circleSprite);
        AddControllerButton(spatialControlsRoot.transform, "Boton_Cruz", "×\nGUARDAR",
            new Vector2(0.862f, 0.095f), new Vector2(0.93f, 0.175f), ConfirmOrOpenConsole, new Color(0.22f, 0.47f, 0.76f, 0.88f), circleSprite);
        openConsoleButton = AddAnchoredButton(spatialControlsRoot.transform, "Abrir_Terminal_SOC", "△  ABRIR TERMINAL SOC",
            new Vector2(0.395f, 0.035f), new Vector2(0.605f, 0.095f), OpenSpatialConsole, Blue, 17);
    }

    void BuildWorkstationConsole(Transform canvas)
    {
        var panel = MakeAnchoredPanel("Consola_Analista_SOC", canvas, Vector2.zero, Vector2.one,
            new Color(0.018f, 0.032f, 0.045f, 0.985f));
        spatialConsoleRoot = panel.gameObject;
        MakeAnchoredPanel("Consola_BarraSuperior", panel.transform, new Vector2(0.018f, 0.92f), new Vector2(0.982f, 0.99f),
            new Color(0.07f, 0.105f, 0.13f, 1f));
        AddAnchoredText(panel.transform, "Consola_Titulo", "BANCO ANDINO  /  SOC 24/7  /  RESPUESTA A INCIDENTES",
            22, Pale, new Vector2(0.035f, 0.934f), new Vector2(0.50f, 0.978f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        AddAnchoredText(panel.transform, "Consola_Clasificacion", "SIMULACIÓN EDUCATIVA",
            13, new Color(0.69f, 0.80f, 0.86f), new Vector2(0.51f, 0.934f), new Vector2(0.63f, 0.978f), TextAnchor.MiddleRight, FontStyle.Bold, false);
        soundToggleButton = AddAnchoredButton(panel.transform, "Consola_Sonido", "SONIDO: ON",
            new Vector2(0.64f, 0.935f), new Vector2(0.79f, 0.978f), ToggleSound, new Color(0.12f, 0.28f, 0.24f, 1f), 13);
        AddAnchoredButton(panel.transform, "Consola_AbreAR", "ABRIR AR", new Vector2(0.80f, 0.935f), new Vector2(0.90f, 0.978f),
            SwitchExperience, Blue, 15);
        AddAnchoredButton(panel.transform, "Consola_Cerrar", "CERRAR  ○", new Vector2(0.91f, 0.935f), new Vector2(0.975f, 0.978f),
            CloseSpatialConsole, Red, 14);

        var left = MakeAnchoredPanel("Consola_Cronologia", panel.transform, new Vector2(0.018f, 0.075f), new Vector2(0.235f, 0.905f),
            new Color(0.055f, 0.08f, 0.10f, 1f));
        var center = MakeAnchoredPanel("Consola_Expediente", panel.transform, new Vector2(0.248f, 0.075f), new Vector2(0.705f, 0.905f),
            new Color(0.045f, 0.068f, 0.086f, 1f));
        var right = MakeAnchoredPanel("Consola_Respuesta", panel.transform, new Vector2(0.718f, 0.075f), new Vector2(0.982f, 0.905f),
            new Color(0.055f, 0.08f, 0.10f, 1f));

        AddAnchoredText(left.transform, "Cronologia_Titulo", "CRONOLOGÍA DEL INCIDENTE",
            20, Green, new Vector2(0.05f, 0.90f), new Vector2(0.95f, 0.97f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        progressLabel = AddAnchoredText(left.transform, "Cronologia_Progreso", "0 / 4 SEÑALES · 0 / 4 DECISIONES",
            15, Blue, new Vector2(0.05f, 0.85f), new Vector2(0.95f, 0.90f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        for (var i = 0; i < timelineButtons.Length; i++)
        {
            var dayIndex = i;
            var rowTop = 0.82f - i * 0.19f;
            var rowMin = new Vector2(0.045f, rowTop - 0.155f);
            var rowMax = new Vector2(0.955f, rowTop);
            timelineButtons[i] = AddAnchoredButton(left.transform, "Cronologia_Dia_" + i, "SEÑAL " + (i + 1),
                rowMin, rowMax, () => SelectDayByIndex(dayIndex), new Color(0.11f, 0.15f, 0.17f, 1f), 16);
        }
        AddAnchoredText(left.transform, "Cronologia_Pista", "L1 / R1 CAMBIAN LA SEÑAL\n\nCada hito agrega evidencia al expediente. La hora del aviso del sábado no está especificada.",
            14, Pale, new Vector2(0.06f, 0.045f), new Vector2(0.94f, 0.12f), TextAnchor.MiddleLeft, FontStyle.Normal, true);

        dayLabel = AddAnchoredText(center.transform, "Expediente_Fecha", "VIE 05 FEB · 08:45",
            20, Blue, new Vector2(0.035f, 0.87f), new Vector2(0.965f, 0.95f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        headlineLabel = AddAnchoredText(center.transform, "Expediente_Titular", "Señal inicial",
            28, Color.white, new Vector2(0.035f, 0.765f), new Vector2(0.965f, 0.86f), TextAnchor.MiddleLeft, FontStyle.Bold, true);
        narrativeLabel = AddAnchoredText(center.transform, "Expediente_Relato", "El relato de la señal aparecerá aquí.",
            18, Pale, new Vector2(0.035f, 0.585f), new Vector2(0.965f, 0.755f), TextAnchor.UpperLeft, FontStyle.Normal, true);
        MakeAnchoredPanel("Expediente_EvidenciaCard", center.transform, new Vector2(0.025f, 0.465f), new Vector2(0.975f, 0.565f),
            new Color(0.075f, 0.11f, 0.13f, 1f));
        evidenceLabel = AddAnchoredText(center.transform, "Expediente_Evidencia", "EVIDENCIA · pendiente",
            16, new Color(0.93f, 0.74f, 0.39f), new Vector2(0.045f, 0.475f), new Vector2(0.955f, 0.555f), TextAnchor.MiddleLeft, FontStyle.Bold, true);
        AddAnchoredText(center.transform, "Expediente_AnalisisTitulo", "ANÁLISIS TÉCNICO / ACCIÓN RECOMENDADA",
            17, Green, new Vector2(0.04f, 0.415f), new Vector2(0.96f, 0.46f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        technicalAnalysisLabel = AddAnchoredText(center.transform, "Expediente_Analisis", "El análisis técnico aparecerá aquí.",
            17, Pale, new Vector2(0.04f, 0.292f), new Vector2(0.96f, 0.405f), TextAnchor.UpperLeft, FontStyle.Normal, true);
        guidanceLabel = AddAnchoredText(center.transform, "Expediente_GuiaPaso", "PASO 1/4 · Activa el plan y escala la señal al equipo de respuesta.",
            16, new Color(0.48f, 0.94f, 0.69f), new Vector2(0.04f, 0.165f), new Vector2(0.96f, 0.282f), TextAnchor.MiddleLeft, FontStyle.Bold, true);
        timerLabel = AddAnchoredText(center.transform, "Expediente_Tiempo", IncidentTimer.Format(0),
            17, Green, new Vector2(0.04f, 0.095f), new Vector2(0.53f, 0.15f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        AddAnchoredText(center.transform, "Expediente_Aviso", "No se ejecutan órdenes ni se accede a sistemas reales.",
            14, new Color(0.62f, 0.73f, 0.78f), new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.09f), TextAnchor.MiddleLeft, FontStyle.Normal, false);

        AddAnchoredText(right.transform, "Respuesta_ModoTitulo", "MODO DE SIMULACIÓN",
            16, new Color(0.68f, 0.79f, 0.84f), new Vector2(0.04f, 0.91f), new Vector2(0.96f, 0.97f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        attackButton = AddAnchoredButton(right.transform, "Respuesta_Ataque", "ATAQUE 2016",
            new Vector2(0.04f, 0.84f), new Vector2(0.49f, 0.90f), () => SetMode(SimMode.Ataque), Red, 15);
        defenseButton = AddAnchoredButton(right.transform, "Respuesta_Defensa", "CON DEFENSA",
            new Vector2(0.51f, 0.84f), new Vector2(0.96f, 0.90f), () => SetMode(SimMode.Defensa), Green, 15);
        AddAnchoredText(right.transform, "Respuesta_AccionTitulo", "① ELIGE UNA ACCIÓN · DORADO = SUGERIDA",
            13, Pale, new Vector2(0.04f, 0.785f), new Vector2(0.96f, 0.83f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        for (var i = 0; i < actionButtons.Length; i++)
        {
            var actionIndex = i;
            var yTop = 0.775f - i * 0.063f;
            actionButtons[i] = AddAnchoredButton(right.transform, "Respuesta_Accion_" + i, "Acción " + (i + 1),
                new Vector2(0.04f, yTop - 0.055f), new Vector2(0.96f, yTop), () => SelectAction(actionIndex),
                new Color(0.11f, 0.15f, 0.17f, 1f), 14);
        }
        AddAnchoredText(right.transform, "Respuesta_RolTitulo", "② ELIGE QUIÉN SE HARÁ CARGO",
            13, Pale, new Vector2(0.04f, 0.575f), new Vector2(0.96f, 0.615f), TextAnchor.MiddleLeft, FontStyle.Bold, false);
        roleButtons[0] = AddAnchoredButton(right.transform, "Respuesta_Rol_0", "SOC 24/7",
            new Vector2(0.04f, 0.515f), new Vector2(0.49f, 0.565f), () => SelectRole(0), new Color(0.11f, 0.15f, 0.17f, 1f), 13);
        roleButtons[1] = AddAnchoredButton(right.transform, "Respuesta_Rol_1", "Líder de respuesta",
            new Vector2(0.51f, 0.515f), new Vector2(0.96f, 0.565f), () => SelectRole(1), new Color(0.11f, 0.15f, 0.17f, 1f), 13);
        roleButtons[2] = AddAnchoredButton(right.transform, "Respuesta_Rol_2", "Operador SWIFT",
            new Vector2(0.04f, 0.455f), new Vector2(0.49f, 0.505f), () => SelectRole(2), new Color(0.11f, 0.15f, 0.17f, 1f), 13);
        roleButtons[3] = AddAnchoredButton(right.transform, "Respuesta_Rol_3", "Tesorería / Cumplimiento",
            new Vector2(0.51f, 0.455f), new Vector2(0.96f, 0.505f), () => SelectRole(3), new Color(0.11f, 0.15f, 0.17f, 1f), 12);
        saveDecisionButton = AddAnchoredButton(right.transform, "Respuesta_Guardar", "➜ ③ REGISTRAR DECISIÓN",
            new Vector2(0.04f, 0.385f), new Vector2(0.96f, 0.445f), SaveDecision, new Color(0.16f, 0.22f, 0.20f, 1f), 15);
        AddAnchoredButton(right.transform, "Respuesta_Plan", "GENERAR PLAN DE RESPUESTA",
            new Vector2(0.04f, 0.315f), new Vector2(0.96f, 0.375f), GeneratePlan, Blue, 14);
        replayButton = AddAnchoredButton(right.transform, "Respuesta_Reproducir", "SECUENCIA",
            new Vector2(0.04f, 0.245f), new Vector2(0.49f, 0.305f), ReplayIncident, new Color(0.43f, 0.19f, 0.21f, 1f), 13);
        listenStepButton = AddAnchoredButton(right.transform, "Respuesta_GuiaSonora", "REPETIR ALERTA Y GUÍA",
            new Vector2(0.51f, 0.245f), new Vector2(0.96f, 0.305f), ReplayCurrentGuidance, new Color(0.12f, 0.28f, 0.24f, 1f), 12);
        MakeAnchoredPanel("Respuesta_GuiaInteractiva", right.transform, new Vector2(0.035f, 0.145f), new Vector2(0.965f, 0.235f),
            new Color(0.075f, 0.13f, 0.115f, 1f));
        statusLabel = AddAnchoredText(right.transform, "Respuesta_Estado", "① Lee el expediente del centro. ② Elige una acción resaltada en dorado.",
            14, new Color(0.55f, 0.96f, 0.73f), new Vector2(0.05f, 0.15f), new Vector2(0.95f, 0.23f), TextAnchor.MiddleLeft, FontStyle.Bold, true);
        planLabel = AddAnchoredScrollableText(right.transform, "Respuesta_PlanTexto",
            "El plan generado aparecerá aquí. Desliza el panel para leer todos los pasos y resultados.",
            12, new Color(0.70f, 0.82f, 0.86f), new Vector2(0.05f, 0.025f), new Vector2(0.95f, 0.145f), out planScroll);

        spatialConsoleRoot.SetActive(false);
        spatialConsoleOpen = false;
    }

    void BuildControllerButton(Transform parent, string objectName, string label, Vector2 min, Vector2 max,
        UnityEngine.Events.UnityAction callback, Color tint, Sprite sprite)
    {
        AddControllerButton(parent, objectName, label, min, max, callback, tint, sprite);
    }

    static RectTransform MakeAnchoredPanel(string name, Transform parent, Vector2 min, Vector2 max, Color color)
    {
        var rect = MakeRect(name, parent);
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        return rect;
    }

    Button AddAnchoredButton(Transform parent, string name, string label, Vector2 min, Vector2 max,
        UnityEngine.Events.UnityAction callback, Color color, int fontSize)
    {
        var button = AddButton(parent, label, 64f, callback, color, fontSize);
        button.name = name;
        var rect = button.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = new Vector2(5f, 4f);
        rect.offsetMax = new Vector2(-5f, -4f);
        button.GetComponent<LayoutElement>().ignoreLayout = true;
        return button;
    }

    Button AddControllerButton(Transform parent, string name, string label, Vector2 min, Vector2 max,
        UnityEngine.Events.UnityAction callback, Color tint, Sprite sprite)
    {
        var button = AddAnchoredButton(parent, name, label, min, max, callback, tint, 18);
        var image = button.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Simple;
        image.color = tint;
        var colors = button.colors;
        colors.normalColor = tint;
        colors.highlightedColor = Color.Lerp(tint, Color.white, 0.2f);
        colors.pressedColor = Color.Lerp(tint, Color.black, 0.24f);
        button.colors = colors;
        var labelText = button.GetComponentInChildren<Text>();
        if (labelText != null)
        {
            labelText.fontSize = 17;
            labelText.resizeTextMinSize = 11;
            labelText.resizeTextMaxSize = 18;
        }
        return button;
    }

    static Text AddAnchoredText(Transform parent, string name, string value, int fontSize, Color color,
        Vector2 min, Vector2 max, TextAnchor alignment, FontStyle style, bool wrap)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = new Vector2(7f, 3f);
        rect.offsetMax = new Vector2(-7f, -3f);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = alignment;
        text.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = Mathf.Max(11, fontSize - 4);
        text.resizeTextMaxSize = fontSize;
        text.raycastTarget = false;
        return text;
    }

    static Text AddScrollableLayoutText(Transform parent, string name, string value, int fontSize, Color color,
        float height, out ScrollRect scroll)
    {
        var root = MakeRect(name, parent);
        var layout = root.gameObject.AddComponent<LayoutElement>();
        layout.preferredHeight = height;
        layout.flexibleWidth = 1f;
        layout.flexibleHeight = 0f;
        return ConfigureScrollableText(root, value, fontSize, color, out scroll);
    }

    static Text AddAnchoredScrollableText(Transform parent, string name, string value, int fontSize, Color color,
        Vector2 min, Vector2 max, out ScrollRect scroll)
    {
        var root = MakeRect(name, parent);
        var rect = root.GetComponent<RectTransform>();
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return ConfigureScrollableText(root, value, fontSize, color, out scroll);
    }

    static Text ConfigureScrollableText(RectTransform root, string value, int fontSize, Color color, out ScrollRect scroll)
    {
        root.gameObject.AddComponent<Image>().color = new Color(0.035f, 0.055f, 0.065f, 0.86f);

        var viewport = MakeRect("Viewport", root);
        viewport.anchorMin = Vector2.zero;
        viewport.anchorMax = Vector2.one;
        viewport.offsetMin = new Vector2(7f, 5f);
        viewport.offsetMax = new Vector2(-7f, -5f);
        viewport.gameObject.AddComponent<Image>().color = Color.white;
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic = false;

        var content = MakeRect("Content", viewport);
        content.anchorMin = new Vector2(0f, 1f);
        content.anchorMax = new Vector2(1f, 1f);
        content.pivot = new Vector2(0.5f, 1f);
        content.anchoredPosition = Vector2.zero;
        content.sizeDelta = Vector2.zero;
        var text = content.gameObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.resizeTextForBestFit = false;
        text.raycastTarget = false;
        var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scroll = root.gameObject.AddComponent<ScrollRect>();
        scroll.viewport = viewport;
        scroll.content = content;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity = 24f;
        return text;
    }

    void SetPlanText(string value)
    {
        if (planLabel == null)
            return;

        planLabel.text = value;
        if (planScroll != null)
        {
            Canvas.ForceUpdateCanvases();
            planScroll.verticalNormalizedPosition = 1f;
        }
    }

    static Sprite GetControllerButtonSprite()
    {
        if (controllerButtonSprite != null)
            return controllerButtonSprite;

        const int size = 96;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "Runtime_Controller_Button_Shape";
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color32[size * size];
        var center = (size - 1) * 0.5f;
        var radius = size * 0.48f;
        for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var distance = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                var alpha = distance <= radius ? (byte)255 : (byte)0;
                pixels[y * size + x] = new Color32(255, 255, 255, alpha);
            }
        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        controllerButtonSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        controllerButtonSprite.name = "Runtime_Controller_Button_Shape";
        return controllerButtonSprite;
    }

    void SwitchExperience()
    {
        var destinationScene = spatialMode3D ? "RespuestaARScene" : "CentroOperaciones3D";
        if (!Application.CanStreamedLevelBeLoaded(destinationScene))
        {
            if (statusLabel != null)
                statusLabel.text = "La escena AR no está incluida en esta versión 3D del proyecto.";
            return;
        }

        SceneManager.LoadScene(destinationScene);
    }

    void OpenSpatialConsole()
    {
        if (!spatialMode3D || spatialConsoleRoot == null)
            return;

        if (focusedWorkstationIndex >= 0)
            SelectDayByIndex(focusedWorkstationIndex);
        focusedWorkstationIndex = -1;
        if (hudInteractionLabel != null)
            hudInteractionLabel.text = "";

        spatialConsoleOpen = true;
        spatialConsoleRoot.SetActive(true);
        if (spatialControlsRoot != null)
            spatialControlsRoot.SetActive(false);
        if (hudStatusLabel != null)
            hudStatusLabel.text = "ESTACIÓN SOC ABIERTA · EXPEDIENTE 06";
        var openedPrompt = pendingInteractionPrompt;
        pendingInteractionPrompt = null;
        if (!string.IsNullOrWhiteSpace(openedPrompt) && planLabel != null)
            SetPlanText("PUESTO ABIERTO\n" + openedPrompt);
        UpdateWorkflowHint();
    }

    void CloseSpatialConsole()
    {
        if (!spatialMode3D)
            return;

        spatialConsoleOpen = false;
        if (spatialConsoleRoot != null)
            spatialConsoleRoot.SetActive(false);
        if (spatialControlsRoot != null)
            spatialControlsRoot.SetActive(true);
        if (virtualJoystick != null)
            virtualJoystick.ResetStick();
        UpdateSpatialHud();
    }

    public void OpenWorkstationConsole(int incidentIndex, string interactionPrompt = null)
    {
        if (!spatialMode3D || gameManager == null)
            return;
        if (incidentIndex >= 0)
            focusedWorkstationIndex = incidentIndex;
        pendingInteractionPrompt = interactionPrompt;
        OpenSpatialConsole();
    }

    public void SetFocusedWorkstation(int incidentIndex, string interactionPrompt = null)
    {
        if (!spatialMode3D || spatialConsoleOpen)
            return;

        focusedWorkstationIndex = incidentIndex;
        var hasTarget = gameManager != null && gameManager.data != null && gameManager.data.days != null &&
                        incidentIndex >= 0 && incidentIndex < gameManager.data.days.Length &&
                        gameManager.data.days[incidentIndex] != null;
        if (hudInteractionLabel != null)
            hudInteractionLabel.text = hasTarget
                ? "△ / E  ·  " + (string.IsNullOrWhiteSpace(interactionPrompt)
                    ? "ABRIR PUESTO " + (incidentIndex + 1).ToString("00") + "  ·  " + gameManager.data.days[incidentIndex].headline
                    : interactionPrompt).ToUpperInvariant()
                : "";
        if (aimReticle != null)
            aimReticle.color = hasTarget ? new Color(0.30f, 1f, 0.68f, 0.95f) : new Color(0.84f, 0.92f, 0.94f, 0.58f);
    }

    void ConfirmOrOpenConsole()
    {
        if (spatialConsoleOpen)
            SaveDecision();
        else
            OpenSpatialConsole();
    }

    void ToggleAttackDefense()
    {
        if (gameManager == null)
            return;
        SetMode(gameManager.mode == SimMode.Ataque ? SimMode.Defensa : SimMode.Ataque);
    }

    void SelectAdjacentDay(int direction)
    {
        if (gameManager == null || gameManager.data == null || gameManager.data.days == null || gameManager.data.days.Length == 0)
            return;

        var current = 0;
        for (var i = 0; i < gameManager.data.days.Length; i++)
            if (gameManager.data.days[i] != null && gameManager.CurrentDay != null &&
                gameManager.data.days[i].id == gameManager.CurrentDay.id)
            {
                current = i;
                break;
            }
        var next = (current + direction + gameManager.data.days.Length) % gameManager.data.days.Length;
        SelectDayByIndex(next);
    }

    void SelectDayByIndex(int index)
    {
        if (gameManager == null || gameManager.data == null || gameManager.data.days == null ||
            index < 0 || index >= gameManager.data.days.Length || gameManager.data.days[index] == null)
            return;
        gameManager.SelectDay(gameManager.data.days[index].id);
    }

    void UpdateSpatialHud()
    {
        if (hudStatusLabel == null || gameManager == null)
            return;
        var day = gameManager.CurrentDay;
        var dayPosition = 1;
        if (day != null && gameManager.data != null)
            for (var i = 0; i < gameManager.data.days.Length; i++)
                if (gameManager.data.days[i] != null && gameManager.data.days[i].id == day.id)
                {
                    dayPosition = i + 1;
                    break;
                }
        var mode = gameManager.mode == SimMode.Defensa ? "CON DEFENSA" : "ATAQUE 2016";
        var eventTitle = day != null ? day.headline : "SELECCIONA UNA SEÑAL";
        hudStatusLabel.text = "HITO " + dayPosition + "/4  ·  " + mode + "  ·  " + eventTitle;
    }

    void RenderDay(IncidentDayData day)
    {
        if (day == null)
            return;

        selectedAction = -1;
        selectedRole = -1;
        if (dayLabel != null) dayLabel.text = day.dayLabel + "  ·  " + day.timestamp;
        if (headlineLabel != null) headlineLabel.text = day.headline;
        if (narrativeLabel != null) narrativeLabel.text = day.narrative;
        if (technicalAnalysisLabel != null)
            technicalAnalysisLabel.text = spatialMode3D
                ? day.technicalAnalysis
                : day.technicalAnalysis + "\n\n" + day.responseGuidance;
        if (timerLabel != null) timerLabel.text = IncidentTimer.Format(day.elapsedMinutesFromFirstSignal, day.elapsedTimeApproximate);
        if (evidenceLabel != null) evidenceLabel.text = "EVIDENCIA  /  " + day.evidenceLabel;

        var currentIndex = GetDayIndex(day);
        var stepGuidance = string.IsNullOrWhiteSpace(day.responseGuidance)
            ? "PASO " + (currentIndex + 1) + "/" + gameManager.data.days.Length + " · Revisa la evidencia y asigna una respuesta."
            : day.responseGuidance;
        if (guidanceLabel != null)
            guidanceLabel.text = stepGuidance;

        if (spatialMode3D)
        {
            for (var i = 0; i < timelineButtons.Length; i++)
            {
                if (timelineButtons[i] == null)
                    continue;
                var timelineDay = gameManager.data.days[i];
                if (timelineDay != null)
                    SetButtonText(timelineButtons[i], timelineDay.dayLabel + "\n" + timelineDay.headline);
                SetButtonColor(timelineButtons[i], i == currentIndex ? new Color(0.12f, 0.31f, 0.37f, 1f) : new Color(0.11f, 0.15f, 0.17f, 1f));
            }
            UpdateSpatialHud();
        }

        AnnounceSignal(day, currentIndex);

        for (var i = 0; i < actionButtons.Length; i++)
        {
            var label = i < day.actionChoices.Length ? day.actionChoices[i] : "Opción no disponible";
            if (i == day.recommendedActionIndex)
                label = "→ " + label;
            SetButtonText(actionButtons[i], label);
            actionButtons[i].interactable = i < day.actionChoices.Length;
        }

        for (var i = 0; i < roleButtons.Length; i++)
        {
            var label = i < day.roleChoices.Length ? day.roleChoices[i] : "—";
            SetButtonText(roleButtons[i], label);
            roleButtons[i].interactable = i < day.roleChoices.Length;
        }

        var saved = actionPicker != null ? actionPicker.GetChoice(day.id) : null;
        if (saved != null)
        {
            selectedAction = saved.actionIndex;
            selectedRole = saved.roleIndex;
        }

        RefreshChoiceColors();
        UpdateWorkflowHint();
        UpdateMetrics();
    }

    void SelectAction(int index)
    {
        var day = gameManager != null ? gameManager.CurrentDay : null;
        if (day == null || index < 0 || index >= day.actionChoices.Length)
            return;
        selectedAction = index;
        selectedRole = -1;
        RefreshChoiceColors();
        UpdateWorkflowHint();
        var consequence = GetActionConsequence(day, index);
        if (planLabel != null)
            SetPlanText("CONSECUENCIA DE ESTA OPCIÓN\n" + consequence);
        PlayActionConsequence(GetDayIndex(day), index);
    }

    void ReplayIncident()
    {
        if (replayRoutine != null)
            StopCoroutine(replayRoutine);
        replayRoutine = StartCoroutine(ReplayIncidentSequence());
    }

    IEnumerator ReplayIncidentSequence()
    {
        replayButton.interactable = false;
        var isDefense = gameManager.mode == SimMode.Defensa;
        var days = gameManager.data.days;
        for (var i = 0; i < days.Length; i++)
        {
            var day = days[i];
            if (day == null)
                continue;

            gameManager.SelectDay(day.id);
            statusLabel.text = (isDefense ? "DEFENSA · " : "ATAQUE 2016 · ") +
                               "SEÑAL " + (i + 1) + "/" + days.Length + " · " + day.headline;
            yield return new WaitForSeconds(Mathf.Max(1.6f, GetAnnouncementDuration(i)));

            if (isDefense && actionPicker != null && actionPicker.IsCorrect(day))
            {
                if (defenseControl != null)
                    defenseControl.TryApplyRecommendedResponse(day, actionPicker);
                statusLabel.text = day.id == "viernes"
                    ? "RESPUESTA RECOMENDADA · detener pagos pendientes y solicitar stop/recall; requiere acuse del receptor."
                    : "CONTROL REGISTRADO · confirma su ejecución por el canal oficial del receptor.";
                yield return new WaitForSeconds(1.6f);
            }
        }

        statusLabel.text = gameManager.EndScenario(actionPicker);
        replayButton.interactable = true;
        replayRoutine = null;
    }

    void SelectRole(int index)
    {
        var day = gameManager != null ? gameManager.CurrentDay : null;
        if (day == null || day.roleChoices == null || index < 0 || index >= day.roleChoices.Length)
            return;

        if (selectedAction < 0)
        {
            if (statusLabel != null)
                statusLabel.text = "← Primero elige una acción en la sección ①.";
            return;
        }
        selectedRole = index;
        RefreshChoiceColors();
        UpdateWorkflowHint();
    }

    void RefreshChoiceColors()
    {
        var day = gameManager != null ? gameManager.CurrentDay : null;
        var recommended = new Color(0.39f, 0.29f, 0.12f, 1f);
        var idle = new Color(0.10f, 0.16f, 0.13f, 1f);
        for (var i = 0; i < actionButtons.Length; i++)
            SetButtonColor(actionButtons[i], i == selectedAction ? Blue :
                (day != null && i == day.recommendedActionIndex ? recommended : idle));
        for (var i = 0; i < roleButtons.Length; i++)
        {
            var canChooseRole = selectedAction >= 0;
            roleButtons[i].interactable = canChooseRole && gameManager != null && gameManager.CurrentDay != null &&
                                          i < gameManager.CurrentDay.roleChoices.Length;
            var roleIsRecommended = canChooseRole && day != null && i == day.recommendedRoleIndex;
            SetButtonColor(roleButtons[i], i == selectedRole ? Blue : (roleIsRecommended ? recommended : idle));
        }
        SetButtonColor(saveDecisionButton, selectedAction >= 0 && selectedRole >= 0 ? Green : new Color(0.16f, 0.22f, 0.20f, 1f));
    }

    void SaveDecision()
    {
        var day = gameManager != null ? gameManager.CurrentDay : null;
        if (day == null || actionPicker == null || day.actionChoices == null || day.roleChoices == null ||
            selectedAction < 0 || selectedAction >= day.actionChoices.Length ||
            selectedRole < 0 || selectedRole >= day.roleChoices.Length)
        {
            statusLabel.text = "Selecciona una acción y un responsable antes de guardar.";
            return;
        }

        if (gameManager.mode == SimMode.Defensa)
        {
            var dayIndex = GetDayIndex(day);
            var correctPrefix = actionPicker.GetCorrectPrefixLength(gameManager.data);
            if (dayIndex > correctPrefix)
            {
                var nextDay = correctPrefix < gameManager.data.days.Length ? gameManager.data.days[correctPrefix] : null;
                statusLabel.text = nextDay != null
                    ? "ORDEN DE RESPUESTA · Completa primero " + nextDay.dayLabel + " y luego vuelve a este hito."
                    : "PLAN COMPLETO · Revisa el resultado generado.";
                return;
            }

            var previous = actionPicker.GetChoice(day.id);
            var revisingCompletedStep = dayIndex < correctPrefix && previous != null &&
                (previous.actionIndex != selectedAction || previous.roleIndex != selectedRole);
            if (revisingCompletedStep)
            {
                actionPicker.ClearChoicesFrom(gameManager.data, dayIndex + 1);
                gameManager.ClearDefenseProgressFrom(gameManager.data, dayIndex + 1);
            }
        }

        actionPicker.SaveChoice(day.id, selectedAction, selectedRole);
        var actionCorrect = selectedAction == day.recommendedActionIndex;
        var roleCorrect = selectedRole == day.recommendedRoleIndex;
        var decisionCorrect = actionCorrect && roleCorrect;
        if (gameManager.mode == SimMode.Defensa)
        {
            if (decisionCorrect && defenseControl != null)
                defenseControl.TryApplyRecommendedResponse(day, actionPicker);
            else
                gameManager.RemoveDefense("respuesta_" + day.id);
        }

        if (gameManager.mode == SimMode.Ataque)
        {
            statusLabel.text = decisionCorrect
                ? "ANÁLISIS REGISTRADO · Coincide con la respuesta sugerida; el modo histórico no ejecuta controles ni cambia el resultado."
                : actionCorrect
                    ? "ANÁLISIS REGISTRADO · La acción es adecuada, pero asigna el responsable recomendado."
                    : "ANÁLISIS REGISTRADO · Revisa el riesgo; esta elección no altera la cronología histórica.";
        }
        else
        {
            statusLabel.text = decisionCorrect
                ? "CONTROL INTERNO REGISTRADO · Detener o verificar pagos requiere acuse del banco receptor. Usa L1/R1 para continuar."
                : actionCorrect
                    ? "ACCIÓN ADECUADA · Asigna el responsable recomendado y registra de nuevo."
                    : "DECISIÓN REGISTRADA · Revisa la consecuencia y el riesgo indicado.";
        }
        var result = actionCorrect
            ? (roleCorrect ? "El paso recomendado queda asignado al equipo correcto." : "La acción es adecuada, pero el responsable no coincide con el expediente.")
            : "Esta opción aumenta el riesgo descrito; compara su consecuencia con la opción sugerida.";
        if (planLabel != null)
            SetPlanText("RESULTADO DE TU DECISIÓN\n" + GetActionConsequence(day, selectedAction) + "\n\n" + result +
                        (gameManager.mode == SimMode.Ataque
                            ? "\n\nEl modo Ataque conserva los hechos históricos; esta respuesta se evalúa, no se aplica."
                            : "\n\nLa simulación registra el plan interno; la congelación o devolución necesita confirmación externa."));
        RefreshChoiceColors();
        UpdateMetrics();
    }

    void GeneratePlan()
    {
        if (planBuilder == null || gameManager == null)
            return;

        var summary = planBuilder.BuildSummary(gameManager.data, gameManager.mode);
        var outcome = gameManager.BuildOutcomeDetails(actionPicker);
        SetPlanText(summary + "\n\n" + outcome);
    }

    void InitializeAudio()
    {
        announcementSource = GetComponent<AudioSource>();
        if (announcementSource == null)
            announcementSource = gameObject.AddComponent<AudioSource>();
        announcementSource.playOnAwake = false;
        announcementSource.loop = false;
        announcementSource.spatialBlend = 0f;
        announcementSource.volume = 0.9f;

        alarmClip = Resources.Load<AudioClip>("Audio/Alerta_SOC");
        for (var i = 0; i < guidanceClips.Length; i++)
            guidanceClips[i] = Resources.Load<AudioClip>("Audio/Guia_Paso_0" + (i + 1));
        for (var day = 0; day < consequenceClips.GetLength(0); day++)
            for (var action = 0; action < consequenceClips.GetLength(1); action++)
                consequenceClips[day, action] = Resources.Load<AudioClip>(
                    "Audio/Consecuencias/Paso_0" + (day + 1) + "_Opcion_0" + (action + 1));
    }

    string GetActionConsequence(IncidentDayData day, int actionIndex)
    {
        if (day != null && day.actionConsequences != null && actionIndex >= 0 && actionIndex < day.actionConsequences.Length &&
            !string.IsNullOrWhiteSpace(day.actionConsequences[actionIndex]))
            return day.actionConsequences[actionIndex];
        return "La simulación registra esta elección para que compares su efecto con la respuesta recomendada.";
    }

    void PlayActionConsequence(int dayIndex, int actionIndex)
    {
        if (!soundEnabled || announcementSource == null || dayIndex < 0 || dayIndex >= consequenceClips.GetLength(0) ||
            actionIndex < 0 || actionIndex >= consequenceClips.GetLength(1))
            return;
        var clip = consequenceClips[dayIndex, actionIndex];
        if (clip == null)
            return;
        if (announcementRoutine != null)
            StopCoroutine(announcementRoutine);
        announcementRoutine = null;
        announcementSource.Stop();
        announcementSource.PlayOneShot(clip, 0.95f);
    }

    void UpdateWorkflowHint()
    {
        if (statusLabel == null || gameManager == null || gameManager.CurrentDay == null)
            return;
        if (selectedAction < 0)
            statusLabel.text = "① Lee el expediente del centro.\n→ ② Elige una acción; la recomendada está resaltada en dorado.";
        else if (selectedRole < 0)
            statusLabel.text = "✓ Acción elegida.\n→ ② Ahora selecciona quién se hará cargo.";
        else
            statusLabel.text = "✓ Respuesta y responsable listos.\n→ ③ Pulsa REGISTRAR DECISIÓN para guardar.";
    }

    int GetDayIndex(IncidentDayData day)
    {
        if (gameManager == null || gameManager.data == null || gameManager.data.days == null)
            return 0;
        for (var i = 0; i < gameManager.data.days.Length; i++)
            if (gameManager.data.days[i] != null && gameManager.data.days[i].id == day.id)
                return i;
        return 0;
    }

    float GetAnnouncementDuration(int index)
    {
        if (!soundEnabled)
            return 1.6f;
        var duration = alarmClip != null ? alarmClip.length + 0.18f : 0f;
        if (index >= 0 && index < guidanceClips.Length && guidanceClips[index] != null)
            duration += guidanceClips[index].length;
        return duration + 0.25f;
    }

    void AnnounceSignal(IncidentDayData day, int index)
    {
        if (day == null || day.id == lastAnnouncedDayId)
            return;
        lastAnnouncedDayId = day.id;
        if (!soundEnabled || announcementSource == null)
            return;
        PlayAnnouncement(index);
    }

    void PlayAnnouncement(int index)
    {
        if (announcementRoutine != null)
            StopCoroutine(announcementRoutine);
        announcementSource.Stop();
        announcementRoutine = StartCoroutine(PlayAnnouncementRoutine(index));
    }

    IEnumerator PlayAnnouncementRoutine(int index)
    {
        if (alarmClip != null)
        {
            announcementSource.PlayOneShot(alarmClip, 0.78f);
            yield return new WaitForSeconds(alarmClip.length + 0.18f);
        }
        if (soundEnabled && index >= 0 && index < guidanceClips.Length && guidanceClips[index] != null)
        {
            announcementSource.PlayOneShot(guidanceClips[index], 0.92f);
            yield return new WaitForSeconds(guidanceClips[index].length);
        }
        announcementRoutine = null;
    }

    void ReplayCurrentGuidance()
    {
        if (gameManager == null || gameManager.CurrentDay == null)
            return;
        if (!soundEnabled)
        {
            if (statusLabel != null)
                statusLabel.text = "Activa el sonido para escuchar la alerta y la guía.";
            return;
        }
        PlayAnnouncement(GetDayIndex(gameManager.CurrentDay));
        if (statusLabel != null)
            statusLabel.text = "Reproduciendo la alerta y el paso recomendado.";
    }

    void ToggleSound()
    {
        soundEnabled = !soundEnabled;
        if (!soundEnabled)
        {
            if (announcementRoutine != null)
                StopCoroutine(announcementRoutine);
            announcementRoutine = null;
            if (announcementSource != null)
                announcementSource.Stop();
        }
        if (soundToggleButton != null)
        {
            SetButtonText(soundToggleButton, soundEnabled ? "SONIDO: ON" : "SONIDO: OFF");
            SetButtonColor(soundToggleButton, soundEnabled ? new Color(0.12f, 0.28f, 0.24f, 1f) : new Color(0.20f, 0.20f, 0.22f, 1f));
        }
        if (statusLabel != null)
            statusLabel.text = soundEnabled ? "Alerta sonora y guía de voz activadas." : "Alerta sonora y guía de voz silenciadas.";
    }

    void SetMode(SimMode mode)
    {
        if (gameManager == null || gameManager.mode == mode)
            return;

        if (replayRoutine != null)
        {
            StopCoroutine(replayRoutine);
            replayRoutine = null;
            if (replayButton != null)
                replayButton.interactable = true;
        }
        if (announcementRoutine != null)
        {
            StopCoroutine(announcementRoutine);
            announcementRoutine = null;
        }
        if (announcementSource != null)
            announcementSource.Stop();

        if (actionPicker != null)
            actionPicker.ClearChoices();
        gameManager.SetMode(mode);
        lastAnnouncedDayId = null;
        if (gameManager.data != null && gameManager.data.days != null && gameManager.data.days.Length > 0 &&
            gameManager.data.days[0] != null)
            gameManager.SelectDay(gameManager.data.days[0].id);

        UpdateModeButtons();
            statusLabel.text = mode == SimMode.Ataque
            ? "ATAQUE 2016 · cronología fija. Tus decisiones se evalúan, pero no cambian la historia. Las respuestas se reiniciaron."
            : "DEFENSA · ejercicio contrafactual. Registra los hitos en orden cronológico; confirma cada control con acuse del receptor. Las respuestas se reiniciaron.";
        if (planLabel != null)
            SetPlanText("Revisa los hitos en orden. El sábado ocurre aproximadamente al mediodía; el lunes no tiene hora precisada.");
        UpdateSpatialHud();
        UpdateMetrics();
    }

    void UpdateModeButtons()
    {
        if (attackButton == null || defenseButton == null || gameManager == null)
            return;

        SetButtonColor(attackButton, gameManager.mode == SimMode.Ataque ? Red : new Color(0.10f, 0.16f, 0.13f));
        SetButtonColor(defenseButton, gameManager.mode == SimMode.Defensa ? Green : new Color(0.10f, 0.16f, 0.13f));
    }

    void UpdateMetrics()
    {
        if (progressLabel != null && gameManager != null)
            progressLabel.text = spatialMode3D
                ? "SEÑALES: 4  ·  DECISIONES: " + (actionPicker != null ? actionPicker.SavedCount : 0) + "/4"
                : "MARCADORES DETECTADOS: " + gameManager.EvidenceCount + "/" + gameManager.EvidenceTotal +
                  "     ·     PASOS GUARDADOS: " + (actionPicker != null ? actionPicker.SavedCount : 0) + "/4";
    }

    static RectTransform MakeRect(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    static Text AddText(Transform parent, string value, int fontSize, Color color, float height, FontStyle style)
    {
        var go = new GameObject("Text_" + value.Substring(0, Mathf.Min(value.Length, 18)), typeof(RectTransform), typeof(Text), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = value;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAnchor.MiddleLeft;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        var layout = go.GetComponent<LayoutElement>();
        layout.preferredHeight = height;
        layout.flexibleWidth = 1f;
        return text;
    }

    static Transform MakeRow(Transform parent, string name, float height, bool horizontal)
    {
        var row = MakeRect(name, parent);
        row.gameObject.AddComponent<LayoutElement>().preferredHeight = height;
        if (horizontal)
        {
            var group = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            group.spacing = 7f;
            group.childControlWidth = true;
            group.childControlHeight = true;
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = true;
        }
        return row;
    }

    static Button AddButton(Transform parent, string label, float height, UnityEngine.Events.UnityAction callback, Color color, int fontSize)
    {
        var go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        go.transform.SetParent(parent, false);
        var background = go.GetComponent<Image>();
        background.color = color;
        var button = go.GetComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(callback);
        var colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
        colors.selectedColor = color;
        colors.disabledColor = new Color(color.r, color.g, color.b, 0.45f);
        button.colors = colors;
        var layout = go.GetComponent<LayoutElement>();
        layout.preferredHeight = height;
        layout.flexibleWidth = 1f;

        var labelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        labelObject.transform.SetParent(go.transform, false);
        var rect = labelObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(9f, 3f);
        rect.offsetMax = new Vector2(-9f, -3f);
        var text = labelObject.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.text = label;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = Mathf.Max(11, fontSize - 4);
        text.resizeTextMaxSize = fontSize;
        text.raycastTarget = false;
        return button;
    }

    static void SetButtonText(Button button, string value)
    {
        if (button == null)
            return;
        var label = button.GetComponentInChildren<Text>();
        if (label != null)
            label.text = value;
    }

    static void SetButtonColor(Button button, Color value)
    {
        if (button == null)
            return;
        var image = button.GetComponent<Image>();
        if (image != null)
            image.color = value;
        var colors = button.colors;
        colors.normalColor = value;
        colors.highlightedColor = Color.Lerp(value, Color.white, 0.18f);
        colors.selectedColor = value;
        button.colors = colors;
    }
}
