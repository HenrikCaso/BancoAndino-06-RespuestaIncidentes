# Guía · Escenario 06: Respuesta a incidentes

## Qué se practica

La sala representa un SOC ficticio de BANCO ANDINO. El usuario analiza cuatro señales, relaciona la evidencia con el riesgo y propone quién debe responder. La escena recrea el caso de forma educativa; no simula conexión a SWIFT ni ejecuta acciones reales.

## Inicio rápido

1. Abre `BancoAndino-06-RespuestaIncidentes` con Unity **6000.1.17f1**.
2. En `Assets/Scenes`, abre `CentroOperaciones3D.unity` y pulsa **Play**.
3. Explora la sala. Centra la vista en un monitor o evidencia y pulsa **E**; en Android usa el botón verde **ABRIR** o **△**.
4. En la consola SOC, selecciona un hito, el modo **Ataque 2016** o **Con defensa**, una acción y un responsable.
5. Pulsa **Registrar decisión** para guardar. **Generar plan** resume las decisiones; **Reproducir secuencia** muestra el orden de las señales.

## Hitos del caso

| Fecha | Señal | Enfoque de análisis |
|---|---|---|
| Viernes 5 | Impresora SWIFT apagada | Tratar la anomalía como señal y preservar comprobantes y registros. |
| Sábado 6 | Archivo faltante o cambiado | Aislar el terminal afectado y preservar evidencia antes de reiniciar. La hora del aviso no está indicada. |
| Lunes 8 | Solicitud de congelamiento sin acuse | Escalar por un canal alterno y confirmar que la orden fue recibida, también durante el feriado. |
| Martes 9, 09:11 | La orden se lee tarde | Conciliar mensajes y documentar la demora y sus consecuencias. |

## Controles

- **PC:** WASD/flechas para caminar, botón derecho + arrastre para mirar, **E** o clic para interactuar, **Esc** para cerrar, **Tab** para cambiar de modo, **←/→** para cambiar de hito y **Enter** para registrar.
- **Mando PlayStation:** stick izquierdo para caminar, stick derecho para mirar, **△** o **×** para interactuar.
- **Android:** joystick izquierdo para caminar, arrastre a la derecha para mirar; botones en pantalla para las acciones.

## Cambios visuales y de interacción

La escena añade cielo raso y paneles acústicos, cuatro puestos temáticos, modelos de monitor/silla/impresora, teclados, iluminación y objetos de evidencia. El shader de texto respeta la profundidad para que las letras de pantalla no se vean a través de la parte trasera de los monitores. Las estaciones y sus evidencias abren el expediente correspondiente; las decisiones correctas actualizan el plan de respuesta.

## Recursos externos

Los modelos CC0 y sus créditos están documentados en `Assets/Models/CC0/ASSETS_LICENSES.md`. El SDK/escena AR de Vuforia se mantiene fuera de este repositorio 3D. Si se abre **AR · Marcadores** en esta versión, la aplicación indica que la escena AR no está incluida.
