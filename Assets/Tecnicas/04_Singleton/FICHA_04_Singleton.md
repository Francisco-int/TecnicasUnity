# 04 · Singleton

## Qué es
Una clase que garantiza que haya **una sola instancia** y permite llegar a ella desde cualquier script con `Clase.Instancia`.

## Qué problema resuelve
Cosas como el puntaje, el audio o el guardado tienen que ser únicas. Si al recargar una escena aparece otra copia, los datos se pisan o se pierden.

## Cómo funciona
1. `static Instancia`: pertenece a la clase y no a un objeto.
2. En `Awake`, si ya existe otra instancia, la copia nueva se destruye.
3. `DontDestroyOnLoad` hace que sobreviva al cambio de escena.
4. `private set`: todos la pueden leer, pero solo la propia clase la puede cambiar.

## Cómo probarlo
1. Abrí `04_Singleton` y dale Play. Cada 2 segundos se simula una recarga de escena.
2. En **modo MALO** se acumulan cubos rojos y la torre de puntos vuelve a cero.
3. Apretá **Espacio**: en **modo BUENO** queda un cubo verde y la torre sigue creciendo.
4. Compará `PuntajeSinProteger.cs` con `PuntajeSingleton.cs`.

## Cuándo usarla
Servicios que son únicos en todo el juego: audio, guardado, carga de escenas.

## Cuándo NO
- Para evitar pasar una referencia. Si solo un objeto la necesita, usá `[SerializeField]`.
- Para cosas que hoy son una y mañana pueden ser varias. "El jugador" deja de ser único si agregás multijugador local.
- Cuando querés probar una clase por separado: depender de una variable global lo complica.

## Preguntas para saber si lo entendiste
1. ¿Qué línea de `PuntajeSingleton` evita que se pierdan los puntos, y qué pasaría sin el `return`?
2. ¿Por qué `Instancia` tiene `private set`?
3. Tenés 12 Singletons que se usan entre ellos. ¿Qué problemas te puede traer?

**Prueba final:** escribí `PuntajeSingleton` de memoria, entero.
