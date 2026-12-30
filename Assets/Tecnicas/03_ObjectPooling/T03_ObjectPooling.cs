using System.Collections.Generic;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 03 — OBJECT POOLING
    ///
    /// GUÍA
    /// Idea: crear un grupo de objetos iguales UNA vez, y después prenderlos y apagarlos
    ///       en lugar de crearlos y destruirlos todo el tiempo.
    /// Por qué: Instantiate y Destroy son caros. Prender y apagar es más barato.
    ///
    /// Qué mirar: un cañón dispara balas numeradas.
    ///   MODO MALO:  cada disparo crea una bala nueva. Los números suben sin parar: 21, 22, 23...
    ///   MODO BUENO: hay 10 balas y siempre son las mismas. Los números se repiten: 9, 10, 1, 2...
    ///
    /// Los tres pasos:
    ///   1) CrearPool():     crea las 10 balas, apagadas.
    ///   2) SacarDelPool():  busca una apagada para usarla.
    ///   3) Bala.Terminar(): la apaga, y así queda libre para otro disparo.
    ///
    /// Unity ya trae uno hecho (ObjectPool, en UnityEngine.Pool). Acá está a mano para entenderlo.
    /// </summary>
    public class T03_ObjectPooling : TechniqueBase
    {
        public override string Titulo => "03 · Object Pooling";
        public override bool MostrarRendimiento => false; // acá se cuentan balas, no milisegundos
        public override string Explicacion => $"Balas creadas: <b>{_creadas}</b>";

        [SerializeField] int balasEnElPool = 10;
        [SerializeField] float segundosEntreDisparos = 0.2f;

        readonly List<Bala> _pool = new List<Bala>();
        float _proximoDisparo;
        int _creadas;

        void Start()
        {
            Pintura.Crear(PrimitiveType.Cube, "Cañón", new Vector3(-7.5f, 0, 0), new Vector3(2f, 1.3f, 1.3f), Color.gray);
            Pintura.UbicarCamara(new Vector3(0, 0, -9), Vector3.zero);
            Camera.main.orthographic = true; // vista plana, como en 2D
            Camera.main.orthographicSize = 4.7f;
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.13f, 0.16f, 0.22f);
            if (modoBueno) CrearPool();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            _proximoDisparo -= Time.deltaTime;
            if (_proximoDisparo > 0) return;
            _proximoDisparo = segundosEntreDisparos;
            Disparar();
        }

        void Disparar()
        {
            Bala bala = modoBueno ? SacarDelPool() : CrearBala();
            bala.Salir(new Vector3(-6.5f, 0, 0), vuelveAlPool: modoBueno);
        }

        #region Captura: Object Pool
        // 1) Crear todas las balas una sola vez, apagadas
        void CrearPool()
        {
            for (int i = 0; i < balasEnElPool; i++)
            {
                Bala bala = CrearBala();
                bala.gameObject.SetActive(false);
                _pool.Add(bala);
            }
        }

        // 2) Para disparar, usar una que esté apagada
        Bala SacarDelPool()
        {
            foreach (Bala bala in _pool)
                if (!bala.gameObject.activeSelf) return bala;

            Bala extra = CrearBala(); // no quedaba ninguna libre
            _pool.Add(extra);
            return extra;
        }
        #endregion

        Bala CrearBala()
        {
            _creadas++;
            GameObject esfera = Pintura.Crear(PrimitiveType.Sphere, $"Bala {_creadas}", Vector3.zero, Vector3.one * 1.2f, new Color(1f, 0.6f, 0.2f));
            esfera.transform.SetParent(transform);
            Pintura.Escribir(esfera.transform, _creadas.ToString());
            return esfera.AddComponent<Bala>();
        }

        protected override void OnModoCambiado()
        {
            // Empezar de cero para comparar los dos modos en igualdad.
            foreach (Transform bala in transform) Destroy(bala.gameObject);
            _pool.Clear();
            _creadas = 0;
            if (modoBueno) CrearPool();
        }
    }
}
