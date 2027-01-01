using UnityEngine;

namespace Tecnicas
{
    #region Captura: No es un Singleton
    public class GameManagerMalo : MonoBehaviour
    {
        // También se llega desde cualquier script...
        public static GameManagerMalo Instancia;
        public int puntos;

        void Awake()
        {
            // ...pero nadie controla que haya uno solo: el nuevo reemplaza al anterior
            Instancia = this;
        }
    }
    #endregion
}
