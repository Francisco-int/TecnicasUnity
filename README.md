# Técnicas de Unity

Proyecto de estudio: una técnica de programación por carpeta, explicada con el ejemplo más simple posible. Son cubos, la Consola y números medidos en pantalla; no es un juego.

Cada escena tiene dos modos que se alternan con **Espacio**: **MALO** (el problema) y **BUENO** (la técnica aplicada).

## Técnicas

| # | Técnica | Qué muestra |
|---|---|---|
| 01 | [Medir antes de optimizar](Assets/Tecnicas/01_Medir/FICHA_01_Medir.md) | `Stopwatch`, `ProfilerMarker` y basura por frame |
| 02 | [Cachear referencias](Assets/Tecnicas/02_CachearReferencias/FICHA_02_CachearReferencias.md) | Costo de `Find`, `Camera.main` y `GetComponent` en `Update` |
| 03 | [Object Pooling](Assets/Tecnicas/03_ObjectPooling/FICHA_03_ObjectPooling.md) | Un cañón: balas nuevas en cada disparo contra 10 balas que se reutilizan |
| 04 | [Singleton](Assets/Tecnicas/04_Singleton/FICHA_04_Singleton.md) | Un manager que no deja que exista un segundo |
| 05 | [Observer](Assets/Tecnicas/05_Observer/FICHA_05_Observer.md) | El jugador llama a cada sistema contra avisar y que se suscriban |
| 06 | [State Machine](Assets/Tecnicas/06_StateMachine/FICHA_06_StateMachine.md) | `bool` sueltos contra estados como clases |

## Cómo está organizado

```
Assets/Tecnicas/
├── 00_Menu/            menú con todas las escenas
├── 01_Medir/           script + escena + ficha + Capturas/
├── 02_.../             una carpeta por técnica, con todo adentro
├── Core/               lo compartido: base, contador en pantalla, capturador
└── Editor/             herramientas del menú "Técnicas"
```

## Cómo usarlo

1. Abrir el proyecto con **Unity 6 (6000.4.4f1)**.
2. Abrir la escena que está dentro de la carpeta de cada técnica y dar Play.

| Tecla | Acción |
|---|---|
| Espacio | Cambiar entre modo MALO y BUENO |
| M | Medir con `Stopwatch` (técnicas 01 y 02) |
| F9 / F10 | Sacar foto / grabar video (solo en el Editor) |
| Esc | Volver al menú |

## Estudio de capturas

El menú **Técnicas > Estudio de capturas** genera imágenes del código con colores, fotos de cada modo y un video MP4 que los compara. Se guardan en la carpeta `Capturas` de cada técnica. Los videos no se suben al repositorio.

Para elegir qué código se fotografía, se lo encierra entre `#region Captura: Título` y `#endregion`.

## Autor

Francisco Serra
