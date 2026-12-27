using System;

namespace Tecnicas
{
    #region Captura: El que avisa
    /// <summary>El sujeto: avisa que cambió su vida, sin saber quién lo escucha.</summary>
    public class Jugador
    {
        public const int VidaMaxima = 100;

        public event Action<int> VidaCambiada;

        public int Vida { get; private set; } = VidaMaxima;

        public void RecibirDanio(int cantidad)
        {
            Vida = Vida > cantidad ? Vida - cantidad : VidaMaxima; // al morir, revive con la vida llena
            VidaCambiada?.Invoke(Vida);                            // "?." = solo si hay alguien suscripto
        }
    }
    #endregion
}
