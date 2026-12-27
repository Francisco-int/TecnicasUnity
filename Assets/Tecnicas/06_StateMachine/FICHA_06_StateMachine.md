# 06 · State Machine (Máquina de Estados)

## Qué es
Una forma de organizar comportamientos para que haya **uno solo activo a la vez** y las reglas para pasar de uno a otro estén claras.

## Qué problema resuelve
Con un `bool` por comportamiento, con 3 bools hay 8 combinaciones posibles y solo 3 son válidas. Si te olvidás de apagar uno, el enemigo hace dos cosas a la vez.

## Cómo funciona
1. `IEstado` define tres momentos: `Entrar`, `Actualizar` y `Salir`.
2. Cada comportamiento es una clase: `EstadoPatrullar`, `EstadoPerseguir`, `EstadoAtacar`.
3. `MaquinaDeEstados` guarda **un** estado actual. Al cambiar, llama a `Salir` del viejo y a `Entrar` del nuevo.

```
Patrullar --(lo ve)--> Perseguir --(está cerca)--> Atacar
    ^                    |    ^                       |
    +----(lo pierde)-----+    +-------(se aleja)------+
```

## Cómo probarlo
1. Abrí `06_StateMachine` y dale Play. La esfera azul es el jugador.
2. En **modo MALO**, esperá a que lo alcance: el cubo se pone **magenta** y ya no se arregla.
3. Apretá **Espacio**: en **modo BUENO** pasa de verde a amarillo y a rojo, sin mezclarse. La Consola muestra cada cambio.
4. Buscá en `CerebroConBools.cs` las dos líneas marcadas con `BUG`.

## Cuándo usarla
Enemigos, personajes (quieto, corre, salta, ataca), jefes con fases, flujo del juego (menú, jugando, pausa).

## Cuándo NO
- Con dos opciones simples, como una puerta abierta o cerrada, un `bool` alcanza.
- Cuando hay muchísimos estados que se combinan. Ahí conviene mirar máquinas jerárquicas o Behaviour Trees.

## No todo es rendimiento
Esta técnica no baja los ms. Lo que mejora es que el código se entiende, y agregar un estado no rompe los otros.

## Preguntas para saber si lo entendiste
1. ¿Por qué en modo BUENO es imposible que el enemigo patrulle y ataque a la vez?
2. ¿Qué pondrías en `Entrar` y qué en `Actualizar` si el ataque tuviera un sonido?
3. El enemigo ataca a menos de 1,5 m pero deja de atacar recién a 2 m. ¿Para qué sirve esa diferencia?

**Prueba final:** agregá un estado `Huir` cuando el jugador esté muy cerca. Si lo lográs sin tocar los otros estados más que para la transición, lo entendiste.
