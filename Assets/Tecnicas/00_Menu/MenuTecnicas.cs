using UnityEngine;
using UnityEngine.SceneManagement;

namespace Tecnicas
{
    /// <summary>
    /// Escena 0: lista todas las escenas del Build Settings como botones.
    /// Cada técnica nueva que agreguemos aparece sola acá.
    /// </summary>
    public class MenuTecnicas : MonoBehaviour
    {
        Vector2 _scroll;

        void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, 500, Screen.height - 40));
            GUILayout.Label("<size=24><b>Técnicas de Unity</b></size>", new GUIStyle(GUI.skin.label) { richText = true });
            GUILayout.Space(10);

            _scroll = GUILayout.BeginScrollView(_scroll);
            for (int i = 1; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                string ruta = SceneUtility.GetScenePathByBuildIndex(i);
                string nombre = System.IO.Path.GetFileNameWithoutExtension(ruta);
                if (GUILayout.Button(nombre, GUILayout.Height(40)))
                    SceneManager.LoadScene(i);
            }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
    }
}
