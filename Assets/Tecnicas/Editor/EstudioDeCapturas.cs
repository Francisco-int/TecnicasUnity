using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tecnicas.EditorTools
{
    /// <summary>
    /// Ventana "Técnicas > Estudio de capturas": fotos del código, fotos del juego y video
    /// comparando modo MALO y BUENO. Todo queda en la carpeta "Capturas" de cada técnica.
    /// </summary>
    public class EstudioDeCapturas : EditorWindow
    {
        const string ClaveCola = "Tecnicas.ColaDeCapturas";

        List<TecnicasSetup.Tecnica> _tecnicas;
        int _elegida;

        [MenuItem("Técnicas/Estudio de capturas", priority = 20)]
        static void Abrir() => GetWindow<EstudioDeCapturas>("Estudio de capturas");

        void OnEnable()
        {
            _tecnicas = TecnicasSetup.Buscar();
            string escena = SceneManager.GetActiveScene().path;
            _elegida = Mathf.Max(0, _tecnicas.FindIndex(t => t.Escena == escena));
        }

        void OnGUI()
        {
            if (_tecnicas.Count == 0)
            {
                EditorGUILayout.HelpBox("No encontré técnicas.", MessageType.Info);
                return;
            }

            bool jugando = EditorApplication.isPlaying;
            using (new EditorGUI.DisabledScope(jugando))
                _elegida = EditorGUILayout.Popup("Técnica", _elegida, _tecnicas.Select(t => t.Nombre).ToArray());
            var tecnica = _tecnicas[_elegida];

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(jugando))
            {
                if (GUILayout.Button("Generar todo (código + fotos + video)", GUILayout.Height(36)))
                {
                    FotoDeCodigo.Fotografiar(tecnica);
                    Encolar(new[] { tecnica.Nombre });
                }
                if (GUILayout.Button("Solo fotos del código")) FotoDeCodigo.Fotografiar(tecnica);
                if (GUILayout.Button("Abrir escena") && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                    EditorSceneManager.OpenScene(tecnica.Escena);
            }

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("En Play", EditorStyles.boldLabel);
            var capturador = Capturador.Instancia;
            using (new EditorGUI.DisabledScope(!jugando || capturador == null))
            {
                if (GUILayout.Button("Sacar foto (F9)"))
                    capturador.SacarFoto("foto_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                bool grabando = capturador != null && capturador.Grabando;
                if (GUILayout.Button(grabando ? "Detener video (F10)" : "Grabar video (F10)"))
                {
                    if (grabando) capturador.Detener();
                    else capturador.Grabar("video_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                }
            }

            EditorGUILayout.Space();
            if (GUILayout.Button("Mostrar carpeta de capturas"))
            {
                Directory.CreateDirectory($"{tecnica.Carpeta}/Capturas");
                EditorUtility.RevealInFinder($"{tecnica.Carpeta}/Capturas");
            }
            EditorGUILayout.HelpBox("Grabar consume CPU. En los videos fijate en \"Costo de la técnica\", no en los FPS.", MessageType.None);
        }

        [MenuItem("Técnicas/Generar capturas de todas", priority = 21)]
        public static void GenerarTodas()
        {
            var tecnicas = TecnicasSetup.Buscar();
            foreach (var tecnica in tecnicas) FotoDeCodigo.Fotografiar(tecnica);
            Encolar(tecnicas.Select(t => t.Nombre));
        }

        // La cola se guarda en SessionState porque entrar a Play puede recargar todos los scripts.
        static void Encolar(IEnumerable<string> nombres)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            SessionState.SetString(ClaveCola, string.Join(";", nombres));
            Siguiente();
        }

        [InitializeOnLoadMethod]
        static void Escuchar() => EditorApplication.playModeStateChanged += estado =>
        {
            if (estado == PlayModeStateChange.EnteredEditMode) Siguiente();
        };

        static void Siguiente()
        {
            var cola = SessionState.GetString(ClaveCola, "").Split(';').Where(n => n.Length > 0).ToList();
            if (cola.Count == 0) return;

            var tecnica = TecnicasSetup.Buscar().Find(t => t.Nombre == cola[0]);
            SessionState.SetString(ClaveCola, string.Join(";", cola.Skip(1)));
            EditorSceneManager.OpenScene(tecnica.Escena);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Captura 720p"); // tamaño cómodo para publicar
            SessionState.SetBool(Capturador.ClaveAutomatico, true);
            EditorApplication.isPlaying = true;
        }
    }
}
