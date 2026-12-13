# Proyecto Juego 3D — supervivencia y entrenamiento

Proyecto Unity 2022.3 LTS en etapa inicial.

## Estado real
- [x] Estructura inicial Unity/C#.
- [x] Escena de entrenamiento configurada como escena de inicio.
- [x] Escenario generado al iniciar.
- [x] Personaje provisional con movimiento WASD, salto y carrera.
- [x] Cámara provisional en tercera persona.
- [x] Objetivos arcade interactivos.
- [x] HUD básico de entrenamiento.
- [ ] Controles táctiles completos y HUD móvil.
- [ ] Menú principal y selección de modos.
- [ ] Modelos, animaciones, audio y arte originales.
- [ ] Guardado de progreso y ajustes.
- [ ] Mapas y modos adicionales.
- [ ] Multijugador real con servidor.
- [ ] Pruebas en dispositivos Android y PC.

## Cómo probar en PC
1. Instalar Unity Hub y Unity 2022.3 LTS con soporte de escritorio.
2. Abrir la carpeta Juego3D desde Unity Hub.
3. Abrir Assets/Scenes/TrainingGround.unity.
4. Pulsar Play.
5. Moverse con WASD, saltar con Espacio, correr con Shift, girar la cámara con el mouse y usar clic izquierdo para activar el pulso arcade.

El prototipo usa primitivas temporales de Unity; no representa todavía el acabado gráfico final. La entrada actual está pensada para PC. Android requiere completar controles táctiles y configurar el SDK y la firma de compilación.

## Arquitectura prevista
La lógica de combate se mantiene ficticia y arcade. Los sistemas online se incorporarán como una etapa separada, con servidor autoritativo, validación de partidas y protección contra trampas.
