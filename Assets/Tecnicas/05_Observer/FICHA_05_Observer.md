# 05 · Observer

## Qué es
Uno **avisa** que le pasó algo y reaccionan todos los que **se suscribieron**. El que avisa no sabe quién lo escucha.

Es como un canal de YouTube: publica y avisa. No necesita saber quién sos.

## Qué problema resuelve
Si el jugador llama directamente a la barra, al sonido y a la cámara, tenés que modificar `Jugador` cada vez que agregás o sacás algo. Con Observer no lo tocás.

## Cómo funciona
| Paso | Código |
|---|---|
| El jugador tiene un aviso | `public event Action RecibioDaño;` |
| El sistema se suscribe | `jugador.RecibioDaño += Reaccionar;` |
| El jugador avisa | `RecibioDaño?.Invoke();` (`?.` = solo si hay alguien suscripto) |
| El sistema se desuscribe | `jugador.RecibioDaño -= Reaccionar;` |

## Cómo probarlo
1. Abrí `05_Observer` y dale Play. El cubo azul es el jugador; abajo llegan sistemas nuevos.
2. En **modo MALO** solo se entera la barra: es la única que el jugador conoce.
3. Apretá **Espacio**. En **modo BUENO** cada uno se suscribe al llegar y se entera de los golpes.
4. Mirá los números: el que llegó último se enteró de menos golpes.

## Cuándo usarla
Cuando varios sistemas distintos reaccionan a lo mismo: el jugador muere, sube de nivel o junta una moneda.

## Cuándo NO
- Cuando hay un solo receptor y siempre es el mismo: llamalo directo.
- Cuando el orden importa: primero el escudo, después la vida, después la muerte. Llamá a los métodos uno abajo del otro.

## Los errores típicos
- **No desuscribirse.** El aviso sigue llamando a un objeto destruido. Por cada `+=` va un `-=`.
- **Con Object Pooling,** el objeto se apaga y no se destruye: suscribirse en `OnEnable` y desuscribirse en `OnDisable`.
- **Llegar tarde.** Los avisos no se guardan: al aparecer, primero leé cómo está todo y después suscribite.

## Preguntas para saber si lo entendiste
1. ¿Por qué el jugador no necesita conocer a los que lo escuchan?
2. ¿Qué pasa si un objeto se destruye sin desuscribirse?
3. Una barra aparece después del primer golpe y muestra la vida llena. ¿Por qué, y cómo se arregla?
