# 04 · Singleton

## Qué es
Una clase que cumple **dos cosas a la vez**:
1. **Acceso fácil:** se llega desde cualquier script con `GameManager.Instancia`.
2. **Uno solo:** si aparece otro, se destruye.

Si falta la segunda, es una referencia global y no un Singleton.

## Qué problema resuelve
El puntaje, el audio o el guardado tienen que ser únicos. Si aparece otro manager y reemplaza al anterior, los datos se pierden.

## Cómo funciona
| Línea | Para qué |
|---|---|
| `public static GameManager Instancia` | `static`: pertenece a la clase y no a un objeto. Da el acceso fácil |
| `if (Instancia != null) { Destroy(gameObject); return; }` | Ya hay uno: este sobra. Garantiza que haya uno solo |
| `Instancia = this` | No había ninguno: soy yo |

## Cómo probarlo
1. Abrí `04_Singleton` y dale Play. El cubo naranja es el que está en `Instancia`; el número son sus puntos.
2. En **modo MALO**, cada manager nuevo reemplaza al anterior y los puntos arrancan de cero.
3. Apretá **Espacio**. En **modo BUENO**, los nuevos se destruyen y los puntos siguen subiendo.
4. Compará `GameManagerMalo.cs` con `GameManager.cs`: la única diferencia importante es el `if`.

## Cuándo usarla
Cosas que son únicas en todo el juego: audio, guardado, carga de escenas.

## Cuándo NO
- Solo para evitar pasar una referencia. Si la necesita un objeto, usá `[SerializeField]`.
- Para cosas que hoy son una y mañana pueden ser varias, como "el jugador" si agregás multijugador local.

## El riesgo
Cualquier script puede cambiar sus datos. Si los puntos cambian solos, hay que buscar al culpable en todo el código.

## Para más adelante
- `DontDestroyOnLoad(gameObject)`: hace que el objeto sobreviva al cambio de escena. Se usa mucho junto con Singleton, pero es otra herramienta.
- `{ get; private set; }`: deja que todos lean `Instancia`, pero que solo la propia clase la cambie.

## Preguntas para saber si lo entendiste
1. ¿Qué dos cosas tiene que cumplir un Singleton?
2. ¿Qué pasa si borrás el `if` del `Awake`?
3. ¿Por qué puede ser peligroso que cualquier script llegue a él?

**Prueba final:** borrá el `Awake` de `GameManager` y escribilo de nuevo de memoria.
