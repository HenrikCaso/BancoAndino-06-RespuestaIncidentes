# Banco Andino · Respuesta a incidentes (Escenario 06)

Proyecto académico en Unity 6: explora un centro de operaciones de seguridad (SOC) y practica cómo responder a cuatro señales relacionadas con el caso de Bangladesh de febrero de 2016. El banco, las personas y las pantallas son ficticios.

## Abrir el proyecto

1. Clona o descarga este repositorio.
2. En Unity Hub, agrega la carpeta como proyecto y ábrela con **Unity 6000.1.17f1**.
3. Abre `Assets/Scenes/CentroOperaciones3D.unity` y pulsa **Play**. Unity resolverá los paquetes del proyecto; necesita conexión durante la primera apertura.
4. Acércate a una estación, mira su monitor u objeto de evidencia y pulsa **E** (PC) o **△** (mando). Revisa la señal en la consola SOC, selecciona una respuesta y un responsable, y guarda la decisión.

## Simulación

- Sala SOC 3D con cuatro estaciones, monitores, servidores, sillas ergonómicas, impresora y evidencias del caso.
- Modo **Ataque 2016** para revisar la secuencia histórica y modo **Con defensa** para practicar una respuesta temprana.
- Cronología, análisis técnico, selección de acciones y responsables, registro de decisiones, plan de respuesta y reproducción de la secuencia.
- Alerta sonora y guía de voz en español para los cuatro pasos; la consola permite repetir la guía o silenciarla.
- Guía interactiva con pasos numerados, flechas y resaltado de la acción recomendada; al elegir una opción, la voz explica su consecuencia antes de guardar.
- Texto espacial con prueba de profundidad: el contenido de los monitores queda tapado por la carcasa cuando se mira desde atrás.
- Modelos CC0 de monitor, silla e impresora. Créditos y licencias: [ASSETS_LICENSES.md](Assets/Models/CC0/ASSETS_LICENSES.md).

## Controles

- **PC:** WASD o flechas para moverte; botón derecho del ratón + arrastre para mirar; apunta al elemento y pulsa **E** o haz clic. **Esc** cierra la consola, **Tab** cambia Ataque/Defensa, **←/→** cambia la señal y **Enter** guarda.
- **Mando PlayStation:** stick izquierdo para caminar, stick derecho para mirar, **△** o **×** para interactuar.
- **Android:** joystick táctil izquierdo para caminar y arrastra la zona derecha para mirar; usa los botones en pantalla para abrir, guardar, cambiar de modo y señal.
- En la consola SOC, lee el paso recomendado; **REPETIR ALERTA Y GUÍA** lo vuelve a narrar y **SONIDO: ON/OFF** activa o silencia el audio.
- Sigue la flecha: elige una acción, asigna a la persona responsable y registra la decisión. La consola muestra y narra el efecto esperado de cada alternativa.

## Generar el APK

En Unity, selecciona Android en **File → Build Profiles** y usa **Banco Andino → Escenario 06 → Compilar APK Android**. El APK se guarda en `Builds/BancoAndino_06_RespuestaIncidentes.apk`.

## Alcance

Este repositorio publica la versión **3D**. El paquete y la escena AR de Vuforia no se distribuyen aquí; por eso el botón de AR informa cuando no está disponible. La simulación es educativa: no ejecuta malware, no se conecta a SWIFT ni a bancos reales, y no envía órdenes.

## Recursos

- Monitor, silla e impresora (CC0): [Tevy · Office Monitor](https://tevy.dev/models/desktop-monitor), [Office Chair](https://tevy.dev/models/office-chair), [Office Laser Printer](https://tevy.dev/models/office-laser-printer).
- Guía detallada: [README_Escenario06.md](README_Escenario06.md).
