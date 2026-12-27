using System.Collections.Generic;
using System.Diagnostics;            // Stopwatch
using Unity.Profiling;               // ProfilerMarker
using UnityEngine;
using Debug = UnityEngine.Debug;     // evita confusión con System.Diagnostics.Debug

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 01 — MEDIR ANTES DE OPTIMIZAR
    ///
    /// Regla de oro: no se optimiza "a ojo". Primero se mide, después se cambia, después se vuelve a medir.
    /// Acá ves las 3 herramientas básicas para medir:
    ///   1) El contador en pantalla (FPS, ms y basura por frame).
    ///   2) Stopwatch: un cronómetro de C# para medir cuánto tarda UN bloque de código.
    ///   3) ProfilerMarker: le pone NOMBRE a un bloque de código para encontrarlo en el Profiler de Unity.
    ///
    /// La "tarea pesada" mueve 500 cubos. En modo MALO crea listas y strings nuevos cada frame
    /// (basura para el Garbage Collector). En modo BUENO reutiliza todo. La lógica es la misma:
    /// lo único que cambia es CÓMO se usa la memoria, y lo vas a ver en los números.
    /// </summary>
    public class T01_Medir : TechniqueBase
    {
        public override string Titulo => "01 · Medir antes de optimizar";
        public override string Explicacion =>
            "Mirá cómo cambian los ms y la basura al apretar Espacio.\n" +
            "Apretá M para medir la tarea con Stopwatch (sale en la Consola).\n" +
            "Abrí Window > Analysis > Profiler, buscá 'T01.TareaPesada' en la vista Hierarchy.";

        public override string Marcador => "T01.TareaPesada";

        [SerializeField] int cantidadCubos = 500;

        // ProfilerMarker: se crea UNA vez (static readonly) y se usa con Auto() en un using.
        static readonly ProfilerMarker s_marcadorTarea = new ProfilerMarker("T01.TareaPesada");

        Transform[] _cubos;

        // Variables reutilizables para el modo BUENO (se crean una sola vez).
        readonly List<Vector3> _posicionesReutilizadas = new List<Vector3>();
        readonly System.Text.StringBuilder _sb = new System.Text.StringBuilder(4096);

        void Start()
        {
            _cubos = new Transform[cantidadCubos];
            int lado = Mathf.CeilToInt(Mathf.Sqrt(cantidadCubos));
            for (int i = 0; i < cantidadCubos; i++)
            {
                var cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cubo.transform.position = new Vector3(i % lado, 0, i / lado) * 1.5f;
                cubo.transform.localScale = Vector3.one * 0.8f;
                Destroy(cubo.GetComponent<Collider>()); // no necesitamos físicas acá
                _cubos[i] = cubo.transform;
            }
            Camera.main.transform.position = new Vector3(lado * 0.75f, lado * 1.2f, -lado * 0.6f);
            Camera.main.transform.LookAt(new Vector3(lado * 0.75f, 0, lado * 0.75f));
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            // Todo lo que está dentro del using aparece en el Profiler con el nombre "T01.TareaPesada".
            using (s_marcadorTarea.Auto())
            {
                TareaPesada();
            }

            if (Teclas.Bajada(KeyCode.M))
                MedirConStopwatch();
        }

        #region Captura: Modo malo vs modo bueno
        void TareaPesada()
        {
            float t = Time.time;

            if (!modoBueno)
            {
                // MODO MALO: "new List" y concatenar strings cada frame = basura nueva cada frame.
                var posiciones = new List<Vector3>();
                string log = "";
                for (int i = 0; i < _cubos.Length; i++)
                {
                    posiciones.Add(new Vector3(_cubos[i].position.x, Mathf.Sin(t + i * 0.1f), _cubos[i].position.z));
                    log += i + ","; // cada += crea un string NUEVO y tira el anterior
                }
                for (int i = 0; i < _cubos.Length; i++) _cubos[i].position = posiciones[i];
            }
            else
            {
                // MODO BUENO: misma lógica, pero reutiliza la lista y el StringBuilder.
                _posicionesReutilizadas.Clear();   // vacía la lista sin liberar su memoria
                _sb.Clear();
                for (int i = 0; i < _cubos.Length; i++)
                {
                    _posicionesReutilizadas.Add(new Vector3(_cubos[i].position.x, Mathf.Sin(t + i * 0.1f), _cubos[i].position.z));
                    _sb.Append(i).Append(','); // ojo: Append(int) todavía crea un string chico por número (ver ficha)
                }
                for (int i = 0; i < _cubos.Length; i++) _cubos[i].position = _posicionesReutilizadas[i];
            }
        }
        #endregion

        #region Captura: Medir con Stopwatch
        void MedirConStopwatch()
        {
            // Una sola ejecución es muy rápida y el resultado varía mucho,
            // por eso se repite muchas veces y se saca el promedio.
            const int repeticiones = 200;
            var cronometro = Stopwatch.StartNew();
            for (int i = 0; i < repeticiones; i++) TareaPesada();
            cronometro.Stop();

            double msPromedio = cronometro.Elapsed.TotalMilliseconds / repeticiones;
            Debug.Log($"[T01] Modo {NombreModo}: TareaPesada tarda {msPromedio:0.000} ms en promedio ({repeticiones} repeticiones).");
        }
        #endregion
    }
}
