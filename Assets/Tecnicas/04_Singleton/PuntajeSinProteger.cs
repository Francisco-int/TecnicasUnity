using UnityEngine;

namespace Tecnicas
{
    #region Captura: Modo malo sin proteger
    /// <summary>MODO MALO: cada copia nueva pisa a la anterior y los puntos se pierden.</summary>
    public class PuntajeSinProteger : MonoBehaviour
    {
        public static PuntajeSinProteger Instancia;   // cualquiera la puede cambiar
        public int puntos;

        void Awake()
        {
            Instancia = this;                         // el último que llega gana
        }
    }
    #endregion
}
