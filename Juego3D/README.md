# Nova Frontier — prototipo Unity 3D

Proyecto Unity 2022.3 LTS en desarrollo por etapas. Contenido original de acción arcade y entrenamiento.

## Etapa 3: menú, motos y modos
- [x] Menú principal con botones funcionales de Entrenamiento y Duelo 5 vs 5.
- [x] Campo de entrenamiento 3D con objetivos y escenario futurista.
- [x] Dos motocicletas 3D originales, una azul y otra naranja.
- [x] Montar y bajar de la moto al acercarse: tecla E en PC o botón MOTO en pantalla.
- [x] Conducción arcade: WASD en PC o joystick táctil en móvil.
- [x] Modo Duelo local con el jugador, cuatro aliados controlados por IA y cinco rivales controlados por IA.
- [x] HUD del duelo con equipos y temporizador.
- [x] Controles táctiles: joystick, cámara, correr, saltar, mira, pulso y montar moto.
- [ ] Combate completo con puntuación, impactos, reaparición y condiciones de victoria.
- [ ] Multijugador online real con servidor y emparejamiento.
- [ ] Modelos 3D finales, animaciones y sonidos profesionales.
- [x] Menú de ajustes con sensibilidad general y al apuntar, guardadas localmente.
- [x] Edición de controles táctiles: mover joystick y botones, cambiar tamaño y restablecer posiciones.
- [x] Monedero local: oro por completar un duelo; diamantes visibles y tienda de demostración sin pagos reales.
- [ ] APK Android y build PC probados.

## Etapa 4: ajustes y economía de prueba
- Menú ⚙ de ajustes en la pantalla principal y botón de ajustes durante la partida.
- Sensibilidad general, sensibilidad al apuntar y tamaño de controles con guardado local.
- Activa EDITAR CONTROLES y arrastra los botones del HUD; puedes restablecer sus posiciones.
- El duelo completado entrega 100 monedas de oro. Los diamantes son una moneda premium de demostración; la tienda no procesa compras.

## Cómo probar
1. Instalar Unity Hub y Unity 2022.3 LTS.
2. Abrir la carpeta Juego3D.
3. Abrir Assets/Scenes/TrainingGround.unity.
4. Pulsar Play.
5. El menú aparece al iniciar. Elegir Entrenamiento o Duelo 5 vs 5.
6. Para montar una moto, acercarse y pulsar E en PC o MOTO en móvil. Conducir con WASD o joystick; pulsar E/MOTO otra vez para bajar.
7. En PC: WASD, Shift, Espacio, mouse y clic izquierdo. En móvil: joystick izquierdo, zona táctil derecha y botones en pantalla.

## Alcance real de esta etapa
El Duelo 5 vs 5 es una partida local de prototipo con bots sencillos; todavía no conecta a internet ni tiene combate completo, marcador, eliminaciones o victoria/derrota. Las motos tienen conducción arcade provisional, no simulación física avanzada. Los modelos están hechos con primitivas de Unity y materiales creados por código, no son assets artísticos finales.

Para compilar Android se necesita Android Build Support instalado en Unity y configurar la firma de la aplicación. No se ha generado ni probado un APK en esta etapa.


## Etapa 5: vida y efectos arcade
- Cada personaje tiene 200 puntos de vida y una barra amarilla sobre la cabeza.
- Cada impacto de pulso resta 25 puntos; los equipos aliados no se hacen daño entre sí.
- Al llegar a cero, el personaje hace una animación arcade de baja, desaparece brevemente y reaparece con 200 de vida.
- Los bots rivales pueden acertar pulsos al jugador y a los aliados; el jugador puede acertar a los rivales.
- Efectos visuales de energía sin violencia gráfica.
