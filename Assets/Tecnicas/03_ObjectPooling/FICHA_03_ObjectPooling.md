# 03 · Object Pooling

## Qué es
Crear un grupo de objetos iguales **una sola vez** y después prenderlos y apagarlos, en lugar de crearlos y destruirlos todo el tiempo.

## Qué problema resuelve
`Instantiate` y `Destroy` son caros. Con pocas balas no se nota, pero con cientos de balas, enemigos o efectos por segundo puede causar tirones.

## Cómo funciona
| Paso | Sin pool (MALO) | Con pool (BUENO) |
|---|---|---|
| Al empezar | nada | crear 10 balas apagadas |
| Disparar | `Instantiate`: una bala nueva | `SetActive(true)`: una que estaba apagada |
| La bala termina | `Destroy` | `SetActive(false)`: queda lista para otro disparo |

## Cómo probarlo
1. Abrí `03_ObjectPooling` (está en esta carpeta) y dale Play.
2. En **modo MALO**, mirá los números de las balas: suben sin parar, porque cada una es nueva.
3. Apretá **Espacio**. En **modo BUENO** se repiten del 1 al 10: son siempre las mismas.

El ejemplo dispara poco para que se entienda a simple vista. Con tan pocas balas, el rendimiento es casi igual en los dos modos.

## ¿Y si no queda ninguna libre?
Hay que decidirlo. Este ejemplo crea una más y la suma al pool. También se puede no disparar, o reutilizar la bala más vieja.

## Cuándo usarla
Objetos que aparecen y desaparecen seguido: balas, enemigos en oleadas, efectos, números de daño, sonidos.

## Cuándo NO
- Objetos que se crean una vez o muy de vez en cuando: agregás código sin ganar nada.
- Un pool mucho más grande de lo que usás: los objetos apagados también ocupan memoria.

## El error típico
El objeto vuelve **como quedó**. Por eso `Bala.Salir` resetea la posición y el tiempo.

## Para más adelante
Unity ya trae un pool hecho: `ObjectPool<T>`, en `UnityEngine.Pool`. Hace lo mismo que este ejemplo.

## Preguntas para saber si lo entendiste
1. ¿Por qué en modo BUENO los números se repiten?
2. Un enemigo sale del pool y muere al instante. ¿Qué se olvidó el programador?
3. ¿Qué pasa si se disparan 15 balas a la vez y el pool tiene 10?

**Prueba final:** borrá `CrearPool` y `SacarDelPool` y escribilos de nuevo de memoria.
