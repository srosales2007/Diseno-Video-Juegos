# Tatakau (戦い)

Juego de peleas 2D 1 vs 1 — Proyecto Programado de **Diseño de Videojuegos**, Universidad Fidélitas (Grupo 2).

**Motor:** Unity 2022.3.62f3 · **Lenguaje:** C# · **IDE:** Visual Studio

## Cómo abrirlo
1. Unity Hub → **Add → Add project from disk** → seleccionar esta carpeta.
2. Abrir con **Unity 2022.3.62f3**.
3. En el menú superior: **Tools → Construir Tatakau** (genera escenas, prefabs, interfaz y Build Settings).
4. Abrir `Assets/Tatakau/Scenes/MenuPrincipal.unity`, poner la vista *Game* en **16:9** y presionar **Play**.

## Contenido de la Entrega Final
- Pantalla de inicio: 1 jugador (vs IA), 2 jugadores, selector de escenario (Laboratorio / Favela), controles, control de sonido (ON/OFF) y salir.
- **Nivel 1 — Laboratorio (`Escenario01_Laboratorio`):** combate base + cápsulas de energía periódicas que curan vida (+15) y otorgan puntaje extra (+200).
- **Nivel 2 — Favela (`Escenario02_Favela`):** combate vertical con plataformas elevadas atravesables desde abajo e IA de mayor dificultad.
- Personajes: **Erland** (jugador) y **Kenji** (IA o jugador 2), ambos con pose de defensa animada y escudo visual de guardia.
- Movimiento, salto, golpe, patada y cubrirse.
- Barras de salud con daño retrasado, puntaje por golpes/bloqueos/rondas, temporizador de 99 s y sistema de rondas al mejor de 3 (K.O. y Time Out).
- Música de menú y combate + efectos de sonido (golpe, patada, impacto, bloqueo, salto, cápsula, rondas, K.O., victoria y botones).
- Pausa (Continuar / Reiniciar / Sonido ON-OFF / Menú) y pantalla de resultado (Siguiente Nivel / Revancha / Menú).

## Controles
| Acción | Jugador 1 | Jugador 2 |
|---|---|---|
| Moverse | A / D | ← / → |
| Saltar | W | ↑ |
| Golpe | J | Num1 o `,` |
| Patada | K | Num2 o `.` |
| Cubrirse (mantener) | L | Num3 o `-` |
| Pausa | Esc / P | Esc / P |

## Estructura
```
Assets/Tatakau/
  Scripts/     Lógica del juego (Fighter, IA, AudioManager, CapsulaEnergia, rondas, HUD, menús)
  Editor/      TatakauBuilder: construye escenas, prefabs, audio y Build Settings automáticamente
  Sprites/     Personajes/ y Escenarios/ (Laboratorio, Favela, Plataforma)
  Prefabs/     Erland, Kenji (generados)
  Scenes/      MenuPrincipal, Escenario01_Laboratorio, Escenario02_Favela (generadas)
  Materials/   Material físico sin fricción (generado)
  Audio/       Música de menú/combate y efectos de sonido (.wav)
```
