# 01 · Medir antes de optimizar

## Qué es
Usar herramientas para saber **cuánto cuesta** de verdad cada parte del código, en vez de adivinar.

## Qué problema resuelve
El error más común es optimizar algo que no era el problema. Gastás horas y el juego sigue igual de lento. Midiendo, sabés **dónde** está el costo y **si** tu cambio mejoró algo.

## Las 3 herramientas de esta escena
| Herramienta | Para qué sirve | Cuándo usarla |
|---|---|---|
| **Contador en pantalla** (FPS, ms, basura) | Ver el estado general del juego en tiempo real | Siempre, de un vistazo |
| **Stopwatch** (`System.Diagnostics`) | Cronometrar UN bloque de código | Comparar dos versiones de una función |
| **ProfilerMarker** + **Profiler** de Unity | Ver el costo de cada parte del frame, con nombre | Encontrar qué parte del juego es la lenta |

## Por qué ms y no FPS
Los FPS engañan: bajar de 60 a 50 FPS son +3,3 ms por frame, pero bajar de 30 a 20 FPS son +16,7 ms. **Los milisegundos se suman, los FPS no.** Para que un juego corra a 60 FPS, cada frame tiene que durar **16,6 ms o menos**.

## Qué es la "basura" (GC Alloc)
Cada vez que hacés `new List<>()`, concatenás strings con `+`, o usás LINQ, se reserva memoria nueva. Cuando ya no se usa, el **Garbage Collector** la limpia, y ese limpiado puede **congelar el juego unos milisegundos** (los famosos tirones o "stutters"). En un juego, lo ideal es **0 KB de basura por frame** durante el gameplay.

## Cómo probarlo
1. Abrí `01_Medir` (está en esta carpeta) y dale Play.
2. Mirá los ms y la basura en **modo MALO**. Apretá **Espacio** para pasar a modo **BUENO** y compará.
3. Apretá **M** en cada modo: la Consola te dice cuánto tarda la tarea con Stopwatch.
4. Abrí **Window > Analysis > Profiler**, elegí un frame, y en la vista **Hierarchy** buscá `T01.TareaPesada`. Mirá las columnas **Time ms** y **GC Alloc**.

## Por qué el modo BUENO no llega a 0 KB
Quedan unos 14 KB por frame de la tarea. (En pantalla vas a ver unos 24: los otros 10 los crea el propio Editor de Unity y aparecen en todas las escenas.) `_sb.Append(i)` recibe un `int` y, en la versión de C# que usa Unity, lo convierte en un string chico antes de agregarlo: 500 números = 500 strings. Es el tipo de costo que no se ve leyendo el código y aparece al medir. Lo retomamos en la técnica 03.

## Cuándo NO preocuparse
- Código que se ejecuta **una vez** (en `Start`, al cargar una escena): crear basura ahí casi no importa.
- Medir en el **Editor** da números peores que en un build. Para medidas serias: build de desarrollo con **Autoconnect Profiler**.

## Preguntas para saber si lo entendiste
1. ¿Por qué es mejor hablar de "ms por frame" que de "FPS" al comparar optimizaciones?
2. En modo MALO, ¿qué dos líneas generan basura cada frame y por qué la de `log += ...` es tan mala?
3. ¿Por qué `MedirConStopwatch` repite la tarea 200 veces en lugar de medirla una sola?

**Prueba final:** borrá `TareaPesada` y escribila de nuevo de memoria, con los dos modos. Si te sale, ya podés publicarlo.
