# Banco Andino · Escenario 06: Respuesta a incidentes

Proyecto Unity 6 para practicar la respuesta a las señales del caso del Banco Central de Bangladesh de febrero de 2016, dentro de una simulación ficticia del BANCO ANDINO. La aplicación inicia en un centro SOC 3D explorable y conserva una escena complementaria de realidad aumentada.

## Abrir el proyecto

1. En Unity Hub selecciona **Add / Añadir → Add project from disk** y elige esta carpeta del proyecto.
2. Ábrelo con Unity **6000.1.17f1**.
3. En `Assets/Scenes`, abre `CentroOperaciones3D.unity` y pulsa **Play**.
4. Al iniciar verás la sala libre. Acércate a un monitor o al objeto de evidencia del puesto; aparecerá una indicación para revisar ese hito. Presiona **△** o **E** (o haz clic desde PC) para abrir su expediente en la terminal SOC.

## Controles

- **Android:** joystick táctil inferior izquierdo para caminar; arrastra el lado derecho libre de la pantalla para mirar. Mira un monitor u objeto de evidencia y usa el botón **Abrir terminal SOC**. ○ cierra la consola, × registra una decisión, □ alterna Ataque/Defensa, y L1/R1 cambian la señal anterior/siguiente.
- **PC:** WASD o flechas para caminar; mantén pulsado el botón derecho del mouse y arrástralo para mirar. Apunta el centro de la vista a un monitor u objeto de evidencia y pulsa **E** o haz clic. **Esc** cierra la consola, **Tab** cambia el modo, **←/→** cambian la señal y **Enter** registra una decisión.
- **Mando PlayStation:** stick izquierdo para caminar, stick derecho para mirar, **△** (o **×**) para operar el elemento enfocado.
- En la terminal elige una señal, selecciona una acción y un responsable, y pulsa **Registrar decisión**. **Generar plan** resume las decisiones; **Reproducir secuencia** recorre los hitos.
- Usa **Abrir AR** para cambiar a la escena con marcadores.

## La sala SOC

La escena tiene una consola central compacta, retirada de la ruta principal, muro de estado SWIFT, cuatro puestos de análisis con monitores dobles, modelos de silla ergonómica e impresora láser, y gabinetes de servidores laterales. Los escritorios usan un acabado azul acero más oscuro para mejorar el contraste. Las etiquetas de los monitores respetan la profundidad, de modo que la carcasa tapa el texto cuando se mira desde atrás. Cada escritorio presenta el objeto de su señal: impresora SWIFT apagada, terminal con archivo faltante/alterado, solicitud de congelamiento con teléfono 24/7 y reloj de las 09:11 con transferencia pendiente. Al apuntar a esos objetos se puede abrir directamente el expediente asociado. Al registrar decisiones correctas en modo **Con defensa**, los indicadores de estación muestran el avance de contención.

Los cuatro hitos son: viernes 5 (impresora SWIFT apagada), sábado 6 (archivo faltante o cambiado; el expediente no indica hora), lunes 8 (solicitud de congelamiento sin acuse en feriado) y martes 9 a las 09:11 (lectura tardía). **Ataque 2016** representa las señales y la respuesta tardía; **Con defensa** permite practicar escalamiento temprano, aislamiento, preservación, confirmación por canal alterno y conciliación.

## Archivos importantes

- Inicio 3D: `Assets/Scenes/CentroOperaciones3D.unity`.
- Escena AR: `Assets/Scenes/RespuestaARScene.unity`.
- Datos de escenario: `Assets/Data/Scenario06Data.asset`.
- Marcadores AR: `Assets/Targets/Scenario06/`.
- Lógica: `Assets/Scripts/Scenario06/`.
- Constructores de escenas: `Assets/Editor/OperationsRoom3DBuilder.cs` y `Assets/Editor/Scenario06Builder.cs`.
- Modelos externos CC0: `Assets/Models/CC0/ASSETS_LICENSES.md`.

## Android y AR

El APK se entrega junto a la carpeta del proyecto en `BancoAndino_06_CentroOperaciones_3D_AR.apk`. El proyecto conserva Vuforia Engine 11.4.4. La escena 3D funciona sin licencia de Vuforia; para escanear marcadores se necesita una clave Basic válida en **Window → Vuforia Configuration**. No subas esa clave a un repositorio público.

La aplicación es didáctica: nombres y banco ficticios; no ejecuta malware, no accede a redes o cuentas bancarias y no envía órdenes reales.
