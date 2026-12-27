# 03 · Object Pooling

## Qué es
Reutilizar objetos en lugar de crearlos y destruirlos. Los que no se usan quedan apagados en una "reserva" (*pool*), listos para volver.

## Qué problema resuelve
`Instantiate` y `Destroy` son caros: reservan memoria, preparan componentes y después hay que limpiar todo. Con balas, enemigos o efectos, eso pasa cientos de veces por segundo y puede causar tirones.

## Cómo funciona
| Paso | Modo MALO | Modo BUENO |
|---|---|---|
| Necesito un cubo | `Instantiate(molde)` | `pool.Get()`: prende uno apagado, o crea si no hay |
| Ya no lo necesito | `Destroy(cubo)` | `pool.Release(cubo)`: lo apaga y lo guarda |

`ObjectPool<T>` ya viene con Unity, en `UnityEngine.Pool`.

## Cómo probarlo
1. Abrí `03_ObjectPooling` (está en esta carpeta) y dale Play.
2. En **modo MALO**, mirá cómo "Creados con Instantiate" sube sin parar.
3. Apretá **Espacio**. En **modo BUENO** sube hasta que hay suficientes cubos y se frena.
4. Compará "Costo de la técnica" y apretá **M** para ver el costo por cubo en la Consola.

## Cuándo usarla
Objetos que aparecen y desaparecen seguido: balas, enemigos en oleadas, partículas propias, números de daño, sonidos.

## Cuándo NO
- Objetos que se crean una vez o muy de vez en cuando: agregás código sin ganar nada.
- Cuando la reserva es mucho más grande de lo que usás: los objetos apagados también ocupan memoria.

## El error típico
El objeto vuelve **como quedó**. Si una bala guardaba velocidad o un enemigo tenía 0 de vida, hay que resetearlo al sacarlo del pool.

## Preguntas para saber si lo entendiste
1. ¿Por qué en modo BUENO el contador de creados sube al principio y después se frena?
2. Un enemigo sale del pool y muere al instante. ¿Qué se olvidó el programador?
3. ¿Qué pasa si llamás a `Release` y seguís usando ese objeto desde otra variable?

**Prueba final:** borrá `CrearPool`, `Obtener` y `Soltar` y escribilos de nuevo de memoria.
