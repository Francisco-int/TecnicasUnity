using UnityEngine;

namespace Tecnicas
{
    #region Captura: El que escucha
    /// <summary>Algo que reacciona al daño: la barra, el sonido, la cámara o el joystick.</summary>
    public class Sistema : MonoBehaviour
    {
        public int vecesQueReacciono;
        public float ultimaReaccion = -1f;
        Jugador _jugador;

        public void Suscribirse(Jugador jugador)
        {
            _jugador = jugador;
            _jugador.RecibioDaño += Reaccionar;
        }

        public void Reaccionar()
        {
            vecesQueReacciono++;
            ultimaReaccion = Time.time;
        }

        // Por cada += tiene que haber un -=
        void OnDestroy()
        {
            if (_jugador != null) _jugador.RecibioDaño -= Reaccionar;
        }
    }
    #endregion
}
