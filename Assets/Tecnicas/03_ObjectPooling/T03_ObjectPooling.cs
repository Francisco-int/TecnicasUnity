using System.Collections.Generic;
using System.Diagnostics;            // Stopwatch
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Pool;              // ObjectPool<T>, viene con Unity
using Debug = UnityEngine.Debug;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 03 — OBJECT POOLING
    ///
    /// GUÍA
    /// Propósito: evitar crear y destruir objetos todo el tiempo (balas, enemigos, efectos).
    /// Idea: es como los vasos de un bar. No se compra un vaso por cliente y se tira:
    ///       se usa, se lava y vuelve al estante.
    ///
    /// Cómo funciona ObjectPool:
    ///   1) Get():     te da un objeto apagado que ya existe. Si no queda ninguno, crea uno.
    ///   2) Release(): lo apaga y lo guarda para la próxima. No lo destruye.
    ///
    /// Qué mirar: la fuente lanza 1500 cubos por segundo y cada uno vive 1 segundo.
    ///   MODO MALO:  "Creados con Instantiate" sube sin parar.
    ///   MODO BUENO: sube hasta unos 1500 y se queda quieto, porque los cubos se reciclan.
    ///
    /// Cuidado: un objeto reciclado vuelve COMO QUEDÓ. Hay que resetear lo que haya cambiado
    /// (posición, vida, velocidad). Olvidarse de eso es el bug típico del pooling.
    /// </summary>
    public class T03_ObjectPooling : TechniqueBase
    {
        public override string Titulo => "03 · Object Pooling";
        public override string Marcador => "T03.CrearYSoltar";
        public override string Explicacion =>
            $"Creados con Instantiate: {_creados}   |   Cubos en pantalla: {_vivos.Count}\n" +
            "En modo BUENO el primer número deja de subir: los cubos se reciclan.\n" +
            "Apretá M para comparar el costo de los dos caminos (sale en la Consola).";

        struct Cubo
        {
            public GameObject objeto;
            public Vector3 velocidad;
            public float muereEn;
        }

        static readonly ProfilerMarker s_marcador = new ProfilerMarker("T03.CrearYSoltar");

        [SerializeField] float cubosPorSegundo = 1500f;
        [SerializeField] float segundosDeVida = 1f;

        GameObject _molde;
        ObjectPool<GameObject> _pool;
        readonly List<Cubo> _vivos = new List<Cubo>();
        float _pendientes;
        int _creados;

        void Start()
        {
            _molde = Pintura.Crear(PrimitiveType.Cube, "Molde", Vector3.zero, Vector3.one * 0.25f, new Color(1f, 0.6f, 0.2f));
            _molde.SetActive(false);
            CrearPool();
            Pintura.UbicarCamara(new Vector3(0, 4, -13), new Vector3(0, 3, 0));
        }

        #region Captura: Crear el pool
        void CrearPool()
        {
            _pool = new ObjectPool<GameObject>(
                createFunc: Instanciar,                            // no hay ninguno libre: crear
                actionOnGet: cubo => cubo.SetActive(true),         // sale del pool: prender
                actionOnRelease: cubo => cubo.SetActive(false),    // vuelve al pool: apagar
                actionOnDestroy: Destroy,                          // el pool se vacía o está lleno
                defaultCapacity: 2000,
                maxSize: 5000);
        }

        GameObject Instanciar()
        {
            _creados++;
            return Instantiate(_molde);
        }
        #endregion

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            using (s_marcador.Auto())
            {
                SoltarVencidos();
                LanzarNuevos();
            }
            Mover();

            if (Teclas.Bajada(KeyCode.M)) Medir();
        }

        #region Captura: Modo malo vs modo bueno
        GameObject Obtener()
        {
            if (modoBueno) return _pool.Get();   // reutiliza un cubo apagado

            GameObject nuevo = Instanciar();     // crea uno desde cero
            nuevo.SetActive(true);
            return nuevo;
        }

        void Soltar(GameObject cubo)
        {
            if (modoBueno) _pool.Release(cubo);  // lo guarda para después
            else Destroy(cubo);                  // lo tira
        }
        #endregion

        void LanzarNuevos()
        {
            _pendientes += cubosPorSegundo * Mathf.Min(Time.deltaTime, 0.1f);
            for (; _pendientes >= 1f; _pendientes--)
            {
                GameObject cubo = Obtener();
                cubo.transform.position = Vector3.zero; // resetear lo que quedó de su vida anterior
                _vivos.Add(new Cubo
                {
                    objeto = cubo,
                    velocidad = new Vector3(Random.Range(-4f, 4f), Random.Range(8f, 12f), Random.Range(-2f, 2f)),
                    muereEn = Time.time + segundosDeVida
                });
            }
        }

        void SoltarVencidos()
        {
            // De atrás para adelante: así se puede sacar elementos mientras se recorre.
            for (int i = _vivos.Count - 1; i >= 0; i--)
            {
                if (Time.time < _vivos[i].muereEn) continue;
                Soltar(_vivos[i].objeto);
                _vivos[i] = _vivos[_vivos.Count - 1]; // el último ocupa su lugar: no hay que correr toda la lista
                _vivos.RemoveAt(_vivos.Count - 1);
            }
        }

        void Mover()
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < _vivos.Count; i++)
            {
                Cubo cubo = _vivos[i];
                cubo.velocidad.y -= 9.8f * dt;
                cubo.objeto.transform.position += cubo.velocidad * dt;
                _vivos[i] = cubo; // Cubo es un struct: hay que volver a guardarlo
            }
        }

        protected override void OnModoCambiado()
        {
            // Empezar de cero, para que los dos modos se comparen en igualdad.
            foreach (Cubo cubo in _vivos) Destroy(cubo.objeto);
            _vivos.Clear();
            _pool.Clear();
            CrearPool();
            _creados = 0;
        }

        void Medir()
        {
            const int repeticiones = 1000;
            var cronometro = Stopwatch.StartNew();
            for (int i = 0; i < repeticiones; i++) DestroyImmediate(Instantiate(_molde));
            double crear = cronometro.Elapsed.TotalMilliseconds * 1000 / repeticiones;

            using var pool = new ObjectPool<GameObject>(() => Instantiate(_molde), c => c.SetActive(true), c => c.SetActive(false), DestroyImmediate);
            pool.Release(pool.Get()); // deja un cubo listo en el pool
            cronometro.Restart();
            for (int i = 0; i < repeticiones; i++) pool.Release(pool.Get());
            double reciclar = cronometro.Elapsed.TotalMilliseconds * 1000 / repeticiones;

            Debug.Log($"[T03] Promedio por cubo ({repeticiones} repeticiones): " +
                      $"crear y destruir = {crear:0.00} µs   |   sacar y devolver al pool = {reciclar:0.00} µs");
        }
    }
}
