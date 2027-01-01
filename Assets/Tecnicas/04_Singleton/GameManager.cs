using UnityEngine;

namespace Tecnicas
{
    #region Captura: Singleton
    public class GameManager : MonoBehaviour
    {
        // 1) static: se llega desde cualquier script con GameManager.Instancia
        public static GameManager Instancia;
        public int puntos;

        void Awake()
        {
            // 2) Hay UNO SOLO: si ya existe otro, este se destruye
            if (Instancia != null)
            {
                Destroy(gameObject);
                return;
            }
            Instancia = this;
        }
    }
    #endregion
}
