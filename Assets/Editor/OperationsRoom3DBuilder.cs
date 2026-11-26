using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class OperationsRoom3DBuilder
{
    public const string ScenePath = "Assets/Scenes/CentroOperaciones3D.unity";
    const string MaterialFolder = "Assets/Materials3D";
    const string ChairAssetPath = "Assets/Models/CC0/OfficeChair_LOD1.glb";
    const string DeskAssetPath = "Assets/Models/CC0/OfficeDesk_LOD0.glb";
    const string PhoneAssetPath = "Assets/Models/CC0/OfficeDeskPhone_LOD0.glb";
    const string MonitorAssetPath = "Assets/Models/CC0/DesktopMonitor_LOD2.glb";
    const string PrinterAssetPath = "Assets/Models/CC0/OfficeLaserPrinter_LOD0.glb";
    const float MonitorModelScale = 1.12f;

    static Material wall;
    static Material floor;
    static Material steel;
    static Material darkSteel;
    static Material screen;
    static Material deskFurniture;
    static Material glass;
    static Material paper;
    static Material red;
    static Material amber;
    static Material blue;
    static Material green;
    static Material white;
    static Material fabric;
    static Material chrome;
    static Material rubber;
    static Material worldTextMaterial;

    [MenuItem("Banco Andino/Escenario 06/Construir sala de operaciones 3D")]
    public static void BuildFromMenu()
    {
        var data = AssetDatabase.LoadAssetAtPath<ScenarioData>("Assets/Data/Scenario06Data.asset");
        if (data == null)
        {
            Debug.LogError("Primero construye la escena AR para crear los datos del escenario.");
            return;
        }
        BuildScene(data);
    }

    public static void BuildScene(ScenarioData data)
    {
        if (data == null)
            throw new System.ArgumentNullException(nameof(data));

        EnsureMaterialFolder();
        CreateMaterials();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.47f, 0.51f, 0.54f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.025f, 0.045f, 0.065f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 30f;
        RenderSettings.fogEndDistance = 55f;

        var room = new GameObject("CENTRO_DE_OPERACIONES_BANCO_ANDINO");
        BuildRoomShell(room.transform);
        BuildCommandWall(room.transform, out var wallDisplay);
        BuildServerRacks(room.transform);

        var eventScreens = new Renderer[4];
        var eventScreenLabels = new TextMesh[4];
        var eventIndicators = new Renderer[4];
        var stations = new[]
        {
            new StationSpec("VIE 05 · 08:45", "IMPRESORA SWIFT APAGADA", "SEÑAL SIN ESCALAR", new Vector3(-4.35f, 0f, 2.10f), red, 0),
            new StationSpec("SÁB 06 · APROX. MEDIODÍA", "ARCHIVO FALTANTE O CAMBIADO", "ORDENES SIN ACUSE", new Vector3(-1.45f, 0f, 1.40f), amber, 1),
            new StationSpec("LUN 08 · HORA NO INDICADA", "SOLICITUD SIN ACUSE", "CONFIRMACIÓN PENDIENTE", new Vector3(1.45f, 0f, 1.40f), blue, 2),
            new StationSpec("MAR 09 · 09:11", "SOLICITUD LEÍDA", "BLOQUEO POR CONFIRMAR", new Vector3(4.35f, 0f, 2.10f), red, 3)
        };

        for (var i = 0; i < stations.Length; i++)
            eventScreens[i] = BuildStation(room.transform, stations[i], out eventScreenLabels[i], out eventIndicators[i]);

        BuildCenterConsole(room.transform);
        BuildCeilingLights(room.transform);

        var beacon = CreatePrimitive(room.transform, PrimitiveType.Sphere, "BALIZA_MODO", new Vector3(0f, 3.15f, 4.38f), new Vector3(0.30f, 0.30f, 0.30f), red);
        var beaconRenderer = beacon.GetComponent<Renderer>();
        AddLight(room.transform, "Luz_Baliza", new Vector3(0f, 3.15f, 4.32f), red.color, 1.1f, 4.0f);

        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CharacterController), typeof(OperationsRoomWalkController));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(-1.85f, 1.68f, -3.75f);
        cameraObject.transform.rotation = Quaternion.Euler(5f, 8f, 0f);
        var camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.01f, 0.025f, 0.04f);
        camera.fieldOfView = 64f;
        camera.nearClipPlane = 0.05f;
        camera.farClipPlane = 60f;
        var character = cameraObject.GetComponent<CharacterController>();
        character.height = 1.68f;
        character.radius = 0.23f;
        character.center = new Vector3(0f, -0.82f, 0f);
        character.skinWidth = 0.035f;
        character.stepOffset = 0.20f;
        character.slopeLimit = 45f;

        var lightObject = new GameObject("Luz_Direccional_Principal", typeof(Light));
        var directional = lightObject.GetComponent<Light>();
        directional.type = LightType.Directional;
        directional.color = new Color(0.82f, 0.88f, 0.94f);
        directional.intensity = 1.05f;
        directional.shadows = LightShadows.Soft;
        lightObject.transform.rotation = Quaternion.Euler(43f, -28f, 0f);

        var gameRoot = new GameObject("Scenario06_GameManager");
        var manager = gameRoot.AddComponent<GameManager>();
        manager.data = data;
        manager.mode = SimMode.Ataque;
        var actionPicker = gameRoot.AddComponent<ActionPicker>();
        var defenseControl = gameRoot.AddComponent<DefenseControl>();
        var planBuilder = gameRoot.AddComponent<PlanBuilder>();
        planBuilder.actionPicker = actionPicker;

        var display = room.AddComponent<OperationsRoomDisplay>();
        display.gameManager = manager;
        display.actionPicker = actionPicker;
        display.stationScreens = eventScreens;
        display.stationTextDisplays = eventScreenLabels;
        display.stationIndicators = eventIndicators;
        display.modeBeacon = beaconRenderer;
        display.wallDisplay = wallDisplay;

        var uiObject = new GameObject("Scenario06_UI");
        var ui = uiObject.AddComponent<IncidentAppUI>();
        ui.gameManager = manager;
        ui.actionPicker = actionPicker;
        ui.planBuilder = planBuilder;
        ui.defenseControl = defenseControl;
        ui.spatialMode3D = true;

        var environment = new GameObject("Luz_Ambiente_Alerta");
        AddLight(environment.transform, "Punto_Rojo", new Vector3(-4.5f, 3.6f, 2.7f), new Color(1f, 0.14f, 0.08f), 0.32f, 4.5f);
        AddLight(environment.transform, "Punto_Cian", new Vector3(0f, 3.8f, -0.2f), new Color(0.07f, 0.53f, 1f), 0.28f, 4.5f);
        AddLight(environment.transform, "Punto_Verde", new Vector3(4.5f, 3.6f, 2.7f), new Color(0.10f, 1f, 0.46f), 0.25f, 4.5f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true),
            new EditorBuildSettingsScene("Assets/Scenes/RespuestaARScene.unity", true)
        };
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeGameObject = room;
        Debug.Log("Sala 3D construida: cuatro estaciones de incidentes, centro SWIFT y controles de exploración.");
    }

    static void BuildRoomShell(Transform parent)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Piso_Grafito", new Vector3(0f, -0.16f, 0f), new Vector3(14f, 0.32f, 10f), floor);
        CreatePrimitive(parent, PrimitiveType.Cube, "Alfombra_Central_SOC", new Vector3(0f, 0.006f, -0.15f), new Vector3(7.2f, 0.018f, 6.7f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Pared_Fondo", new Vector3(0f, 2.25f, 5.15f), new Vector3(14f, 4.5f, 0.24f), wall);
        CreatePrimitive(parent, PrimitiveType.Cube, "Pared_Izquierda", new Vector3(-6.92f, 2.25f, 0f), new Vector3(0.24f, 4.5f, 10f), wall);
        CreatePrimitive(parent, PrimitiveType.Cube, "Pared_Derecha", new Vector3(6.92f, 2.25f, 0f), new Vector3(0.24f, 4.5f, 10f), wall);

        for (var i = -6; i <= 6; i++)
        {
            CreatePrimitive(parent, PrimitiveType.Cube, "Junta_Piso_X_" + i, new Vector3(i, 0.006f, 0f), new Vector3(0.018f, 0.012f, 9.6f), darkSteel);
            if (i % 2 == 0)
                CreatePrimitive(parent, PrimitiveType.Cube, "Junta_Piso_Z_" + i, new Vector3(0f, 0.007f, i * 0.72f), new Vector3(13.7f, 0.012f, 0.018f), darkSteel);
        }

        CreatePrimitive(parent, PrimitiveType.Cube, "Viga_Techo_Fondo", new Vector3(0f, 4.45f, 4.85f), new Vector3(13.8f, 0.18f, 0.4f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Viga_Techo_Lateral_I", new Vector3(-6.55f, 4.35f, 0f), new Vector3(0.3f, 0.22f, 9.6f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Viga_Techo_Lateral_D", new Vector3(6.55f, 4.35f, 0f), new Vector3(0.3f, 0.22f, 9.6f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Techo_Acústico_SOC", new Vector3(0f, 4.53f, 0f), new Vector3(14f, 0.20f, 10f), wall);
        for (var tileX = -1; tileX <= 1; tileX++)
            for (var tileZ = -1; tileZ <= 1; tileZ++)
                CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Acústico_Techo_" + tileX + "_" + tileZ,
                    new Vector3(tileX * 3.45f, 4.405f, tileZ * 3.25f), new Vector3(3.1f, 0.025f, 2.85f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Fondo", new Vector3(0f, 4.05f, 4.82f), new Vector3(12.8f, 0.055f, 0.035f), green);
        // Slim wall accents keep the SOC atmosphere without washing entire walls in neon.
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Izquierda", new Vector3(-6.78f, 3.88f, 0f), new Vector3(0.035f, 0.035f, 9.5f), blue);
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Derecha", new Vector3(6.78f, 3.88f, 0f), new Vector3(0.035f, 0.035f, 9.5f), green);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Acceso_I", new Vector3(-5.85f, 2.25f, -4.79f), new Vector3(1.7f, 1.35f, 0.09f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Acceso_D", new Vector3(5.85f, 2.25f, -4.79f), new Vector3(1.7f, 1.35f, 0.09f), darkSteel);
        AddText(parent, "SOC 24/7\nACCESO SEGURO", new Vector3(-5.85f, 2.28f, -4.735f), 0.060f, new Color(0.44f, 0.83f, 0.76f), 38, new Vector3(0f, 180f, 0f));
        AddText(parent, "CONTROL DE\nINCIDENTES", new Vector3(5.85f, 2.28f, -4.735f), 0.058f, new Color(0.86f, 0.72f, 0.47f), 38, new Vector3(0f, 180f, 0f));

        AddText(parent, "ACCESO CONTROLADO  ·  UNIDAD DE RESPUESTA", new Vector3(0f, 4.05f, -4.8f), 0.065f, new Color(0.35f, 0.91f, 0.65f), 46, new Vector3(0f, 180f, 0f));
        AddText(parent, "SIMULACIÓN EDUCATIVA  /  BANCO ANDINO", new Vector3(0f, 0.055f, -4.3f), 0.052f, new Color(0.54f, 0.72f, 0.82f), 42, new Vector3(90f, 0f, 0f));
    }

    static void BuildCommandWall(Transform parent, out TextMesh liveText)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Marco_Pantalla_Central", new Vector3(0f, 3.02f, 4.94f), new Vector3(8.1f, 2.08f, 0.22f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Pantalla_Centro_SWIFT", new Vector3(0f, 3.02f, 4.805f), new Vector3(7.78f, 1.76f, 0.035f), screen);
        CreatePrimitive(parent, PrimitiveType.Cube, "Borde_Pantalla_Superior", new Vector3(0f, 4.0f, 4.775f), new Vector3(7.8f, 0.035f, 0.04f), blue);
        CreatePrimitive(parent, PrimitiveType.Cube, "Borde_Pantalla_Inferior", new Vector3(0f, 2.06f, 4.775f), new Vector3(7.8f, 0.035f, 0.04f), green);

        AddText(parent, "CENTRO SWIFT  /  RESPUESTA A INCIDENTES", new Vector3(0f, 3.76f, 4.775f), 0.055f, new Color(0.62f, 0.89f, 1f), 58);
        liveText = AddText(parent, "VIE 05 FEB · 08:45\nIMPRESORA SWIFT APAGADA\nATAQUE 2016 · RESPUESTA TARDÍA", new Vector3(0f, 3.00f, 4.77f), 0.052f, new Color(1f, 0.72f, 0.56f), 44);
        AddText(parent, "ALERTAS  ·  EVIDENCIAS  ·  PROCEDIMIENTO", new Vector3(0f, 2.22f, 4.77f), 0.047f, new Color(0.45f, 0.94f, 0.69f), 42);

        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Evidencia_I", new Vector3(-4.75f, 2.94f, 4.89f), new Vector3(1.15f, 1.0f, 0.16f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Evidencia_D", new Vector3(4.75f, 2.94f, 4.89f), new Vector3(1.15f, 1.0f, 0.16f), darkSteel);
        AddText(parent, "4 PAGOS\nUS$81,01 M", new Vector3(-4.75f, 3.05f, 4.78f), 0.040f, new Color(0.96f, 0.77f, 0.36f), 46);
        AddText(parent, "CORTE 2026\nUS$66,4 M PEND.", new Vector3(4.75f, 3.05f, 4.78f), 0.034f, new Color(1f, 0.42f, 0.34f), 43);
    }

    static void BuildServerRacks(Transform parent)
    {
        for (var side = -1; side <= 1; side += 2)
        {
            for (var i = 0; i < 2; i++)
            {
                var z = 2.75f + i * 1.55f;
                var x = side * 6.2f;
                var prefix = (side < 0 ? "Rack_I_" : "Rack_D_") + (i + 1);
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Gabinete", new Vector3(x, 1.55f, z), new Vector3(0.82f, 2.82f, 0.88f), darkSteel);
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Puerta", new Vector3(x - side * 0.49f, 1.58f, z), new Vector3(0.055f, 2.77f, 0.82f), steel);
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Ventana", new Vector3(x - side * 0.53f, 1.58f, z), new Vector3(0.025f, 2.55f, 0.60f), screen);
                for (var row = 0; row < 8; row++)
                {
                    var y = 0.48f + row * 0.30f;
                    CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Bandeja_" + row, new Vector3(x - side * 0.56f, y, z), new Vector3(0.035f, 0.035f, 0.67f), steel);
                    var ledMaterial = (row + i) % 4 == 0 ? amber : ((row + i) % 3 == 0 ? red : green);
                    CreatePrimitive(parent, PrimitiveType.Sphere, prefix + "_LED_" + row, new Vector3(x - side * 0.59f, y + 0.055f, z - 0.25f), new Vector3(0.045f, 0.045f, 0.045f), ledMaterial);
                }
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Manija", new Vector3(x - side * 0.57f, 1.55f, z + 0.31f), new Vector3(0.025f, 0.52f, 0.045f), chrome);
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Placa_Identificacion",
                    new Vector3(x - side * 0.57f, 2.77f, z), new Vector3(0.035f, 0.14f, 0.62f), darkSteel);
                var rackLabel = AddText(parent, side < 0 ? "SWIFT / STORAGE" : "SOC / LOGS",
                    new Vector3(x - side * 0.595f, 2.77f, z), 0.022f, Color.white, 20);
                rackLabel.transform.localRotation = Quaternion.Euler(0f, side < 0 ? -90f : 90f, 0f);
            }
        }
    }

    static Renderer BuildStation(Transform parent, StationSpec spec, out TextMesh screenLabel, out Renderer statusIndicator)
    {
        var x = spec.position.x;
        var z = spec.position.z;
        var prefix = "PUESTO_" + (spec.index + 1).ToString("00");
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Alfombrilla", new Vector3(x, 0.012f, z), new Vector3(2.0f, 0.024f, 1.30f), fabric);
        var deskAsset = LoadImportedModel(DeskAssetPath);
        var monitorAsset = LoadImportedModel(MonitorAssetPath);
        Renderer monitorScreen;
        if (deskAsset != null)
            monitorScreen = BuildCC0DeskStation(parent, spec, prefix, deskAsset, monitorAsset, out screenLabel);
        else
        {
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tablero", new Vector3(x, 1.02f, z), new Vector3(2.10f, 0.13f, 1.25f), steel);
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Canto_Tablero", new Vector3(x, 0.947f, z), new Vector3(2.07f, 0.025f, 1.22f), darkSteel);
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Faldon", new Vector3(x, 0.77f, z + 0.12f), new Vector3(1.85f, 0.34f, 0.08f), darkSteel);
            for (var legX = -1; legX <= 1; legX += 2)
                for (var legZ = -1; legZ <= 1; legZ += 2)
                    CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Pata_" + legX + legZ, new Vector3(x + legX * 0.88f, 0.48f, z + legZ * 0.48f), new Vector3(0.075f, 0.88f, 0.075f), chrome);
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Cajonera", new Vector3(x - 0.68f, 0.78f, z + 0.34f), new Vector3(0.40f, 0.34f, 0.44f), darkSteel);
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Teclado_Base", new Vector3(x, 1.105f, z - 0.39f), new Vector3(0.50f, 0.026f, 0.18f), rubber);
            for (var row = 0; row < 5; row++)
                for (var key = 0; key < 14; key++)
                    CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tecla_" + row + "_" + key,
                        new Vector3(x - 0.21f + key * 0.031f, 1.124f, z - 0.452f + row * 0.031f),
                        new Vector3(0.025f, 0.008f, 0.024f), (row == 4 && key == 12) ? spec.accent : chrome);
            CreatePrimitive(parent, PrimitiveType.Capsule, prefix + "_Mouse", new Vector3(x + 0.55f, 1.125f, z - 0.38f),
                new Vector3(0.095f, 0.045f, 0.14f), rubber, new Vector3(90f, 0f, 0f));
            if (monitorAsset != null)
                monitorScreen = BuildDualMonitorStation(parent, spec, prefix, monitorAsset, out screenLabel);
            else
                monitorScreen = BuildProceduralMonitor(parent, spec, prefix, out screenLabel);
        }

        statusIndicator = CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Indicador_Lineal",
            new Vector3(x, deskAsset != null ? 0.70f : 0.94f, z - (deskAsset != null ? 0.395f : 0.64f)),
            new Vector3(1.65f, 0.025f, 0.018f), spec.accent).GetComponent<Renderer>();

        AddText(parent, "ESTACIÓN " + (spec.index + 1).ToString("00") + "  ·  " + spec.subtitle,
            new Vector3(x, deskAsset != null ? 0.70f : 0.77f, z - (deskAsset != null ? 0.43f : 0.12f)), 0.018f, spec.accent.color, 20);
        BuildErgonomicChair(parent, new Vector3(x, 0f, z - 1.05f), prefix + "_Silla_Analista");

        switch (spec.index)
        {
            case 0:
                BuildPrinterProp(parent, new Vector3(x - 0.73f, deskAsset != null ? 0.74f : 1.02f, z - 0.16f), spec.index);
                break;
            case 1:
                BuildAlertTerminal(parent, new Vector3(x - 0.73f, deskAsset != null ? 0.82f : 1.10f, z - 0.28f), spec.index);
                break;
            case 2:
                BuildFreezeRequest(parent, new Vector3(x - 0.30f, deskAsset != null ? 0.74f : 1.13f, z - 0.28f));
                BuildContactPhone(parent, new Vector3(x + 0.66f, deskAsset != null ? 0.74f : 1.02f, z - 0.28f), spec.index);
                break;
            default:
                BuildLateOrderClock(parent, new Vector3(x - 0.73f, deskAsset != null ? 0.74f : 1.13f, z - 0.28f), spec.index);
                break;
        }

        return monitorScreen;
    }

    static Renderer BuildCC0DeskStation(Transform parent, StationSpec spec, string prefix, GameObject deskAsset,
        GameObject monitorAsset, out TextMesh screenLabel)
    {
        var deskRoot = new GameObject(prefix + "_Escritorio_Oficina_CC0");
        deskRoot.transform.SetParent(parent, false);
        deskRoot.transform.localPosition = spec.position;
        deskRoot.transform.localScale = new Vector3(1.65f, 1f, 1.15f);
        var deskModel = PrefabUtility.InstantiatePrefab(deskAsset, deskRoot.transform) as GameObject;
        if (deskModel == null)
            deskModel = Object.Instantiate(deskAsset, deskRoot.transform);
        deskModel.name = "Escritorio_con_Monitor_Teclado_Mouse_Lámpara_CC0";
        deskModel.transform.localPosition = Vector3.zero;
        deskModel.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        deskModel.transform.localScale = Vector3.one;

        var deskBody = FindRendererStrict(deskModel.transform, "office-desk_mesh");
        if (deskBody != null)
            deskBody.sharedMaterial = DeskFurnitureMaterial(deskBody.sharedMaterial);

        var mainDisplay = FindRendererByName(deskModel.transform, "screen");
        if (mainDisplay == null)
        {
            Debug.LogWarning("El modelo de escritorio no contiene la malla de pantalla; se usará una estación de respaldo.");
            var fallback = BuildProceduralMonitor(parent, spec, prefix, out screenLabel);
            return fallback;
        }

        mainDisplay.sharedMaterial = screen;
        mainDisplay.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        mainDisplay.receiveShadows = true;
        var screenCollider = mainDisplay.GetComponent<BoxCollider>();
        if (screenCollider == null)
            screenCollider = mainDisplay.gameObject.AddComponent<BoxCollider>();
        screenCollider.center = Vector3.zero;
        screenCollider.size = new Vector3(2f, 1.08f, 0.08f);

        var target = mainDisplay.GetComponent<IncidentWorkstationScreen>();
        if (target == null)
            target = mainDisplay.gameObject.AddComponent<IncidentWorkstationScreen>();
        target.incidentIndex = spec.index;
        target.screenRenderer = mainDisplay;
        target.focusRenderer = mainDisplay;
        target.interactionPrompt = "△ / E  ·  REVISAR EVIDENCIA EN ESTA ESTACIÓN";

        var center = mainDisplay.bounds.center;
        var faceZ = mainDisplay.bounds.min.z - 0.002f;
        AddText(parent, "BANCO ANDINO  ·  SOC", new Vector3(center.x, center.y + 0.095f, faceZ), 0.0115f, spec.accent.color, 17);
        screenLabel = AddText(parent, spec.title, new Vector3(center.x, center.y + 0.010f, faceZ), 0.016f, Color.white, 18);
        AddText(parent, spec.date + "\n" + spec.subtitle, new Vector3(center.x, center.y - 0.085f, faceZ), 0.0105f, new Color(0.74f, 0.88f, 0.89f), 15);

        if (monitorAsset != null)
        {
            var rightX = center.x + 0.78f;
            var monitorBaseY = center.y - 0.298f * MonitorModelScale;
            var monitorBaseZ = faceZ + 0.048f * MonitorModelScale + 0.010f;
            CreateMonitorModel(parent, prefix + "_Monitor_Analítica", monitorAsset,
                new Vector3(rightX, monitorBaseY, monitorBaseZ), -1, null, out var analyticsDisplay);
            if (analyticsDisplay != null)
                analyticsDisplay.sharedMaterial = screen;
            AddText(parent, "CORRELACIÓN  ·  SIEM", new Vector3(rightX, center.y + 0.090f, faceZ), 0.011f, new Color(0.43f, 0.89f, 0.73f), 16);
            var heights = new[] { 0.052f, 0.078f, 0.060f, 0.132f, 0.092f, 0.154f };
            var colors = new[] { blue, green, green, amber, green, spec.accent };
            for (var i = 0; i < heights.Length; i++)
            {
                var barX = rightX - 0.16f + i * 0.064f;
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Grafico_SIEM_" + i,
                    new Vector3(barX, center.y - 0.012f + heights[i] * 0.5f, faceZ), new Vector3(0.032f, heights[i], 0.007f), colors[i]);
            }
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Grafico_Base",
                new Vector3(rightX, center.y - 0.015f, faceZ), new Vector3(0.42f, 0.006f, 0.007f), darkSteel);
            AddText(parent, "SWIFT  ·  LOGS  ·  EDR", new Vector3(rightX, center.y - 0.115f, faceZ), 0.0105f, new Color(0.74f, 0.88f, 0.89f), 15);
        }

        return mainDisplay;
    }

    static Renderer BuildDualMonitorStation(Transform parent, StationSpec spec, string prefix, GameObject monitorAsset, out TextMesh screenLabel)
    {
        var leftX = spec.position.x - 0.37f;
        var rightX = spec.position.x + 0.37f;
        var baseY = 1.02f;
        var baseZ = spec.position.z + 0.25f;
        var primaryScreen = CreateMonitorModel(parent, prefix + "_Monitor_Principal", monitorAsset,
            new Vector3(leftX, baseY, baseZ), spec.index, "△ / E  ·  REVISAR EVIDENCIA EN ESTA ESTACIÓN", out var primaryDisplay);
        CreateMonitorModel(parent, prefix + "_Monitor_Analítica", monitorAsset,
            new Vector3(rightX, baseY, baseZ), -1, null, out _);

        var centerY = baseY + 0.298f * MonitorModelScale;
        var faceZ = baseZ - 0.048f * MonitorModelScale - 0.010f;
        AddText(parent, "BANCO ANDINO  ·  SOC", new Vector3(leftX, centerY + 0.115f, faceZ), 0.0125f, spec.accent.color, 18);
        screenLabel = AddText(parent, spec.title, new Vector3(leftX, centerY + 0.015f, faceZ), 0.019f, Color.white, 20);
        AddText(parent, spec.date + "\n" + spec.subtitle, new Vector3(leftX, centerY - 0.105f, faceZ), 0.013f, new Color(0.74f, 0.88f, 0.89f), 17);

        AddText(parent, "CORRELACIÓN  ·  SIEM", new Vector3(rightX, centerY + 0.115f, faceZ), 0.012f, new Color(0.43f, 0.89f, 0.73f), 17);
        for (var i = 0; i < 6; i++)
        {
            var heights = new[] { 0.055f, 0.086f, 0.064f, 0.145f, 0.10f, 0.17f };
            var colors = new[] { blue, green, green, amber, green, spec.accent };
            var barX = rightX - 0.16f + i * 0.064f;
            var barY = centerY - 0.015f + heights[i] * 0.5f;
            CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Grafico_SIEM_" + i,
                new Vector3(barX, barY, faceZ - 0.004f), new Vector3(0.032f, heights[i], 0.007f), colors[i]);
        }
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Grafico_Base", new Vector3(rightX, centerY - 0.018f, faceZ - 0.004f),
            new Vector3(0.42f, 0.006f, 0.007f), darkSteel);
        AddText(parent, "SWIFT  ·  LOGS  ·  EDR", new Vector3(rightX, centerY - 0.13f, faceZ), 0.012f, new Color(0.74f, 0.88f, 0.89f), 16);
        return primaryDisplay;
    }

    static Renderer BuildProceduralMonitor(Transform parent, StationSpec spec, string prefix, out TextMesh screenLabel)
    {
        var x = spec.position.x;
        var z = spec.position.z;
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Monitor_Carcasa", new Vector3(x, 1.83f, z + 0.28f), new Vector3(1.40f, 0.82f, 0.13f), darkSteel);
        var monitor = CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Monitor_Pantalla", new Vector3(x, 1.83f, z + 0.205f), new Vector3(1.27f, 0.68f, 0.025f), screen);
        var interaction = monitor.AddComponent<IncidentWorkstationScreen>();
        interaction.incidentIndex = spec.index;
        interaction.screenRenderer = monitor.GetComponent<Renderer>();
        interaction.focusRenderer = interaction.screenRenderer;
        interaction.interactionPrompt = "△ / E  ·  REVISAR EVIDENCIA EN ESTA ESTACIÓN";
        AddText(parent, "BANCO ANDINO  ·  SOC", new Vector3(x, 2.065f, z + 0.145f), 0.020f, spec.accent.color, 23);
        screenLabel = AddText(parent, spec.title, new Vector3(x, 1.835f, z + 0.145f), 0.024f, Color.white, 27);
        AddText(parent, spec.date + "\n" + spec.subtitle, new Vector3(x, 1.625f, z + 0.145f), 0.017f, new Color(0.67f, 0.83f, 0.84f), 20);
        return monitor.GetComponent<Renderer>();
    }

    static GameObject CreateMonitorModel(Transform parent, string name, GameObject monitorAsset, Vector3 position,
        int incidentIndex, string prompt, out Renderer displayRenderer)
    {
        var root = new GameObject(name);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = position;
        root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        root.transform.localScale = Vector3.one * MonitorModelScale;
        var model = PrefabUtility.InstantiatePrefab(monitorAsset, root.transform) as GameObject;
        if (model == null)
            model = Object.Instantiate(monitorAsset, root.transform);
        model.name = "Modelo_27_pulgadas_CC0";
        model.transform.localPosition = Vector3.zero;
        model.transform.localRotation = Quaternion.identity;
        model.transform.localScale = Vector3.one;
        displayRenderer = FindRendererByName(model.transform, "screen") ?? FindRendererByName(model.transform, "display");
        if (displayRenderer != null)
            displayRenderer.sharedMaterial = screen;
        if (incidentIndex >= 0)
        {
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.235f, 0f);
            collider.size = new Vector3(0.62f, 0.47f, 0.14f);
            var target = root.AddComponent<IncidentWorkstationScreen>();
            target.incidentIndex = incidentIndex;
            target.screenRenderer = displayRenderer;
            target.focusRenderer = displayRenderer;
            target.interactionPrompt = prompt;
        }
        return root;
    }

    static Renderer FindRendererByName(Transform root, string namePart)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        for (var i = 0; i < renderers.Length; i++)
            if (renderers[i].name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return renderers[i];
        return renderers.Length > 0 ? renderers[0] : null;
    }

    static Renderer FindRendererStrict(Transform root, string namePart)
    {
        var renderers = root.GetComponentsInChildren<Renderer>(true);
        for (var i = 0; i < renderers.Length; i++)
            if (renderers[i].name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0 ||
                renderers[i].gameObject.name.IndexOf(namePart, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return renderers[i];
        return null;
    }

    static void BuildPrinterProp(Transform parent, Vector3 p, int incidentIndex)
    {
        var printerAsset = LoadImportedModel(PrinterAssetPath);
        if (printerAsset != null)
        {
            var root = new GameObject("Impresora_SWIFT_CC0_Interactiva");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = p;
            root.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var model = PrefabUtility.InstantiatePrefab(printerAsset, root.transform) as GameObject;
            if (model == null)
                model = Object.Instantiate(printerAsset, root.transform);
            model.name = "Modelo_Impresora_Láser";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.12f, 0f);
            collider.size = new Vector3(0.42f, 0.24f, 0.36f);
            ConfigureTarget(root, incidentIndex, "△ / E  ·  INSPECCIONAR IMPRESORA SWIFT Y REGISTRAR LA PRIMERA SEÑAL",
                FindRendererByName(model.transform, "printer_screen"));
            CreatePrimitive(parent, PrimitiveType.Cube, "LED_Impresora_SWIFT_Apagada", p + new Vector3(0.18f, 0.19f, -0.16f),
                new Vector3(0.038f, 0.022f, 0.014f), red);
            return;
        }

        var basePrinter = CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_SWIFT_Base", p + new Vector3(0f, 0.12f, 0f), new Vector3(0.50f, 0.22f, 0.38f), steel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_SWIFT_Tapa", p + new Vector3(0f, 0.25f, 0.03f), new Vector3(0.46f, 0.06f, 0.34f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_Bandeja", p + new Vector3(0f, 0.03f, 0.25f), new Vector3(0.38f, 0.025f, 0.14f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Papel_Sin_Imprimir", p + new Vector3(0f, 0.075f, 0.27f), new Vector3(0.22f, 0.01f, 0.08f), paper);
        CreatePrimitive(parent, PrimitiveType.Sphere, "LED_Impresora_Apagada", p + new Vector3(0.18f, 0.16f, -0.195f), new Vector3(0.04f, 0.04f, 0.025f), red);
        ConfigureTarget(basePrinter, incidentIndex, "△ / E  ·  INSPECCIONAR IMPRESORA SWIFT Y REGISTRAR LA PRIMERA SEÑAL", basePrinter.GetComponent<Renderer>());
        AddText(parent, "SWIFT", p + new Vector3(0f, 0.16f, -0.205f), 0.021f, new Color(0.80f, 0.89f, 0.94f), 28);
    }

    static void BuildAlertTerminal(Transform parent, Vector3 p, int incidentIndex)
    {
        var terminal = CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Archivo_Carcasa", p + new Vector3(0f, 0.22f, 0f), new Vector3(0.58f, 0.36f, 0.13f), darkSteel);
        var terminalScreen = CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Archivo_Pantalla", p + new Vector3(0f, 0.23f, -0.075f), new Vector3(0.50f, 0.27f, 0.018f), screen);
        CreatePrimitive(parent, PrimitiveType.Cube, "Alerta_Archivo_Faltante", p + new Vector3(0f, 0.24f, -0.088f), new Vector3(0.42f, 0.075f, 0.008f), red);
        AddText(parent, "FILE MISSING / CHANGED", p + new Vector3(0f, 0.24f, -0.096f), 0.016f, Color.white, 22);
        CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Base", p + new Vector3(0f, 0.02f, -0.02f), new Vector3(0.34f, 0.045f, 0.32f), steel);
        ConfigureTarget(terminal, incidentIndex, "△ / E  ·  AISLAR EL TERMINAL Y PRESERVAR REGISTROS", terminalScreen.GetComponent<Renderer>());
        ConfigureTarget(terminalScreen, incidentIndex, "△ / E  ·  AISLAR EL TERMINAL Y PRESERVAR REGISTROS", terminalScreen.GetComponent<Renderer>());
    }

    static void BuildFreezeRequest(Transform parent, Vector3 p)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Congelamiento", p + new Vector3(0f, 0.06f, 0.06f), new Vector3(0.55f, 0.025f, 0.42f), paper);
        CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Cabecera", p + new Vector3(0f, 0.078f, -0.11f), new Vector3(0.48f, 0.018f, 0.06f), blue);
        for (var i = 0; i < 4; i++)
            CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Linea_" + i, p + new Vector3(0f, 0.079f, -0.04f + i * 0.055f), new Vector3(0.40f - i * 0.035f, 0.012f, 0.012f), steel);
        CreatePrimitive(parent, PrimitiveType.Cylinder, "Sello_Sin_Acuse", p + new Vector3(0.19f, 0.10f, 0.16f), new Vector3(0.10f, 0.018f, 0.10f), amber);
        AddText(parent, "SIN ACUSE", p + new Vector3(0.19f, 0.115f, 0.16f), 0.017f, darkSteel.color, 26, new Vector3(90f, 0f, 0f));
    }

    static void BuildContactPhone(Transform parent, Vector3 p, int incidentIndex)
    {
        var phoneAsset = LoadImportedModel(PhoneAssetPath);
        if (phoneAsset != null)
        {
            var root = new GameObject("Telefono_24_7_Modelo_CC0_Interactivo");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = p;
            root.transform.localRotation = Quaternion.identity;
            var model = PrefabUtility.InstantiatePrefab(phoneAsset, root.transform) as GameObject;
            if (model == null)
                model = Object.Instantiate(phoneAsset, root.transform);
            model.name = "Teléfono_IP_de_oficina_con_teclado_y_auricular";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            var phoneScreen = FindRendererByName(model.transform, "phone_screen");
            if (phoneScreen != null)
                phoneScreen.sharedMaterial = screen;
            var collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.05f, 0f);
            collider.size = new Vector3(0.29f, 0.12f, 0.27f);
            ConfigureTarget(root, incidentIndex, "△ / E  ·  LLAMAR AL CANAL 24/7 Y CONFIRMAR EL ACUSE", phoneScreen);
            return;
        }

        var phoneBase = CreatePrimitive(parent, PrimitiveType.Cube, "Telefono_24_7_Base", p + new Vector3(0f, 0.055f, 0f),
            new Vector3(0.34f, 0.075f, 0.25f), rubber);
        CreatePrimitive(parent, PrimitiveType.Cube, "Telefono_24_7_Pantalla", p + new Vector3(0f, 0.096f, -0.07f),
            new Vector3(0.19f, 0.018f, 0.065f), screen);
        AddText(parent, "24/7", p + new Vector3(0f, 0.108f, -0.07f), 0.010f, green.color, 16, new Vector3(90f, 0f, 0f));
        for (var row = 0; row < 3; row++)
            for (var key = 0; key < 3; key++)
                CreatePrimitive(parent, PrimitiveType.Cube, "Telefono_Tecla_" + row + "_" + key,
                    p + new Vector3(-0.064f + key * 0.064f, 0.103f, 0.005f + row * 0.045f),
                    new Vector3(0.036f, 0.014f, 0.025f), row == 0 && key == 2 ? green : chrome);
        var handset = CreatePrimitive(parent, PrimitiveType.Capsule, "Telefono_Auricular", p + new Vector3(0f, 0.17f, 0.07f),
            new Vector3(0.23f, 0.035f, 0.035f), darkSteel, new Vector3(0f, 0f, 90f));
        ConfigureTarget(phoneBase, incidentIndex, "△ / E  ·  LLAMAR AL CANAL 24/7 Y CONFIRMAR EL ACUSE", phoneBase.GetComponent<Renderer>());
        ConfigureTarget(handset, incidentIndex, "△ / E  ·  LLAMAR AL CANAL 24/7 Y CONFIRMAR EL ACUSE", handset.GetComponent<Renderer>());
    }

    static void BuildLateOrderClock(Transform parent, Vector3 p, int incidentIndex)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Reloj_Digital_Carcasa", p + new Vector3(-0.18f, 0.10f, 0.03f), new Vector3(0.42f, 0.22f, 0.13f), darkSteel);
        var clockScreen = CreatePrimitive(parent, PrimitiveType.Cube, "Reloj_Digital_Pantalla", p + new Vector3(-0.18f, 0.11f, -0.041f), new Vector3(0.34f, 0.13f, 0.012f), screen);
        AddText(parent, "09:11", p + new Vector3(-0.18f, 0.11f, -0.049f), 0.022f, new Color(1f, 0.36f, 0.30f), 30);
        var transfer = CreatePrimitive(parent, PrimitiveType.Cube, "Alerta_Orden_SWIFT_Interactiva", p + new Vector3(0.36f, 0.12f, 0.03f), new Vector3(0.36f, 0.20f, 0.24f), amber);
        CreatePrimitive(parent, PrimitiveType.Cube, "Alerta_Orden_SWIFT_Pantalla", p + new Vector3(0.36f, 0.13f, -0.095f), new Vector3(0.29f, 0.12f, 0.012f), screen);
        AddText(parent, "ORDEN TARDÍA", p + new Vector3(0.36f, 0.13f, -0.103f), 0.008f, Color.white, 13);
        CreatePrimitive(parent, PrimitiveType.Cube, "LED_Transferencia", p + new Vector3(0.36f, 0.235f, -0.102f), new Vector3(0.075f, 0.014f, 0.014f), red);
        ConfigureTarget(transfer, incidentIndex, "△ / E  ·  CONCILIAR MENSAJES SWIFT Y SOLICITAR RECALL", clockScreen.GetComponent<Renderer>());
    }

    static void ConfigureTarget(GameObject targetObject, int incidentIndex, string prompt, Renderer focusRenderer)
    {
        var target = targetObject.GetComponent<IncidentWorkstationScreen>();
        if (target == null)
            target = targetObject.AddComponent<IncidentWorkstationScreen>();
        target.incidentIndex = incidentIndex;
        target.screenRenderer = focusRenderer;
        target.focusRenderer = focusRenderer;
        target.interactionPrompt = prompt;
    }

    static void BuildCenterConsole(Transform parent)
    {
        var deskAsset = LoadImportedModel(DeskAssetPath);
        if (deskAsset != null)
        {
            var root = new GameObject("Consola_Respuesta_SOC_24_7_Escritorio_CC0");
            root.transform.SetParent(parent, false);
            // Pull the command desk back into the room and slim it down to keep a clear route
            // from the entrance to the four analyst stations.
            root.transform.localPosition = new Vector3(0f, 0f, -1.12f);
            root.transform.localScale = new Vector3(1.10f, 1f, 0.95f);
            var model = PrefabUtility.InstantiatePrefab(deskAsset, root.transform) as GameObject;
            if (model == null)
                model = Object.Instantiate(deskAsset, root.transform);
            model.name = "Puesto_de_mando_con_monitor_teclado_mouse_lámpara_y_taza_CC0";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            var deskBody = FindRendererStrict(model.transform, "office-desk_mesh");
            if (deskBody != null)
                deskBody.sharedMaterial = DeskFurnitureMaterial(deskBody.sharedMaterial);
            var display = FindRendererByName(model.transform, "screen");
            if (display != null)
            {
                display.sharedMaterial = screen;
                var collider = display.gameObject.AddComponent<BoxCollider>();
                collider.size = new Vector3(2f, 1.08f, 0.08f);
                ConfigureTarget(display.gameObject, 2, "△ / E  ·  ABRIR EL TERMINAL DE RESPUESTA SOC 24/7", display);
                var center = display.bounds.center;
                var front = display.bounds.min.z - 0.002f;
                AddText(parent, "SOC 24/7  ·  RESPUESTA", new Vector3(center.x, center.y + 0.035f, front), 0.013f, new Color(0.43f, 0.89f, 0.73f), 18);
                AddText(parent, "CANAL DE GUARDIA  ·  ALERTAS ACTIVAS", new Vector3(center.x, center.y - 0.045f, front), 0.009f, Color.white, 13);
            }
            CreatePrimitive(parent, PrimitiveType.Cube, "Placa_Consola_Respuesta", new Vector3(0f, 0.69f, -1.46f), new Vector3(1.12f, 0.15f, 0.028f), darkSteel);
            CreatePrimitive(parent, PrimitiveType.Cube, "Placa_Consola_Respuesta_LED", new Vector3(-0.50f, 0.69f, -1.48f), new Vector3(0.035f, 0.12f, 0.012f), green);
            AddText(parent, "SOC 24/7  ·  RESPUESTA", new Vector3(0f, 0.69f, -1.48f), 0.014f, new Color(0.43f, 0.89f, 0.73f), 19);
            BuildContactPhone(parent, new Vector3(0.48f, 0.74f, -1.30f), 2);
            return;
        }

        CreatePrimitive(parent, PrimitiveType.Cube, "Consola_Central_Base", new Vector3(0f, 0.69f, -1.72f), new Vector3(2.7f, 0.16f, 0.78f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Consola_Central_Cubierta", new Vector3(0f, 0.80f, -1.72f), new Vector3(2.5f, 0.08f, 0.68f), steel);
        for (var i = -2; i <= 2; i++)
        {
            var x = i * 0.42f;
            CreatePrimitive(parent, PrimitiveType.Cube, "Tecla_Consola_" + i, new Vector3(x, 0.86f, -1.91f), new Vector3(0.28f, 0.025f, 0.14f), (i == 0 ? green : blue));
        }
        AddText(parent, "SOC 24/7  ·  RESPUESTA", new Vector3(0f, 0.69f, -2.12f), 0.018f, new Color(0.43f, 0.89f, 0.73f), 22);
    }

    /// <summary>Uses a licensed, detailed ergonomic chair model, with a primitive fallback for offline imports.</summary>
    static void BuildErgonomicChair(Transform parent, Vector3 p, string name)
    {
        var chairAsset = LoadImportedModel(ChairAssetPath);
        if (chairAsset != null)
        {
            var chairRoot = new GameObject(name + "_Modelo_CC0");
            chairRoot.transform.SetParent(parent, false);
            chairRoot.transform.localPosition = p;
            chairRoot.transform.localRotation = Quaternion.identity;
            var model = PrefabUtility.InstantiatePrefab(chairAsset, chairRoot.transform) as GameObject;
            if (model == null)
                model = Object.Instantiate(chairAsset, chairRoot.transform);
            model.name = "Silla_Ergonómica_Malla_Negra";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;
            model.transform.localScale = Vector3.one;
            var collider = chairRoot.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 0.565f, 0f);
            collider.size = new Vector3(0.65f, 1.13f, 0.67f);
            return;
        }

        CreatePrimitive(parent, PrimitiveType.Cube, name + "_Asiento_Bastidor", p + new Vector3(0f, 0.56f, 0.01f), new Vector3(0.70f, 0.16f, 0.60f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Capsule, name + "_Asiento_Cojin", p + new Vector3(0f, 0.64f, 0f), new Vector3(0.31f, 0.045f, 0.245f), fabric);
        CreatePrimitive(parent, PrimitiveType.Cube, name + "_Respaldo_Estructura", p + new Vector3(0f, 1.10f, -0.245f), new Vector3(0.68f, 0.84f, 0.15f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, name + "_Respaldo_Cojin", p + new Vector3(0f, 1.10f, -0.335f), new Vector3(0.56f, 0.66f, 0.07f), fabric);
        CreatePrimitive(parent, PrimitiveType.Capsule, name + "_Apoyo_Lumbar", p + new Vector3(0f, 0.93f, -0.38f), new Vector3(0.22f, 0.055f, 0.045f), fabric);
        CreatePrimitive(parent, PrimitiveType.Capsule, name + "_Cabezal", p + new Vector3(0f, 1.60f, -0.31f), new Vector3(0.21f, 0.075f, 0.055f), fabric);
        CreatePrimitive(parent, PrimitiveType.Cube, name + "_Soporte_Respaldo", p + new Vector3(0f, 0.86f, -0.07f), new Vector3(0.08f, 0.64f, 0.075f), chrome);

        for (var side = -1; side <= 1; side += 2)
        {
            var armX = side * 0.40f;
            CreatePrimitive(parent, PrimitiveType.Cube, name + "_Brazo_Post_" + side, p + new Vector3(armX, 0.78f, 0.055f), new Vector3(0.055f, 0.33f, 0.075f), chrome);
            CreatePrimitive(parent, PrimitiveType.Sphere, name + "_Brazo_Apoyo_" + side, p + new Vector3(armX, 0.96f, 0.075f), new Vector3(0.15f, 0.055f, 0.34f), rubber);
        }

        CreatePrimitive(parent, PrimitiveType.Cylinder, name + "_Elevador_Gas", p + new Vector3(0f, 0.30f, -0.015f), new Vector3(0.075f, 0.28f, 0.075f), chrome);
        CreatePrimitive(parent, PrimitiveType.Cylinder, name + "_Buje_Base", p + new Vector3(0f, 0.145f, -0.015f), new Vector3(0.19f, 0.055f, 0.19f), darkSteel);
        for (var spoke = 0; spoke < 5; spoke++)
        {
            var angle = spoke * 72f;
            var radians = angle * Mathf.Deg2Rad;
            var direction = new Vector3(Mathf.Sin(radians), 0f, Mathf.Cos(radians));
            CreatePrimitive(parent, PrimitiveType.Cube, name + "_Pata_Rueda_" + spoke,
                p + new Vector3(direction.x * 0.31f, 0.12f, direction.z * 0.31f),
                new Vector3(0.085f, 0.075f, 0.64f), chrome, new Vector3(0f, angle, 0f));
            var wheelPosition = p + new Vector3(direction.x * 0.61f, 0.085f, direction.z * 0.61f);
            CreatePrimitive(parent, PrimitiveType.Sphere, name + "_Rueda_" + spoke, wheelPosition,
                new Vector3(0.16f, 0.14f, 0.11f), rubber);
            CreatePrimitive(parent, PrimitiveType.Cylinder, name + "_Eje_Rueda_" + spoke, wheelPosition,
                new Vector3(0.04f, 0.075f, 0.04f), chrome, new Vector3(90f, angle, 0f));
        }
    }

    static void BuildCeilingLights(Transform parent)
    {
        var positions = new[] { -4.5f, -1.5f, 1.5f, 4.5f };
        for (var i = 0; i < positions.Length; i++)
        {
            CreatePrimitive(parent, PrimitiveType.Cube, "Panel_LED_Techo_" + i, new Vector3(positions[i], 4.12f, 0.45f), new Vector3(1.8f, 0.07f, 0.30f), white);
            AddLight(parent, "Luz_Techo_" + i, new Vector3(positions[i], 3.95f, 0.45f), new Color(0.70f, 0.82f, 0.92f), 1.0f, 5.0f);
        }
    }

    static GameObject CreatePrimitive(Transform parent, PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material, Vector3? rotation = null)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        if (rotation.HasValue)
            go.transform.localRotation = Quaternion.Euler(rotation.Value);
        var renderer = go.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;
        return go;
    }

    static GameObject LoadImportedModel(string assetPath)
    {
        var mainAsset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (mainAsset == null && AssetDatabase.GetMainAssetTypeAtPath(assetPath) == typeof(DefaultAsset))
        {
            // Unity may retain the generic importer metadata that was assigned
            // before glTFast finished registering its ScriptedImporter.
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            mainAsset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        }
        if (mainAsset != null)
            return mainAsset;

        // glTFast can expose the scene root as an imported subasset in some
        // Unity versions. Search the complete import result before falling back
        // to the built-in procedural model.
        var importedAssets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        for (var i = 0; i < importedAssets.Length; i++)
            if (importedAssets[i] is GameObject importedGameObject)
                return importedGameObject;

        var mainObject = AssetDatabase.LoadMainAssetAtPath(assetPath);
        Debug.LogWarning("No se pudo cargar el modelo 3D importado: " + assetPath +
            ". Tipo principal: " + AssetDatabase.GetMainAssetTypeAtPath(assetPath) +
            ". Objeto principal: " + (mainObject == null ? "null" : mainObject.GetType().FullName + "/" + mainObject.name) +
            ". Subactivos: " + importedAssets.Length + ". Se usará el modelo de respaldo.");
        return null;
    }

    static TextMesh AddText(Transform parent, string value, Vector3 position, float characterSize, Color color, int fontSize, Vector3? eulerRotation = null)
    {
        var go = new GameObject("Texto_" + value.Replace('\n', '_').Replace('/', '_').Replace(' ', '_'));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.Euler(eulerRotation ?? Vector3.zero);
        var mesh = go.AddComponent<TextMesh>();
        mesh.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        mesh.text = value;
        mesh.fontSize = fontSize;
        mesh.characterSize = characterSize;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        mesh.richText = false;
        mesh.lineSpacing = 1.15f;
        var renderer = go.GetComponent<MeshRenderer>();
        var material = WorldTextMaterial(mesh.font);
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }
        return mesh;
    }

    static Material WorldTextMaterial(Font font)
    {
        if (worldTextMaterial != null)
            return worldTextMaterial;

        var shader = Shader.Find("BancoAndino/WorldTextDepth");
        if (shader == null)
            return font != null ? font.material : null;

        var path = MaterialFolder + "/MAT_3D_TextoConProfundidad.mat";
        worldTextMaterial = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (worldTextMaterial == null)
        {
            worldTextMaterial = new Material(shader);
            AssetDatabase.CreateAsset(worldTextMaterial, path);
        }
        worldTextMaterial.shader = shader;
        if (font != null && font.material != null)
            worldTextMaterial.SetTexture("_MainTex", font.material.mainTexture);
        if (worldTextMaterial.HasProperty("_Color"))
            worldTextMaterial.SetColor("_Color", Color.white);
        EditorUtility.SetDirty(worldTextMaterial);
        return worldTextMaterial;
    }

    static void AddLight(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
    {
        var go = new GameObject(name, typeof(Light));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        var light = go.GetComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
    }

    static void EnsureMaterialFolder()
    {
        if (!AssetDatabase.IsValidFolder(MaterialFolder))
            AssetDatabase.CreateFolder("Assets", "Materials3D");
    }

    static void CreateMaterials()
    {
        wall = MaterialAsset("MAT_3D_Pared", new Color(0.065f, 0.10f, 0.14f), new Color(0.008f, 0.02f, 0.035f), 0.30f);
        floor = MaterialAsset("MAT_3D_Piso", new Color(0.075f, 0.105f, 0.12f), Color.black, 0.62f);
        steel = MaterialAsset("MAT_3D_Acero", new Color(0.31f, 0.39f, 0.44f), Color.black, 0.72f);
        darkSteel = MaterialAsset("MAT_3D_AceroOscuro", new Color(0.055f, 0.08f, 0.10f), new Color(0.01f, 0.025f, 0.035f), 0.62f);
        screen = MaterialAsset("MAT_3D_Pantalla", new Color(0.012f, 0.035f, 0.048f), new Color(0.018f, 0.10f, 0.13f), 0.22f);
        glass = MaterialAsset("MAT_3D_Cristal", new Color(0.025f, 0.08f, 0.10f), new Color(0.015f, 0.06f, 0.07f), 0.18f);
        paper = MaterialAsset("MAT_3D_Papel", new Color(0.82f, 0.88f, 0.86f), Color.black, 0.12f);
        red = MaterialAsset("MAT_3D_Alerta", new Color(0.92f, 0.20f, 0.15f), new Color(0.55f, 0.045f, 0.02f), 0.22f);
        amber = MaterialAsset("MAT_3D_Advertencia", new Color(1f, 0.61f, 0.13f), new Color(0.52f, 0.20f, 0.02f), 0.18f);
        blue = MaterialAsset("MAT_3D_Enlace", new Color(0.16f, 0.52f, 0.84f), new Color(0.035f, 0.18f, 0.48f), 0.2f);
        green = MaterialAsset("MAT_3D_Seguro", new Color(0.13f, 0.80f, 0.42f), new Color(0.02f, 0.34f, 0.13f), 0.2f);
        white = MaterialAsset("MAT_3D_LuzTexto", new Color(0.78f, 0.90f, 0.91f), new Color(0.10f, 0.22f, 0.24f), 0.15f);
        fabric = MaterialAsset("MAT_3D_Tapiz_Silla", new Color(0.13f, 0.20f, 0.25f), new Color(0.005f, 0.012f, 0.018f), 0.08f);
        chrome = MaterialAsset("MAT_3D_Cromo", new Color(0.52f, 0.60f, 0.64f), Color.black, 0.82f);
        rubber = MaterialAsset("MAT_3D_Goma", new Color(0.025f, 0.038f, 0.045f), Color.black, 0.02f);
    }

    static Material MaterialAsset(string name, Color color, Color emission, float metallic)
    {
        var path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            var shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Lit");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        material.SetFloat("_Metallic", metallic);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", emission);
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material DeskFurnitureMaterial(Material source)
    {
        const string path = MaterialFolder + "/MAT_3D_MuebleSOC.mat";
        if (deskFurniture == null)
            deskFurniture = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (deskFurniture == null)
        {
            if (source == null)
                return steel;
            deskFurniture = new Material(source);
            deskFurniture.name = "MAT_3D_MuebleSOC";
            AssetDatabase.CreateAsset(deskFurniture, path);
        }
        var tint = new Color(0.25f, 0.36f, 0.45f, 1f);
        if (deskFurniture != null && deskFurniture.HasProperty("_BaseColor"))
            deskFurniture.SetColor("_BaseColor", tint);
        if (deskFurniture != null && deskFurniture.HasProperty("_Color"))
            deskFurniture.SetColor("_Color", tint);
        if (deskFurniture != null && deskFurniture.HasProperty("baseColorFactor"))
            deskFurniture.SetColor("baseColorFactor", tint);
        if (deskFurniture != null)
            EditorUtility.SetDirty(deskFurniture);
        return deskFurniture != null ? deskFurniture : steel;
    }

    readonly struct StationSpec
    {
        public readonly string date;
        public readonly string title;
        public readonly string subtitle;
        public readonly Vector3 position;
        public readonly Material accent;
        public readonly int index;

        public StationSpec(string date, string title, string subtitle, Vector3 position, Material accent, int index)
        {
            this.date = date;
            this.title = title;
            this.subtitle = subtitle;
            this.position = position;
            this.accent = accent;
            this.index = index;
        }
    }
}
