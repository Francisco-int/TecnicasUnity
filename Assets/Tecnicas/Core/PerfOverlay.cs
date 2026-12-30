using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tecnicas
{
    /// <summary>
    /// Contador en pantalla: FPS, ms por frame, ms de la técnica y basura (GC Alloc) del frame.
    /// Se agrega solo a cada escena de técnica. No hace falta tocarlo.
    ///
    /// El texto se rearma solo 4 veces por segundo: si se armara en cada frame, el propio
    /// contador generaría basura y ensuciaría la medición.
    /// </summary>
    public class PerfOverlay : MonoBehaviour
    {
        const float SegundosEntreTextos = 0.25f;

        ProfilerRecorder _gcAllocEnFrame;   // bytes de basura creados en el último frame completo
        ProfilerRecorder _memoriaGC;        // memoria total que maneja el Garbage Collector
        ProfilerRecorder _costoTecnica;     // duración del ProfilerMarker de la técnica
        float _msSuavizado;
        float _msTecnica;
        float _proximoTexto;
        TechniqueBase _tecnica;
        GUIStyle _estilo;
        readonly GUIContent _contenido = new GUIContent();

        void OnEnable()
        {
            useGUILayout = false; // usamos GUI.Box con Rect fijo: evita la pasada de Layout y su basura
            _tecnica = GetComponent<TechniqueBase>(); // TecnicasSetup los pone en el mismo objeto
            _gcAllocEnFrame = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            _memoriaGC = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");
            if (_tecnica != null && _tecnica.Marcador != null)
                _costoTecnica = ProfilerRecorder.StartNew(ProfilerCategory.Scripts, _tecnica.Marcador);
        }

        void OnDisable()
        {
            _gcAllocEnFrame.Dispose();
            _memoriaGC.Dispose();
            _costoTecnica.Dispose();
        }

        void Update()
        {
            // Promedio suave para que los números no salten tanto.
            _msSuavizado = Mathf.Lerp(_msSuavizado, Time.unscaledDeltaTime * 1000f, 0.1f);
            if (_costoTecnica.Valid)
                _msTecnica = Mathf.Lerp(_msTecnica, _costoTecnica.LastValue / 1_000_000f, 0.1f); // viene en nanosegundos

            if (Time.unscaledTime >= _proximoTexto)
            {
                _proximoTexto = Time.unscaledTime + SegundosEntreTextos;
                ArmarTexto();
            }

            if (Teclas.Bajada(KeyCode.Escape) && SceneManager.GetActiveScene().buildIndex != 0)
                SceneManager.LoadScene(0);
        }

        void ArmarTexto()
        {
            float fps = _msSuavizado > 0 ? 1000f / _msSuavizado : 0;
            float kb = _gcAllocEnFrame.Valid ? _gcAllocEnFrame.LastValue / 1024f : -1;
            long mb = _memoriaGC.Valid ? _memoriaGC.LastValue / (1024 * 1024) : -1;

            string texto = "";
            if (_tecnica != null)
            {
                string color = _tecnica.modoBueno ? "#7CFC9A" : "#FF8A80";
                texto += $"<b>{_tecnica.Titulo}</b>   —   <color={color}><b>Modo {_tecnica.NombreModo}</b></color>\n";
                if (_costoTecnica.Valid && _tecnica.MostrarRendimiento)
                    texto += $"<b>Costo de la técnica: {_msTecnica:0.00} ms</b>   |   ";
            }
            if (_tecnica == null || _tecnica.MostrarRendimiento)
                texto += $"Basura por frame: {kb:0.0} KB\n" +
                         $"Total: {_msSuavizado:0.00} ms/frame ({fps:0} FPS)   |   Memoria GC: {mb} MB\n";

            if (_tecnica != null)
                texto += $"\n{_tecnica.Explicacion}\n\nEspacio = cambiar modo   |   Esc = menú";
            _contenido.text = texto;
        }

        void OnGUI()
        {
            if (_estilo == null)
            {
                _estilo = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.UpperLeft, fontSize = 16, wordWrap = true, richText = true,
                    padding = new RectOffset(12, 12, 10, 10)
                };
                _estilo.normal.textColor = Color.white;
            }
            float ancho = Mathf.Min(640, Screen.width - 20);
            GUI.Box(new Rect(10, 10, ancho, _estilo.CalcHeight(_contenido, ancho)), _contenido, _estilo);
        }
    }
}
