using UnityEngine;

namespace Tecnicas
{
    /// <summary>Lo que el enemigo SABE HACER. Es igual en los dos modos: solo cambia quién decide.</summary>
    public class Enemigo
    {
        public const float DistanciaVer = 5f;
        public const float DistanciaPerder = 7f;
        public const float DistanciaAtacar = 1.5f;
        const float Velocidad = 4.5f;

        readonly Transform _cuerpo;
        readonly Renderer _renderer;
        readonly Transform _objetivo;
        float _tiempoPatrulla;

        public Enemigo(GameObject cuerpo, Transform objetivo)
        {
            _cuerpo = cuerpo.transform;
            _renderer = cuerpo.GetComponent<Renderer>();
            _objetivo = objetivo;
        }

        public float Distancia => Vector3.Distance(_cuerpo.position, _objetivo.position);

        public void Pintar(Color color) => Pintura.Pintar(_renderer, color);

        public void CaminarPatrulla()
        {
            _tiempoPatrulla += Time.deltaTime;
            var punto = new Vector3(Mathf.Sin(_tiempoPatrulla) * 3f, _cuerpo.position.y, 0);
            IrHacia(punto);
        }

        public void CorrerAlObjetivo() => IrHacia(_objetivo.position);

        public void Golpear() => _cuerpo.Rotate(0, 720f * Time.deltaTime, 0);

        void IrHacia(Vector3 punto) =>
            _cuerpo.position = Vector3.MoveTowards(_cuerpo.position, punto, Velocidad * Time.deltaTime);
    }
}
