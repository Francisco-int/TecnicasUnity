using System;

namespace Tecnicas
{
    #region Captura: El que avisa
    public class Jugador
    {
        public int vida = 100;
        public event Action RecibioDaño;   // el aviso: guarda la lista de suscriptos

        public void RecibirGolpe()
        {
            vida -= 5;
            RecibioDaño?.Invoke();         // avisa a todos, sin saber quiénes son
        }
    }
    #endregion
}
