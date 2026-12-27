# 02 · Cachear referencias

## Qué es
Buscar un objeto o componente **una sola vez** (en `Awake` o `Start`), guardarlo en una variable y usar esa variable después.

## Qué problema resuelve
Cada búsqueda cuesta tiempo de CPU. Una sola no se nota, pero dentro de `Update` se multiplica: en esta escena son 3 búsquedas × 500 cubos = **1500 búsquedas por frame**, siempre con el mismo resultado.

## Qué hace cada búsqueda
| Búsqueda | Qué hace por dentro | Costo |
|---|---|---|
| `GameObject.Find("X")` | Recorre los objetos activos comparando nombres. Cuantos más objetos hay, más tarda | Alto |
| `Camera.main` | Busca la cámara activa con el tag `MainCamera` | Bajo |
| `GetComponent<T>()` | Busca entre los componentes de **un** objeto | Bajo |
| Variable cacheada | Lee una referencia que ya tenés | Casi nada |

No me creas: apretá **M** y mirá los números de tu PC.

## Cómo probarlo
1. Abrí `02_CachearReferencias` (está en esta carpeta) y dale Play.
2. Mirá los ms en **modo MALO**, apretá **Espacio** y compará. La escena se ve igual.
3. Apretá **M**: la Consola muestra cuánto cuesta cada búsqueda por separado.
4. En **Window > Analysis > Profiler**, vista **Hierarchy**, buscá `T02.ActualizarCubos` y compará **Time ms** en los dos modos.
5. Subí `Cantidad Cubos` a 1000 en el Inspector (antes de darle Play). ¿El modo MALO tarda el doble o más?

## Cuándo usarla
- Cuando usás la misma referencia muchas veces: `Update`, `FixedUpdate`, bucles.
- Con `GameObject.Find` y `FindAnyObjectByType`, siempre que puedas. Mejor todavía: arrastrá la referencia en el Inspector con `[SerializeField]` y no busques nada.

## Cuándo NO
- Código que corre una vez o cada tanto (abrir un menú, morir): cachear ahí solo agrega variables.
- Cuando el objeto **cambia o se destruye**: la variable no se actualiza sola. Si se destruyó y la usás, tenés un `MissingReferenceException`. Hay que volver a buscarla.
- Cuando el objeto es distinto cada vez, por ejemplo contra qué chocaste en `OnCollisionEnter`. Ahí usá `TryGetComponent`.

## Preguntas para saber si lo entendiste
1. ¿Por qué `GameObject.Find` empeora cuando agregás más objetos a la escena, y `GetComponent` no?
2. En esta escena los ms bajan mucho, pero la basura casi no cambia. ¿Por qué? ¿Qué diferencia hay con la técnica 01?
3. Cacheaste al enemigo más cercano en `Start` y a los 10 segundos ese enemigo se destruye. ¿Qué pasa en el `Update` siguiente y cómo lo resolverías?

**Prueba final:** borrá `ActualizarBuscando` y `ActualizarCacheado` y escribilas de nuevo de memoria. Si te salen, ya podés publicarlo.
