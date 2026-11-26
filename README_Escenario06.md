# Banco Andino · Escenario 06: Respuesta a incidentes

Proyecto Unity 6 para practicar la respuesta a las señales del caso del Banco Central de Bangladesh de febrero de 2016, dentro de una simulación ficticia del BANCO ANDINO. Esta publicación contiene la experiencia 3D del centro SOC; los nombres, la entidad y los datos de pantalla son ficticios.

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
- Cada señal activa una alerta breve y una indicación hablada en español. El paso recomendado también aparece escrito en el expediente. Usa **Repetir alerta y guía** para oírlo otra vez y **Sonido: ON/OFF** para silenciar o activar el audio.
- Al abrir la consola, sigue el orden **① acción → ② responsable → ③ registrar decisión**. Las flechas muestran el siguiente paso y el color dorado marca la respuesta recomendada. Al elegir una acción, la voz explica qué efecto tendría y el texto queda visible; al registrarla se muestra si elegiste la acción y el responsable adecuados.
- El botón **Abrir AR** informa que esa escena no forma parte de esta versión 3D.

## La sala SOC

La escena tiene una consola central compacta, retirada de la ruta principal, muro de estado SWIFT, cuatro puestos de análisis con monitores dobles, modelos de silla ergonómica e impresora láser, y gabinetes de servidores laterales. Los escritorios usan un acabado azul acero más oscuro para mejorar el contraste. Las etiquetas de los monitores respetan la profundidad, de modo que la carcasa tapa el texto cuando se mira desde atrás. Cada escritorio presenta el objeto de su señal: impresora SWIFT apagada, terminal con archivo faltante/alterado, solicitud de congelamiento con teléfono 24/7 y reloj de las 09:11 con transferencia pendiente. Al apuntar a esos objetos se puede abrir directamente el expediente asociado. Al registrar decisiones correctas en modo **Con defensa**, los indicadores de estación muestran el avance de contención.

Los cuatro hitos son: viernes 5 a las 08:45 (impresora SWIFT apagada), sábado 6 (archivo faltante o cambiado y mensajes no reconocidos; se avisa al corresponsal sin recibir respuesta), lunes 8 (solicitud de stop-payment sin acuse durante un feriado) y martes 9 a las 09:11 (lectura de la solicitud, que no confirma que el dinero esté congelado). El expediente del curso reporta un retiro de unos US$58 millones a las 10:24, 73 minutos después de esa lectura. Las horas del sábado y lunes no son exactas y se muestran como aproximadas.

**Ataque 2016** mantiene fijos los hechos: las respuestas del jugador son análisis y no cambian la cronología. **Con defensa** registra un escenario contrafactual y exige guardar las decisiones en el orden de los cuatro hitos; si corriges una acción anterior, se borran las posteriores para volver a recorrer la secuencia. El plan indica detener pagos aún pendientes, iniciar stop/recall, aislar y preservar la terminal, usar canales alternos y confirmar el bloqueo por cuenta. Una solicitud leída no prueba que se ejecutó y el proyecto no simula las respuestas de bancos externos; por eso no garantiza US$0 de pérdidas.

### Cifras y fuentes

El informe BFIU 2015–2016 registra cuatro instrucciones por US$81,01 millones abonadas en cuentas de Filipinas el 5 de febrero. No especifica la hora exacta del abono en relación con la señal de las 08:45. El expediente docente describe además la instrucción de US$20 millones hacia Sri Lanka, posteriormente recuperada. Bangladesh Bank informa en sus estados auditados al 30 de junio de 2026 que recuperó US$14,60 millones desde Filipinas y que cerca de US$66,40 millones siguen pendientes. Así se distingue el total histórico de US$101 millones del monto abonado a las cuatro cuentas filipinas.

- [BFIU, informe anual 2015–2016](https://www.bb.org.bd/pub/annual/bfiu/2015-2016.pdf)
- [Bangladesh Bank, estados financieros auditados 2025–2026](https://www.bb.org.bd/pub/annual/auditfirpt/auditfinreport2026.pdf)
- [Departamento de Justicia de EE. UU., intrusión a Bangladesh Bank](https://www.justice.gov/archives/opa/pr/north-korean-regime-backed-programmer-charged-conspiracy-conduct-multiple-cyber-attacks-and)
- [Reserva Federal de Nueva York, declaración sobre Bangladesh](https://www.newyorkfed.org/newsevents/statements/2016/0311-2016)

## Archivos importantes

- Inicio 3D: `Assets/Scenes/CentroOperaciones3D.unity`.
- Datos de escenario y cronología revisada: `Assets/Data/Scenario06Data.asset`.
- Lógica: `Assets/Scripts/Scenario06/`.
- Constructores de escenas: `Assets/Editor/OperationsRoom3DBuilder.cs` y `Assets/Editor/Scenario06Builder.cs`.
- Modelos externos CC0: `Assets/Models/CC0/ASSETS_LICENSES.md`.

## Compilar el APK Android

En Unity, selecciona Android en **File → Build Profiles**. Después elige **Banco Andino → Escenario 06 → Compilar APK Android**. La versión resultante se guarda en `Builds/BancoAndino_06_RespuestaIncidentes.apk`.

El APK incluye el espacio 3D, las cuatro señales, la alarma y la guía hablada. Se puede recorrer con teclado, mando o controles táctiles.

La aplicación es didáctica: nombres y banco ficticios; no ejecuta malware, no accede a redes o cuentas bancarias y no envía órdenes reales.
