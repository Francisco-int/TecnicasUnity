using UnityEngine;

namespace Tecnicas
{
    #region Captura: El que escucha
    /// <summary>El observador: un cubo que cambia de altura según la vida del jugador.</summary>
    public class BarraDeVida
    {
        readonly Jugador _jugador;
        readonly Transform _cubo;
        readonly float _alturaMaxima;
        int _ultimaVida = -1;

        public BarraDeVida(Jugador jugador, Transform cubo, float alturaMaxima)
        {
            _jugador = jugador;
            _cubo = cubo;
            _alturaMaxima = alturaMaxima;
            Mostrar(jugador.Vida);
        }

        // MODO BUENO: se anota una vez y después espera el aviso.
        public void Suscribirse() => _jugador.VidaCambiada += Mostrar;
        public void Desuscribirse() => _jugador.VidaCambiada -= Mostrar;

        // MODO MALO: hay que llamarlo en cada frame para ver si algo cambió.
        public void Preguntar()
        {
            if (_jugador.Vida != _ultimaVida) Mostrar(_jugador.Vida);
        }

        void Mostrar(int vida)
        {
            _ultimaVida = vida;
            float altura = Mathf.Max(0.05f, _alturaMaxima * vida / Jugador.VidaMaxima);
            Vector3 posicion = _cubo.position;
            _cubo.localScale = new Vector3(0.8f, altura, 0.8f);
            _cubo.position = new Vector3(posicion.x, altura / 2f, posicion.z);
        }
    }
    #endregion
}
