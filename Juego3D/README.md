# Proyecto Juego 3D — supervivencia y entrenamiento

Proyecto Unity 2022.3 LTS en etapa inicial.

## Estado real
- [x] Estructura inicial Unity/C#.
- [x] Escenario de entrenamiento generado al iniciar.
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

## Cómo probar
1. Abrir esta carpeta desde Unity Hub con Unity 2022.3 LTS.
2. Crear una escena vacía.
3. Añadir un GameObject vacío llamado Bootstrap.
4. Adjuntar el script Assets/Scripts/GameBootstrap.cs.
5. Pulsar Play.

El prototipo usa primitivas temporales de Unity; no representa todavía el acabado gráfico final. La entrada inicial está pensada para PC. Android requiere completar controles táctiles y configurar el SDK/keystore de compilación.

## Arquitectura prevista
La lógica de combate se mantiene ficticia y arcade. Los sistemas online se incorporarán como una etapa separada, con servidor autoritativo, validación de partidas y protección contra trampas.
