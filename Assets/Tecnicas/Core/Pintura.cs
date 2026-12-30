using System.Collections.Generic;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>Ayuda para armar las escenas: crea figuras de colores sin collider.</summary>
    public static class Pintura
    {
        static readonly Dictionary<Color, Material> s_materiales = new Dictionary<Color, Material>();

        public static GameObject Crear(PrimitiveType forma, string nombre, Vector3 posicion, Vector3 escala, Color color)
        {
            var go = GameObject.CreatePrimitive(forma);
            go.name = nombre;
            go.transform.position = posicion;
            go.transform.localScale = escala;
            Object.Destroy(go.GetComponent<Collider>()); // no usamos físicas en estas escenas
            Pintar(go.GetComponent<Renderer>(), color);
            return go;
        }

        /// <summary>Un material compartido por color: no crea copias nuevas cada vez que se pinta.</summary>
        public static void Pintar(Renderer rend, Color color)
        {
            if (!s_materiales.TryGetValue(color, out var material) || material == null)
            {
                material = new Material(rend.sharedMaterial) { color = color };
                s_materiales[color] = material;
            }
            rend.sharedMaterial = material;
        }

        /// <summary>Pone un texto delante de un objeto, mirando a la cámara.</summary>
        public static void Escribir(Transform padre, string texto)
        {
            var letras = new GameObject("Texto").AddComponent<TextMesh>();
            letras.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            letras.GetComponent<MeshRenderer>().sharedMaterial = letras.font.material;
            letras.text = texto;
            letras.fontSize = 60;
            letras.characterSize = 0.08f;
            letras.anchor = TextAnchor.MiddleCenter;
            letras.color = Color.black;
            letras.transform.SetParent(padre, false);
            letras.transform.localPosition = Vector3.back * 0.6f;
        }

        public static void UbicarCamara(Vector3 posicion, Vector3 mirarA)
        {
            Camera.main.transform.position = posicion;
            Camera.main.transform.LookAt(mirarA);
        }
    }
}
