using UnityEngine;

namespace Tecnicas
{
    /// <summary>MODO MALO: un bool por comportamiento. Nada impide que dos sean verdaderos a la vez.</summary>
    public class CerebroConBools
    {
        readonly Enemigo _enemigo;
        bool _patrullando = true, _persiguiendo, _atacando;

        public CerebroConBools(Enemigo enemigo) => _enemigo = enemigo;

        public bool SeContradice => (_patrullando ? 1 : 0) + (_persiguiendo ? 1 : 0) + (_atacando ? 1 : 0) > 1;

        public string Descripcion =>
            (_patrullando ? "Patrullar " : "") + (_persiguiendo ? "Perseguir " : "") + (_atacando ? "Atacar" : "");

        #region Captura: Modo malo con bools
        public void Actualizar()
        {
            float distancia = _enemigo.Distancia;

            if (distancia < Enemigo.DistanciaVer)
            {
                _persiguiendo = true;
                _patrullando = false;
            }
            if (distancia < Enemigo.DistanciaAtacar)
            {
                _atacando = true;          // BUG: falta _persiguiendo = false
            }
            if (distancia > Enemigo.DistanciaPerder)
            {
                _patrullando = true;
                _persiguiendo = false;     // BUG: falta _atacando = false
            }

            if (_patrullando) _enemigo.CaminarPatrulla();
            if (_persiguiendo) _enemigo.CorrerAlObjetivo();
            if (_atacando) _enemigo.Golpear();
        }
        #endregion
    }
}
