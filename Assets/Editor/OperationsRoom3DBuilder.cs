using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class OperationsRoom3DBuilder
{
    public const string ScenePath = "Assets/Scenes/CentroOperaciones3D.unity";
    const string MaterialFolder = "Assets/Materials3D";

    static Material wall;
    static Material floor;
    static Material steel;
    static Material darkSteel;
    static Material screen;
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
        var stations = new[]
        {
            new StationSpec("VIE 05 · 08:45", "IMPRESORA SWIFT APAGADA", "SEÑAL SIN ESCALAR", new Vector3(-4.35f, 0f, 2.10f), red, 0),
            new StationSpec("SÁB 06 · HORA NO INDICADA", "ARCHIVO FALTANTE O CAMBIADO", "INTEGRIDAD DE ARCHIVOS", new Vector3(-1.45f, 0f, 1.40f), amber, 1),
            new StationSpec("LUN 08 · FERIADO", "SOLICITUD SIN ACUSE", "CONFIRMACIÓN PENDIENTE", new Vector3(1.45f, 0f, 1.40f), blue, 2),
            new StationSpec("MAR 09 · 09:11", "LECTURA TARDÍA", "FONDOS EN MOVIMIENTO", new Vector3(4.35f, 0f, 2.10f), red, 3)
        };

        for (var i = 0; i < stations.Length; i++)
            eventScreens[i] = BuildStation(room.transform, stations[i], out eventScreenLabels[i]);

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
        display.stationScreens = eventScreens;
        display.stationTextDisplays = eventScreenLabels;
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
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Fondo", new Vector3(0f, 4.05f, 4.82f), new Vector3(12.8f, 0.055f, 0.035f), green);
        // Slim wall accents keep the SOC atmosphere without washing entire walls in neon.
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Izquierda", new Vector3(-6.78f, 3.88f, 0f), new Vector3(0.035f, 0.035f, 9.5f), blue);
        CreatePrimitive(parent, PrimitiveType.Cube, "Franja_Luz_Derecha", new Vector3(6.78f, 3.88f, 0f), new Vector3(0.035f, 0.035f, 9.5f), green);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Acceso_I", new Vector3(-5.85f, 2.25f, -4.79f), new Vector3(1.7f, 1.35f, 0.09f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Acceso_D", new Vector3(5.85f, 2.25f, -4.79f), new Vector3(1.7f, 1.35f, 0.09f), darkSteel);
        AddText(parent, "SOC 24/7\nACCESO SEGURO", new Vector3(-5.85f, 2.28f, -4.735f), 0.060f, new Color(0.44f, 0.83f, 0.76f), 38);
        AddText(parent, "CONTROL DE\nINCIDENTES", new Vector3(5.85f, 2.28f, -4.735f), 0.058f, new Color(0.86f, 0.72f, 0.47f), 38);

        AddText(parent, "ACCESO CONTROLADO  ·  UNIDAD DE RESPUESTA", new Vector3(0f, 4.05f, -4.8f), 0.065f, new Color(0.35f, 0.91f, 0.65f), 46);
        AddText(parent, "SIMULACIÓN EDUCATIVA  /  BANCO ANDINO", new Vector3(0f, 0.055f, -4.3f), 0.052f, new Color(0.54f, 0.72f, 0.82f), 42);
    }

    static void BuildCommandWall(Transform parent, out TextMesh liveText)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Marco_Pantalla_Central", new Vector3(0f, 3.02f, 4.94f), new Vector3(8.1f, 2.08f, 0.22f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Pantalla_Centro_SWIFT", new Vector3(0f, 3.02f, 4.805f), new Vector3(7.78f, 1.76f, 0.035f), screen);
        CreatePrimitive(parent, PrimitiveType.Cube, "Borde_Pantalla_Superior", new Vector3(0f, 4.0f, 4.775f), new Vector3(7.8f, 0.035f, 0.04f), blue);
        CreatePrimitive(parent, PrimitiveType.Cube, "Borde_Pantalla_Inferior", new Vector3(0f, 2.06f, 4.775f), new Vector3(7.8f, 0.035f, 0.04f), green);

        AddText(parent, "CENTRO SWIFT  /  RESPUESTA A INCIDENTES", new Vector3(0f, 3.76f, 4.775f), 0.075f, new Color(0.62f, 0.89f, 1f), 58);
        liveText = AddText(parent, "VIE 05 FEB · 08:45\nIMPRESORA SWIFT APAGADA\nATAQUE 2016 · RESPUESTA TARDÍA", new Vector3(0f, 3.00f, 4.77f), 0.052f, new Color(1f, 0.72f, 0.56f), 44);
        AddText(parent, "ALERTAS  ·  EVIDENCIAS  ·  PROCEDIMIENTO", new Vector3(0f, 2.22f, 4.77f), 0.055f, new Color(0.45f, 0.94f, 0.69f), 42);

        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Evidencia_I", new Vector3(-4.92f, 2.94f, 4.89f), new Vector3(1.0f, 1.0f, 0.16f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Panel_Evidencia_D", new Vector3(4.92f, 2.94f, 4.89f), new Vector3(1.0f, 1.0f, 0.16f), darkSteel);
        AddText(parent, "36\nÓRDENES", new Vector3(-4.92f, 3.05f, 4.78f), 0.055f, new Color(0.96f, 0.77f, 0.36f), 46);
        AddText(parent, "US$66M\nPÉRDIDA FINAL", new Vector3(4.92f, 3.05f, 4.78f), 0.05f, new Color(1f, 0.42f, 0.34f), 43);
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
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Numero", new Vector3(x - side * 0.57f, 3.24f, z), new Vector3(0.035f, 0.18f, 0.60f), blue);
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Manija", new Vector3(x - side * 0.57f, 1.55f, z + 0.31f), new Vector3(0.025f, 0.52f, 0.045f), chrome);
                var rackLabel = AddText(parent, side < 0 ? "SWIFT / STORAGE" : "SOC / LOGS",
                    new Vector3(x - side * 0.59f, 3.36f, z), 0.034f, Color.white, 28);
                rackLabel.transform.localRotation = Quaternion.Euler(0f, side < 0 ? 90f : -90f, 0f);
            }
        }
    }

    static Renderer BuildStation(Transform parent, StationSpec spec, out TextMesh screenLabel)
    {
        var x = spec.position.x;
        var z = spec.position.z;
        var prefix = "PUESTO_" + (spec.index + 1).ToString("00");
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_PisoElevado", new Vector3(x, 0.055f, z), new Vector3(2.35f, 0.11f, 1.65f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tablero", new Vector3(x, 1.02f, z), new Vector3(2.10f, 0.13f, 1.25f), steel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Canto_Tablero", new Vector3(x, 0.947f, z), new Vector3(2.07f, 0.025f, 1.22f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Faldon", new Vector3(x, 0.77f, z + 0.12f), new Vector3(1.85f, 0.34f, 0.08f), darkSteel);
        for (var legX = -1; legX <= 1; legX += 2)
            for (var legZ = -1; legZ <= 1; legZ += 2)
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Pata_" + legX + legZ, new Vector3(x + legX * 0.88f, 0.48f, z + legZ * 0.48f), new Vector3(0.075f, 0.88f, 0.075f), chrome);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Cajonera", new Vector3(x - 0.68f, 0.78f, z + 0.34f), new Vector3(0.40f, 0.34f, 0.44f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tirador_Cajon", new Vector3(x - 0.68f, 0.82f, z + 0.105f), new Vector3(0.20f, 0.025f, 0.025f), chrome);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Teclado_Base", new Vector3(x, 1.105f, z - 0.39f), new Vector3(0.78f, 0.035f, 0.25f), rubber);
        for (var row = 0; row < 3; row++)
            for (var key = 0; key < 12; key++)
                CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tecla_" + row + "_" + key,
                    new Vector3(x - 0.34f + key * 0.062f, 1.127f, z - 0.47f + row * 0.068f),
                    new Vector3(0.047f, 0.009f, 0.045f), (row == 2 && key == 10) ? spec.accent : chrome);
        CreatePrimitive(parent, PrimitiveType.Capsule, prefix + "_Mouse", new Vector3(x + 0.55f, 1.125f, z - 0.38f),
            new Vector3(0.095f, 0.045f, 0.14f), rubber, new Vector3(90f, 0f, 0f));

        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Monitor_Carcasa", new Vector3(x, 1.83f, z + 0.28f), new Vector3(1.40f, 0.82f, 0.13f), darkSteel);
        var monitor = CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Monitor_Pantalla", new Vector3(x, 1.83f, z + 0.205f), new Vector3(1.27f, 0.68f, 0.025f), screen);
        var interaction = monitor.AddComponent<IncidentWorkstationScreen>();
        interaction.incidentIndex = spec.index;
        interaction.screenRenderer = monitor.GetComponent<Renderer>();
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Bisel_Izquierdo", new Vector3(x - 0.665f, 1.83f, z + 0.17f), new Vector3(0.07f, 0.78f, 0.05f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Bisel_Derecho", new Vector3(x + 0.665f, 1.83f, z + 0.17f), new Vector3(0.07f, 0.78f, 0.05f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Bisel_Superior", new Vector3(x, 2.205f, z + 0.17f), new Vector3(1.32f, 0.07f, 0.05f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Bisel_Inferior", new Vector3(x, 1.455f, z + 0.17f), new Vector3(1.32f, 0.07f, 0.05f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Pie_Monitor", new Vector3(x, 1.37f, z + 0.25f), new Vector3(0.10f, 0.31f, 0.10f), chrome);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Base_Monitor", new Vector3(x, 1.115f, z + 0.25f), new Vector3(0.42f, 0.035f, 0.30f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Indicador_Monitor", new Vector3(x, 1.435f, z + 0.174f), new Vector3(0.07f, 0.018f, 0.012f), spec.accent);
        CreatePrimitive(parent, PrimitiveType.Cube, prefix + "_Tira_LED", new Vector3(x, 0.94f, z - 0.64f), new Vector3(1.70f, 0.035f, 0.035f), spec.accent);

        AddText(parent, "ESTACIÓN " + (spec.index + 1).ToString("00") + "  ·  " + spec.subtitle,
            new Vector3(x, 0.18f, z - 0.827f), 0.028f, spec.accent.color, 26);
        BuildErgonomicChair(parent, new Vector3(x, 0f, z - 1.05f), prefix + "_Silla_Analista");

        AddText(parent, "SOC 24/7  ·  ALERTA", new Vector3(x, 2.065f, z + 0.145f), 0.020f, spec.accent.color, 23);
        screenLabel = AddText(parent, spec.title, new Vector3(x, 1.835f, z + 0.145f), 0.024f, Color.white, 27);
        AddText(parent, spec.date + "\n" + spec.subtitle, new Vector3(x, 1.625f, z + 0.145f), 0.017f, new Color(0.67f, 0.83f, 0.84f), 20);

        switch (spec.index)
        {
            case 0:
                BuildPrinterProp(parent, new Vector3(x, 1.13f, z - 0.28f));
                break;
            case 1:
                BuildAlertTerminal(parent, new Vector3(x, 1.13f, z - 0.28f));
                break;
            case 2:
                BuildFreezeRequest(parent, new Vector3(x, 1.13f, z - 0.28f));
                break;
            default:
                BuildLateOrderClock(parent, new Vector3(x, 1.13f, z - 0.28f));
                break;
        }

        return monitor.GetComponent<Renderer>();
    }

    static void BuildPrinterProp(Transform parent, Vector3 p)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_SWIFT_Base", p + new Vector3(0f, 0.20f, 0f), new Vector3(0.63f, 0.37f, 0.48f), steel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_SWIFT_Tapa", p + new Vector3(0f, 0.41f, 0.03f), new Vector3(0.56f, 0.09f, 0.42f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Impresora_Bandeja", p + new Vector3(0f, 0.03f, 0.29f), new Vector3(0.44f, 0.04f, 0.21f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Papel_Sin_Imprimir", p + new Vector3(0f, 0.08f, 0.34f), new Vector3(0.24f, 0.015f, 0.11f), paper);
        CreatePrimitive(parent, PrimitiveType.Sphere, "LED_Impresora_Apagada", p + new Vector3(0.22f, 0.26f, 0.246f), new Vector3(0.055f, 0.055f, 0.025f), red);
        AddText(parent, "SWIFT", p + new Vector3(0f, 0.22f, 0.246f), 0.026f, new Color(0.80f, 0.89f, 0.94f), 34);
    }

    static void BuildAlertTerminal(Transform parent, Vector3 p)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Archivo_Carcasa", p + new Vector3(0f, 0.25f, 0f), new Vector3(0.65f, 0.42f, 0.16f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Archivo_Pantalla", p + new Vector3(0f, 0.26f, -0.09f), new Vector3(0.56f, 0.32f, 0.025f), screen);
        CreatePrimitive(parent, PrimitiveType.Cube, "Alerta_Archivo_Faltante", p + new Vector3(0f, 0.28f, -0.108f), new Vector3(0.45f, 0.11f, 0.018f), red);
        AddText(parent, "FILE MISSING / CHANGED", p + new Vector3(0f, 0.28f, -0.12f), 0.023f, Color.white, 28);
        CreatePrimitive(parent, PrimitiveType.Cube, "Terminal_Base", p + new Vector3(0f, 0.02f, -0.02f), new Vector3(0.34f, 0.045f, 0.32f), steel);
    }

    static void BuildFreezeRequest(Transform parent, Vector3 p)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Congelamiento", p + new Vector3(0f, 0.06f, 0.06f), new Vector3(0.55f, 0.025f, 0.42f), paper);
        CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Cabecera", p + new Vector3(0f, 0.078f, -0.11f), new Vector3(0.48f, 0.018f, 0.06f), blue);
        for (var i = 0; i < 4; i++)
            CreatePrimitive(parent, PrimitiveType.Cube, "Solicitud_Linea_" + i, p + new Vector3(0f, 0.079f, -0.04f + i * 0.055f), new Vector3(0.40f - i * 0.035f, 0.012f, 0.012f), steel);
        CreatePrimitive(parent, PrimitiveType.Cylinder, "Sello_Sin_Acuse", p + new Vector3(0.19f, 0.10f, 0.16f), new Vector3(0.10f, 0.018f, 0.10f), amber);
        AddText(parent, "SIN ACUSE", p + new Vector3(0.19f, 0.115f, 0.16f), 0.017f, darkSteel.color, 26);
    }

    static void BuildLateOrderClock(Transform parent, Vector3 p)
    {
        CreatePrimitive(parent, PrimitiveType.Cylinder, "Reloj_0911", p + new Vector3(-0.18f, 0.20f, 0.04f), new Vector3(0.27f, 0.035f, 0.27f), paper, new Vector3(90f, 0f, 0f));
        CreatePrimitive(parent, PrimitiveType.Cube, "Reloj_Manecilla", p + new Vector3(-0.18f, 0.235f, 0.02f), new Vector3(0.018f, 0.018f, 0.16f), red);
        CreatePrimitive(parent, PrimitiveType.Cube, "Transferencia_Pendiente", p + new Vector3(0.18f, 0.13f, 0.03f), new Vector3(0.28f, 0.22f, 0.22f), amber);
        AddText(parent, "09:11", p + new Vector3(-0.18f, 0.25f, 0.16f), 0.024f, new Color(0.17f, 0.22f, 0.25f), 34);
        CreatePrimitive(parent, PrimitiveType.Sphere, "LED_Transferencia", p + new Vector3(0.18f, 0.29f, -0.085f), new Vector3(0.055f, 0.055f, 0.055f), red);
    }

    static void BuildCenterConsole(Transform parent)
    {
        CreatePrimitive(parent, PrimitiveType.Cube, "Consola_Central_Base", new Vector3(0f, 0.69f, -0.95f), new Vector3(3.8f, 0.16f, 1.05f), darkSteel);
        CreatePrimitive(parent, PrimitiveType.Cube, "Consola_Central_Cubierta", new Vector3(0f, 0.80f, -0.95f), new Vector3(3.55f, 0.08f, 0.90f), steel);
        for (var i = -2; i <= 2; i++)
        {
            var x = i * 0.57f;
            CreatePrimitive(parent, PrimitiveType.Cube, "Tecla_Consola_" + i, new Vector3(x, 0.86f, -1.08f), new Vector3(0.40f, 0.025f, 0.20f), (i == 0 ? green : blue));
            CreatePrimitive(parent, PrimitiveType.Cube, "Pantalla_Consola_" + i, new Vector3(x, 1.20f, -0.48f), new Vector3(0.46f, 0.36f, 0.07f), screen);
        }
        AddText(parent, "SOC 24/7  ·  RESPUESTA", new Vector3(0f, 1.34f, -0.54f), 0.030f, new Color(0.43f, 0.89f, 0.73f), 34);
    }

    /// <summary>Ergonomic analyst chair assembled from padded surfaces, armrests, a gas lift and five rolling casters.</summary>
    static void BuildErgonomicChair(Transform parent, Vector3 p, string name)
    {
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

    static TextMesh AddText(Transform parent, string value, Vector3 position, float characterSize, Color color, int fontSize)
    {
        var go = new GameObject("Texto_" + value.Replace('\n', '_').Replace('/', '_').Replace(' ', '_'));
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localRotation = Quaternion.identity;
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
        return mesh;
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
