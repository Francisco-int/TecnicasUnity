using UnityEngine;

namespace Tecnicas
{
    #region Captura: Modo bueno singleton
    /// <summary>MODO BUENO: hay una sola instancia y las copias se destruyen solas.</summary>
    public class PuntajeSingleton : MonoBehaviour
    {
        public static PuntajeSingleton Instancia { get; private set; }   // todos leen, solo esta clase escribe
        public int Puntos { get; private set; }

        void Awake()
        {
            if (Instancia != null && Instancia != this)
            {
                Destroy(gameObject);          // ya hay uno: esta copia sobra
                return;
            }
            Instancia = this;
            DontDestroyOnLoad(gameObject);    // sobrevive al cambio de escena
        }

        void OnDestroy()
        {
            if (Instancia == this) Instancia = null;
        }

        public void Sumar(int cantidad) => Puntos += cantidad;
    }
    #endregion
}
