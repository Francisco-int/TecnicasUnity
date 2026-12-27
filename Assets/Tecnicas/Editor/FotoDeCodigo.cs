using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Tecnicas.EditorTools
{
    /// <summary>
    /// Convierte partes de un script en imágenes PNG con colores, listas para publicar.
    /// Fotografía todo lo que esté entre "#region Captura: Un título" y "#endregion".
    /// </summary>
    public static class FotoDeCodigo
    {
        const int TamanoLetra = 26;
        const int Margen = 48;
        const int AltoTitulo = 72;

        static readonly Color Fondo = new Color32(30, 30, 30, 255);
        static readonly Regex InicioRegion = new Regex(@"^\s*#region\s+Captura:\s*(.+?)\s*$");
        static readonly Regex FinRegion = new Regex(@"^\s*#endregion");

        // El orden importa: un comentario o un string se pinta entero, sin mirar lo que tiene adentro.
        static readonly Regex Tokens = new Regex(
            @"(?<comentario>//.*$)" +
            @"|(?<texto>\$?""(?:\\.|[^""\\])*"")" +
            @"|(?<numero>\b\d[\d_.]*f?\b)" +
            @"|(?<clave>\b(?:using|namespace|public|private|protected|internal|static|readonly|const|class|struct|interface|abstract|virtual|override|sealed|event|void|int|float|double|bool|string|var|new|return|if|else|for|foreach|in|while|switch|case|break|continue|default|true|false|null|this|base|typeof|out|ref|get|set|is|yield|where)\b)" +
            @"|(?<tipo>\b[A-Z]\w*(?=\s*(?:<|\s[a-z_]\w*|\[\]))|(?<=new\s)[A-Z]\w*)" +
            @"|(?<metodo>\b[A-Za-z_]\w*(?=\())");

        static readonly Dictionary<string, string> Colores = new Dictionary<string, string>
        {
            ["comentario"] = "#6A9955", ["texto"] = "#CE9178", ["numero"] = "#B5CEA8",
            ["clave"] = "#569CD6", ["tipo"] = "#4EC9B0", ["metodo"] = "#DCDCAA",
        };

        /// <summary>Saca una foto por cada región "Captura" de los scripts de la carpeta.</summary>
        public static int Fotografiar(TecnicasSetup.Tecnica tecnica)
        {
            int fotos = 0;
            Directory.CreateDirectory($"{tecnica.Carpeta}/Capturas");
            foreach (string script in Directory.GetFiles(tecnica.Carpeta, "*.cs").OrderBy(r => r))
            {
                foreach (var (titulo, lineas) in LeerRegiones(script))
                {
                    string archivo = Regex.Replace(titulo.ToLowerInvariant(), @"\W+", "_").Trim('_');
                    string ruta = $"{tecnica.Carpeta}/Capturas/codigo_{archivo}.png";
                    File.WriteAllBytes(ruta, Dibujar($"{Path.GetFileName(script)}  —  {titulo}", lineas));
                    AssetDatabase.ImportAsset(ruta);
                    fotos++;
                }
            }
            Debug.Log($"[Captura] {tecnica.Nombre}: {fotos} fotos de código en {tecnica.Carpeta}/Capturas");
            return fotos;
        }

        static IEnumerable<(string titulo, List<string> lineas)> LeerRegiones(string script)
        {
            string titulo = null;
            var lineas = new List<string>();
            foreach (string linea in File.ReadAllLines(script))
            {
                var inicio = InicioRegion.Match(linea);
                if (inicio.Success)
                {
                    titulo = inicio.Groups[1].Value;
                    lineas = new List<string>();
                }
                else if (titulo != null && FinRegion.IsMatch(linea))
                {
                    yield return (titulo, QuitarSangria(lineas));
                    titulo = null;
                }
                else if (titulo != null)
                {
                    lineas.Add(linea.Replace("\t", "    ").TrimEnd());
                }
            }
        }

        static List<string> QuitarSangria(List<string> lineas)
        {
            while (lineas.Count > 0 && lineas[0].Length == 0) lineas.RemoveAt(0);
            while (lineas.Count > 0 && lineas[lineas.Count - 1].Length == 0) lineas.RemoveAt(lineas.Count - 1);
            int sangria = lineas.Where(l => l.Length > 0).Select(l => l.Length - l.TrimStart().Length).DefaultIfEmpty(0).Min();
            return lineas.Select(l => l.Length >= sangria ? l.Substring(sangria) : l).ToList();
        }

        static string Colorear(string linea) => Tokens.Replace(linea, m =>
        {
            foreach (var par in Colores)
                if (m.Groups[par.Key].Success) return $"<color={par.Value}>{m.Value}</color>";
            return m.Value;
        });

        // Escribe el texto en una escena temporal invisible y lo fotografía con una cámara.
        static byte[] Dibujar(string titulo, List<string> lineas)
        {
            var escena = EditorSceneManager.NewPreviewScene();
            var fuente = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Menlo", "DejaVu Sans Mono", "Courier New" }, TamanoLetra);
            RenderTexture destino = null;
            Texture2D foto = null;
            try
            {
                var codigo = CrearTexto(escena, fuente, string.Join("\n", lineas.Select(Colorear)), new Color32(212, 212, 212, 255));
                var encabezado = CrearTexto(escena, fuente, titulo, new Color32(150, 150, 150, 255));

                Vector3 tamanoCodigo = codigo.GetComponent<Renderer>().bounds.size;
                float anchoTexto = Mathf.Max(tamanoCodigo.x, encabezado.GetComponent<Renderer>().bounds.size.x);
                int ancho = Mathf.CeilToInt(anchoTexto) + Margen * 2;
                int alto = Mathf.CeilToInt(tamanoCodigo.y) + AltoTitulo + Margen * 2;

                encabezado.transform.position = new Vector3(Margen, -Margen, 0);
                codigo.transform.position = new Vector3(Margen, -Margen - AltoTitulo, 0);

                var objetoCamara = new GameObject("Camara");
                EditorSceneManager.MoveGameObjectToScene(objetoCamara, escena);
                var camara = objetoCamara.AddComponent<Camera>();
                camara.scene = escena;
                camara.clearFlags = CameraClearFlags.SolidColor;
                camara.backgroundColor = Fondo;
                camara.orthographic = true;
                camara.orthographicSize = alto / 2f; // 1 unidad = 1 píxel
                camara.nearClipPlane = 0.1f;
                camara.farClipPlane = 20f;
                camara.transform.position = new Vector3(ancho / 2f, -alto / 2f, -10f);

                destino = new RenderTexture(ancho, alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                camara.targetTexture = destino;
                camara.Render();
                camara.targetTexture = null;

                var anterior = RenderTexture.active;
                RenderTexture.active = destino;
                foto = new Texture2D(ancho, alto, TextureFormat.RGB24, false);
                foto.ReadPixels(new Rect(0, 0, ancho, alto), 0, 0);
                RenderTexture.active = anterior;
                return foto.EncodeToPNG();
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(escena);
                Object.DestroyImmediate(fuente);
                if (destino != null) Object.DestroyImmediate(destino);
                if (foto != null) Object.DestroyImmediate(foto);
            }
        }

        static TextMesh CrearTexto(UnityEngine.SceneManagement.Scene escena, Font fuente, string texto, Color color)
        {
            var go = new GameObject("Texto", typeof(MeshRenderer), typeof(TextMesh));
            EditorSceneManager.MoveGameObjectToScene(go, escena);
            var malla = go.GetComponent<TextMesh>();
            malla.font = fuente;
            malla.fontSize = TamanoLetra;
            malla.characterSize = 10f; // con 10, un píxel de la letra mide una unidad
            malla.richText = true;
            malla.color = color;
            malla.text = texto;
            go.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
            return malla;
        }
    }
}
