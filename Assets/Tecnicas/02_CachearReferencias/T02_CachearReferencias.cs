using System.Diagnostics;            // Stopwatch
using Unity.Profiling;               // ProfilerMarker
using UnityEngine;
using Debug = UnityEngine.Debug;     // evita confusión con System.Diagnostics.Debug

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 02 — CACHEAR REFERENCIAS
    ///
    /// Cachear = buscar algo UNA vez, guardarlo en una variable y usar la variable.
    ///
    /// 500 cubos miran a la cámara, y los que están cerca de la esfera "Objetivo" se ocultan.
    /// Para eso cada cubo necesita 3 referencias: el objetivo, la cámara y su propio Renderer.
    ///   MODO MALO:  las busca de nuevo por cada cubo, en cada frame.
    ///   MODO BUENO: las buscó una sola vez en Start.
    /// El resultado en pantalla es idéntico: solo cambia el costo.
    /// </summary>
    public class T02_CachearReferencias : TechniqueBase
    {
        public override string Titulo => "02 · Cachear referencias";
        public override string Explicacion =>
            "Apretá Espacio y mirá los ms: la escena se ve igual, pero cuesta distinto.\n" +
            "Apretá M para medir cada búsqueda por separado (sale en la Consola).\n" +
            "En el Profiler, buscá 'T02.ActualizarCubos' en la vista Hierarchy.";

        public override string Marcador => "T02.ActualizarCubos";

        const string NombreObjetivo = "Objetivo";

        [SerializeField] int cantidadCubos = 500;
        [SerializeField] float radioOculto = 4f;

        static readonly ProfilerMarker s_marcador = new ProfilerMarker("T02.ActualizarCubos");

        Transform[] _cubos;

        // Las referencias cacheadas: se llenan una vez en Start.
        Transform _objetivo;
        Transform _camara;
        Renderer[] _renderers;

        Vector3 _centro;
        float _radioRecorrido;

        void Start()
        {
            _cubos = new Transform[cantidadCubos];
            _renderers = new Renderer[cantidadCubos];
            int lado = Mathf.CeilToInt(Mathf.Sqrt(cantidadCubos));

            for (int i = 0; i < cantidadCubos; i++)
            {
                var cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cubo.transform.position = new Vector3(i % lado, 0, i / lado) * 1.5f;
                cubo.transform.localScale = Vector3.one * 0.8f;
                Destroy(cubo.GetComponent<Collider>()); // no necesitamos físicas acá
                _cubos[i] = cubo.transform;
                _renderers[i] = cubo.GetComponent<Renderer>();
            }

            var esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            esfera.name = NombreObjetivo;
            esfera.transform.localScale = Vector3.one * 2f;
            Destroy(esfera.GetComponent<Collider>());
            _objetivo = esfera.transform;

            _camara = Camera.main.transform;
            _camara.position = new Vector3(lado * 0.75f, lado * 1.2f, -lado * 0.6f);
            _camara.LookAt(new Vector3(lado * 0.75f, 0, lado * 0.75f));

            _centro = new Vector3(lado * 0.75f, 0, lado * 0.75f);
            _radioRecorrido = lado * 0.4f;
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            float t = Time.time;
            _objetivo.position = _centro + new Vector3(Mathf.Cos(t), 0, Mathf.Sin(t)) * _radioRecorrido;

            using (s_marcador.Auto())
            {
                if (modoBueno) ActualizarCacheado();
                else ActualizarBuscando();
            }

            if (Teclas.Bajada(KeyCode.M))
                MedirBusquedas();
        }

        #region Captura: Modo malo buscar siempre
        void ActualizarBuscando()
        {
            // MODO MALO: 3 búsquedas x 500 cubos = 1500 búsquedas por frame.
            for (int i = 0; i < _cubos.Length; i++)
            {
                Transform objetivo = GameObject.Find(NombreObjetivo).transform; // recorre la escena comparando nombres
                Transform camara = Camera.main.transform;                       // busca la cámara con tag MainCamera
                Renderer rend = _cubos[i].GetComponent<Renderer>();             // busca entre los componentes del cubo
                ActualizarCubo(_cubos[i], rend, objetivo, camara);
            }
        }
        #endregion

        #region Captura: Modo bueno cachear
        void ActualizarCacheado()
        {
            // MODO BUENO: misma lógica, 0 búsquedas.
            for (int i = 0; i < _cubos.Length; i++)
                ActualizarCubo(_cubos[i], _renderers[i], _objetivo, _camara);
        }
        #endregion

        // El trabajo real es el mismo en los dos modos.
        void ActualizarCubo(Transform cubo, Renderer rend, Transform objetivo, Transform camara)
        {
            Vector3 posicion = cubo.position;
            cubo.rotation = Quaternion.LookRotation(camara.position - posicion);
            rend.enabled = Vector3.Distance(posicion, objetivo.position) > radioOculto;
        }

        void MedirBusquedas()
        {
            // Mide cada búsqueda por separado: no todas cuestan lo mismo.
            // La función Medir y el lambda agregan un costo chico, igual para todas.
            const int repeticiones = 2000;
            Transform cubo = _cubos[0];
            Renderer cacheado = _renderers[0];
            Object resultado = null;

            double find = Medir(repeticiones, () => resultado = GameObject.Find(NombreObjetivo));
            double camara = Medir(repeticiones, () => resultado = Camera.main);
            double getComponent = Medir(repeticiones, () => resultado = cubo.GetComponent<Renderer>());
            double variable = Medir(repeticiones, () => resultado = cacheado);

            Debug.Log($"[T02] Costo promedio de UNA búsqueda ({repeticiones} repeticiones), en microsegundos (1000 µs = 1 ms):\n" +
                      $"GameObject.Find: {find:0.000} µs\n" +
                      $"Camera.main: {camara:0.000} µs\n" +
                      $"GetComponent: {getComponent:0.000} µs\n" +
                      $"Variable cacheada: {variable:0.000} µs");
        }

        static double Medir(int repeticiones, System.Action accion)
        {
            accion(); // una vuelta de calentamiento: la primera llamada incluye la compilación JIT
            var cronometro = Stopwatch.StartNew();
            for (int i = 0; i < repeticiones; i++) accion();
            cronometro.Stop();
            return cronometro.Elapsed.TotalMilliseconds * 1000.0 / repeticiones;
        }
    }
}
