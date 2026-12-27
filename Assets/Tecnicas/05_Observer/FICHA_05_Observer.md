# 05 · Observer (Observador)

## Qué es
Un objeto **avisa** que algo pasó y otros **reaccionan**, sin que el primero sepa quiénes son. En C# se hace con `event`.

## Qué problema resuelve
- **Dependencias:** sin eventos, `Jugador` tendría que conocer la barra de vida, el sonido y los logros. Cada sistema nuevo obliga a tocar `Jugador`.
- **Trabajo de más:** si cada barra pregunta "¿cambió la vida?" en cada frame, casi siempre la respuesta es no.

## Cómo funciona
| Paso | Código |
|---|---|
| Declarar el evento | `public event Action<int> VidaCambiada;` |
| Suscribirse | `jugador.VidaCambiada += Mostrar;` |
| Avisar | `VidaCambiada?.Invoke(Vida);` |
| Desuscribirse | `jugador.VidaCambiada -= Mostrar;` |

## Cómo probarlo
1. Abrí `05_Observer` y dale Play. 1000 barras muestran la vida, que baja una vez por segundo.
2. En **modo MALO** mirá "Llamadas por segundo": todas preguntan en cada frame.
3. Apretá **Espacio**: en **modo BUENO** son unas 1000 por segundo, una por barra y por golpe.
4. Abrí `Jugador.cs` y fijate que no nombra a las barras en ningún lado.

## Cuándo usarla
Cuando varios sistemas reaccionan a lo mismo: daño, muerte, puntos, cambio de nivel, interfaz.

## Cuándo NO
- Si el valor cambia en todos los frames, como una posición: el evento no ahorra nada.
- Si hay un solo interesado y ya tenés la referencia: llamá al método directamente.
- Cuando los eventos disparan otros eventos en cadena, seguir el código se vuelve difícil.

## El error típico
Olvidarse del `-=`. El evento guarda una referencia: el objeto no se libera y se lo sigue llamando aunque ya se haya destruido. En un MonoBehaviour, usá `OnEnable` para suscribirte y `OnDisable` para desuscribirte.

## Preguntas para saber si lo entendiste
1. Querés que suene algo cuando el jugador recibe daño. ¿Qué cambiás en `Jugador.cs`?
2. ¿Para qué sirve el `?.` en `VidaCambiada?.Invoke(Vida)`?
3. Destruís un enemigo que estaba suscripto y no se desuscribió. ¿Qué pasa en el próximo aviso?

**Prueba final:** escribí de memoria `Jugador` y los métodos de suscripción de `BarraDeVida`.
