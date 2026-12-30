#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tecnicas
{
    /// <summary>
    /// Saca fotos (F9) y graba video MP4 (F10) de la vista Game, para publicar cada técnica.
    /// Se crea solo al dar Play en el Editor; no existe en el juego compilado.
    /// Todo se guarda en la carpeta "Capturas" de la técnica que está abierta.
    ///
    /// Grabar cuesta tiempo de CPU: mientras se graba, mirá "Costo de la técnica" y no los FPS.
    /// </summary>
    public class Capturador : MonoBehaviour
    {
        public const string ClaveAutomatico = "Tecnicas.CapturaAutomatica";
        const int CuadrosPorSegundo = 30;
        const int AnchoMaximo = 1280;
        const float SegundosPorModo = 5f;

        public static Capturador Instancia { get; private set; }
        public bool Grabando => _encoder != null;

        static readonly WaitForEndOfFrame s_finDeFrame = new WaitForEndOfFrame();
        static byte[] s_filaA = new byte[0], s_filaB = new byte[0]; // para dar vuelta la imagen sin crear basura

        MediaEncoder _encoder;
        RenderTexture _pantalla, _salida;
        Texture2D _cuadro;
        string _rutaVideo;
        double _inicio;
        int _cuadrosEscritos;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CrearSolo()
        {
            var go = new GameObject("Capturador (solo Editor)");
            DontDestroyOnLoad(go);
            Instancia = go.AddComponent<Capturador>();
        }

        IEnumerator Start()
        {
            Application.runInBackground = true; // que no se congele si la ventana pierde el foco

            if (SessionState.GetBool(ClaveAutomatico, false))
            {
                SessionState.SetBool(ClaveAutomatico, false);
                yield return Comparar();
                EditorApplication.isPlaying = false;
            }
        }

        void Update()
        {
            if (Teclas.Bajada(KeyCode.F9)) SacarFoto("foto_" + Fecha());
            if (Teclas.Bajada(KeyCode.F10))
            {
                if (Grabando) Detener();
                else Grabar("video_" + Fecha());
            }
        }

        void OnDestroy()
        {
            if (Grabando) Detener();
            if (Instancia == this) Instancia = null;
        }

        static string Fecha() => DateTime.Now.ToString("yyyyMMdd_HHmmss");

        /// <summary>Graba el modo MALO y después el BUENO, y saca una foto de cada uno.</summary>
        public IEnumerator Comparar()
        {
            var tecnica = FindAnyObjectByType<TechniqueBase>();
            if (tecnica == null || Grabando) yield break;

            yield return EsperarFluidez();
            Grabar("video_comparacion");
            tecnica.CambiarModo(true);  // ida y vuelta: así el modo MALO también empieza de cero
            tecnica.CambiarModo(false);
            yield return new WaitForSecondsRealtime(SegundosPorModo);
            yield return Foto("foto_modo_malo");
            tecnica.CambiarModo(true);
            yield return new WaitForSecondsRealtime(SegundosPorModo);
            yield return Foto("foto_modo_bueno");
            Detener();
        }

        /// <summary>
        /// Al entrar en Play el Editor se traba unos segundos. Si se grabara eso, el primer modo
        /// parecería más lento de lo que es. Espera 1 segundo seguido sin trabas (20 s como mucho).
        /// </summary>
        static IEnumerator EsperarFluidez()
        {
            float limite = Time.realtimeSinceStartup + 20f;
            float fluido = 0;
            while (fluido < 1f && Time.realtimeSinceStartup < limite)
            {
                yield return null;
                fluido = Time.unscaledDeltaTime < 0.1f ? fluido + Time.unscaledDeltaTime : 0;
            }
        }

        public void SacarFoto(string nombre) => StartCoroutine(Foto(nombre));

        IEnumerator Foto(string nombre)
        {
            yield return s_finDeFrame;
            CopiarPantalla(Screen.width, Screen.height, out var salida, out var textura);
            string ruta = Ruta(nombre + ".png");
            File.WriteAllBytes(ruta, textura.EncodeToPNG());
            Destroy(textura);
            salida.Release();
            Destroy(salida);
            if (!Grabando) Importar(ruta); // importar frena el juego: no hacerlo en medio de un video
            Debug.Log($"[Captura] Foto guardada en {ruta}");
        }

        public void Grabar(string nombre)
        {
            if (Grabando) return;

            // H.264 necesita medidas pares.
            float escala = Mathf.Min(1f, AnchoMaximo / (float)Screen.width);
            int ancho = Mathf.RoundToInt(Screen.width * escala) / 2 * 2;
            int alto = Mathf.RoundToInt(Screen.height * escala) / 2 * 2;

            var h264 = new H264EncoderAttributes { gopSize = 30, numConsecutiveBFrames = 2, profile = VideoEncodingProfile.H264High };
            var atributos = new VideoTrackEncoderAttributes(h264)
            {
                frameRate = new MediaRational(CuadrosPorSegundo),
                width = (uint)ancho, height = (uint)alto,
                includeAlpha = false, targetBitRate = 8_000_000
            };

            _rutaVideo = Ruta(nombre + ".mp4");
            _encoder = new MediaEncoder(_rutaVideo, atributos);
            _salida = new RenderTexture(ancho, alto, 0);
            _cuadro = new Texture2D(ancho, alto, TextureFormat.RGBA32, false);
            _cuadrosEscritos = 0;
            _inicio = Time.realtimeSinceStartupAsDouble;
            StartCoroutine(GrabarCuadros());
            Debug.Log("[Captura] Grabando...");
        }

        IEnumerator GrabarCuadros()
        {
            while (Grabando)
            {
                yield return s_finDeFrame;
                if (!Grabando) yield break;

                // Si el juego va más lento que el video, se repite el cuadro para respetar el tiempo real.
                int deberiaHaber = (int)((Time.realtimeSinceStartupAsDouble - _inicio) * CuadrosPorSegundo) + 1;
                if (_cuadrosEscritos >= deberiaHaber) continue;

                LeerPantalla(ref _pantalla, _salida, _cuadro);
                for (; _cuadrosEscritos < deberiaHaber; _cuadrosEscritos++)
                    _encoder.AddFrame(_cuadro);
            }
        }

        public void Detener()
        {
            if (!Grabando) return;
            _encoder.Dispose();
            _encoder = null;
            Destroy(_cuadro);
            Destroy(_salida);
            Destroy(_pantalla);
            _pantalla = null;
            Importar(Path.GetDirectoryName(_rutaVideo).Replace('\\', '/'));
            Debug.Log($"[Captura] Video guardado en {_rutaVideo} ({_cuadrosEscritos / (float)CuadrosPorSegundo:0.0} s)");
        }

        static void CopiarPantalla(int ancho, int alto, out RenderTexture salida, out Texture2D textura)
        {
            RenderTexture pantalla = null;
            salida = new RenderTexture(ancho, alto, 0);
            textura = new Texture2D(ancho, alto, TextureFormat.RGB24, false); // sin alfa: la foto no sale transparente
            LeerPantalla(ref pantalla, salida, textura);
            Destroy(pantalla);
        }

        static void LeerPantalla(ref RenderTexture pantalla, RenderTexture salida, Texture2D textura)
        {
            if (pantalla == null || pantalla.width != Screen.width || pantalla.height != Screen.height)
            {
                if (pantalla != null) Destroy(pantalla);
                pantalla = new RenderTexture(Screen.width, Screen.height, 0);
            }
            var anterior = RenderTexture.active;
            ScreenCapture.CaptureScreenshotIntoRenderTexture(pantalla);
            Graphics.Blit(pantalla, salida); // copia y, si hace falta, achica
            RenderTexture.active = salida;
            textura.ReadPixels(new Rect(0, 0, salida.width, salida.height), 0, 0);
            RenderTexture.active = anterior;
            DarVuelta(textura); // la captura de pantalla llega con la primera fila abajo
            textura.Apply(false);
        }

        static void DarVuelta(Texture2D textura)
        {
            NativeArray<byte> datos = textura.GetPixelData<byte>(0);
            int alto = textura.height;
            int fila = datos.Length / alto;
            if (s_filaA.Length != fila)
            {
                s_filaA = new byte[fila];
                s_filaB = new byte[fila];
            }
            for (int arriba = 0, abajo = alto - 1; arriba < abajo; arriba++, abajo--)
            {
                NativeArray<byte>.Copy(datos, arriba * fila, s_filaA, 0, fila);
                NativeArray<byte>.Copy(datos, abajo * fila, s_filaB, 0, fila);
                NativeArray<byte>.Copy(s_filaB, 0, datos, arriba * fila, fila);
                NativeArray<byte>.Copy(s_filaA, 0, datos, abajo * fila, fila);
            }
        }

        static void Importar(string ruta) => AssetDatabase.ImportAsset(ruta, ImportAssetOptions.ImportRecursive);

        static string Ruta(string archivo)
        {
            // La carpeta de la escena abierta es la carpeta de la técnica.
            string escena = SceneManager.GetActiveScene().path;
            string carpeta = $"{Path.GetDirectoryName(escena).Replace('\\', '/')}/Capturas";
            Directory.CreateDirectory(carpeta);
            return $"{carpeta}/{archivo}";
        }
    }
}
#endif
