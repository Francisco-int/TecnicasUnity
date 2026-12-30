using UnityEngine;

namespace Tecnicas
{
    /// <summary>Avanza derecho y termina a los 1,9 segundos.</summary>
    public class Bala : MonoBehaviour
    {
        const float Velocidad = 7f;
        const float SegundosDeVida = 1.9f;

        float _tiempo;
        bool _vuelveAlPool;

        public void Salir(Vector3 desde, bool vuelveAlPool)
        {
            // Una bala reciclada vuelve COMO QUEDÓ: hay que resetear posición y tiempo.
            // Olvidarse de esto es el error típico del pooling.
            transform.position = desde;
            _tiempo = 0;
            _vuelveAlPool = vuelveAlPool;
            gameObject.SetActive(true);
        }

        void Update()
        {
            transform.position += Vector3.right * (Velocidad * Time.deltaTime);
            _tiempo += Time.deltaTime;
            if (_tiempo >= SegundosDeVida) Terminar();
        }

        #region Captura: Terminar una bala
        void Terminar()
        {
            if (_vuelveAlPool) gameObject.SetActive(false); // con pool: se apaga y queda lista
            else Destroy(gameObject);                       // sin pool: se destruye
        }
        #endregion
    }
}
