using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Tecnicas.EditorTools
{
    /// <summary>
    /// Cada técnica vive en su propia carpeta: script, ficha, escena y capturas.
    /// Para sumar una: crear la carpeta "NN_Nombre" con un script que herede de TechniqueBase
    /// y usar el menú "Técnicas > Crear o actualizar escenas". No hay ninguna lista que editar.
    /// </summary>
    public static class TecnicasSetup
    {
        public const string Raiz = "Assets/Tecnicas";
        const string RutaMenu = Raiz + "/00_Menu/00_Menu.unity";

        public readonly struct Tecnica
        {
            public readonly string Nombre;      // nombre de la carpeta, por ejemplo "01_Medir"
            public readonly string Carpeta;
            public readonly Type Tipo;
            public string Escena => $"{Carpeta}/{Nombre}.unity";

            public Tecnica(string carpeta, Type tipo)
            {
                Carpeta = carpeta;
                Nombre = Path.GetFileName(carpeta);
                Tipo = tipo;
            }
        }

        /// <summary>Busca todos los scripts que heredan de TechniqueBase, ordenados por carpeta.</summary>
        public static List<Tecnica> Buscar()
        {
            var lista = new List<Tecnica>();
            foreach (string guid in AssetDatabase.FindAssets("t:MonoScript", new[] { Raiz }))
            {
                string ruta = AssetDatabase.GUIDToAssetPath(guid);
                Type tipo = AssetDatabase.LoadAssetAtPath<MonoScript>(ruta).GetClass();
                if (tipo != null && !tipo.IsAbstract && tipo.IsSubclassOf(typeof(TechniqueBase)))
                    lista.Add(new Tecnica(Path.GetDirectoryName(ruta).Replace('\\', '/'), tipo));
            }
            return lista.OrderBy(t => t.Nombre, StringComparer.Ordinal).ToList();
        }

        [MenuItem("Técnicas/Crear o actualizar escenas", priority = 0)]
        public static void CrearEscenas()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            CrearEscena(RutaMenu, "Menu", typeof(MenuTecnicas));
            foreach (var tecnica in Buscar())
                CrearEscena(tecnica.Escena, tecnica.Nombre, tecnica.Tipo, typeof(PerfOverlay));

            ActualizarListaDeEscenas();
            EditorSceneManager.OpenScene(RutaMenu);
            Debug.Log("Técnicas: escenas listas. Dale Play desde 00_Menu.");
        }

        static void CrearEscena(string ruta, string nombre, params Type[] componentes)
        {
            if (File.Exists(ruta)) return; // si ya existe, no la pisa
            var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            new GameObject(nombre, componentes);
            EditorSceneManager.SaveScene(escena, ruta);
        }

        // El menú del juego muestra las escenas del Build Settings: se revisa sola en cada compilación.
        [InitializeOnLoadMethod]
        static void AlCargarElEditor() => EditorApplication.delayCall += () =>
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode) ActualizarListaDeEscenas();
        };

        static void ActualizarListaDeEscenas()
        {
            string[] rutas = Buscar().Select(t => t.Escena).Prepend(RutaMenu).Where(File.Exists).ToArray();
            if (rutas.SequenceEqual(EditorBuildSettings.scenes.Select(e => e.path))) return;

            EditorBuildSettings.scenes = rutas.Select(r => new EditorBuildSettingsScene(r, true)).ToArray();
            AssetDatabase.SaveAssets(); // guarda la lista en disco
        }
    }
}
