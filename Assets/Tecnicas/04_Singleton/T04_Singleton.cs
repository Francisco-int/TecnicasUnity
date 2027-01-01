using System.Collections.Generic;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 04 — SINGLETON
    ///
    /// GUÍA
    /// Un Singleton son DOS ideas juntas:
    ///   1) Acceso fácil: se llega desde cualquier script con GameManager.Instancia.
    ///   2) Uno solo:     si aparece otro, se destruye.
    /// Si falta la segunda, es una referencia global y no un Singleton.
    ///
    /// Para aprender la técnica alcanza con leer GameManager.cs y GameManagerMalo.cs.
    /// Este script solo arma la escena: suma puntos y cada tanto crea otro manager.
    ///
    /// Qué mirar: el cubo naranja es el que está en "Instancia". El número son sus puntos.
    ///   MODO MALO:  llega otro manager y reemplaza al anterior. Los puntos arrancan de cero.
    ///   MODO BUENO: llega otro manager y se destruye solo. Los puntos siguen subiendo.
    /// </summary>
    public class T04_Singleton : TechniqueBase
    {
        const float SegundosEntrePuntos = 0.2f;
        const float SegundosEntreManagers = 1.6f;
        const int LugaresEnPantalla = 5;

        static readonly Color s_naranja = new Color(1f, 0.6f, 0.2f);
        static readonly Color s_gris = new Color(0.45f, 0.45f, 0.45f);

        public override string Titulo => "04 · Singleton";
        public override bool MostrarRendimiento => false;
        public override string Explicacion => $"Managers que llegaron: <b>{_llegaron}</b>";

        readonly List<GameObject> _objetos = new List<GameObject>();
        float _proximoPunto, _proximoManager;
        int _llegaron;

        void Start()
        {
            Pintura.UbicarCamara(new Vector3(0, 0, -9), Vector3.zero);
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = 4.7f;
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.13f, 0.16f, 0.22f);
            Reiniciar();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            _proximoPunto -= Time.deltaTime;
            if (_proximoPunto <= 0) SumarPunto();

            _proximoManager -= Time.deltaTime;
            if (_proximoManager <= 0)
            {
                if (_llegaron == LugaresEnPantalla) Reiniciar(); // no entran más: empezar de nuevo
                else LlegaUnManager();
            }
            Dibujar();
        }

        void SumarPunto()
        {
            _proximoPunto = SegundosEntrePuntos;
            if (modoBueno) GameManager.Instancia.puntos++;
            else GameManagerMalo.Instancia.puntos++;
        }

        // En un juego real, el segundo manager suele aparecer al volver a cargar una escena.
        void LlegaUnManager()
        {
            _proximoManager = SegundosEntreManagers;
            var lugar = new Vector3(-6f + _llegaron * 3f, 0, 0);
            _llegaron++;

            GameObject cubo = Pintura.Crear(PrimitiveType.Cube, $"Manager {_llegaron}", lugar, Vector3.one * 2f, s_gris);
            Pintura.Escribir(cubo.transform, "0");
            _objetos.Add(cubo);

            if (modoBueno) cubo.AddComponent<GameManager>();
            else cubo.AddComponent<GameManagerMalo>();

            if (modoBueno && _llegaron > 1) AnotarDestruido(lugar);
        }

        // ---- De acá para abajo es solo dibujo: no hace falta leerlo ----

        void Dibujar()
        {
            foreach (GameObject objeto in _objetos)
            {
                if (objeto == null) continue;
                if (objeto.TryGetComponent(out GameManager bueno))
                    Mostrar(objeto, bueno.puntos, bueno == GameManager.Instancia);
                else if (objeto.TryGetComponent(out GameManagerMalo malo))
                    Mostrar(objeto, malo.puntos, malo == GameManagerMalo.Instancia);
            }
        }

        static void Mostrar(GameObject cubo, int puntos, bool esLaInstancia)
        {
            cubo.GetComponentInChildren<TextMesh>().text = puntos.ToString();
            Pintura.Pintar(cubo.GetComponent<Renderer>(), esLaInstancia ? s_naranja : s_gris);
        }

        void AnotarDestruido(Vector3 lugar)
        {
            var cartel = new GameObject("Cartel");
            cartel.transform.position = lugar;
            Pintura.Escribir(cartel.transform, "se\ndestruyó");
            var letras = cartel.GetComponentInChildren<TextMesh>();
            letras.color = new Color(1f, 0.5f, 0.5f);
            letras.alignment = TextAlignment.Center;
            _objetos.Add(cartel);
        }

        protected override void OnModoCambiado() => Reiniciar();

        void OnDestroy() => Borrar();

        void Reiniciar()
        {
            Borrar();
            _llegaron = 0;
            _proximoPunto = SegundosEntrePuntos;
            LlegaUnManager();
        }

        void Borrar()
        {
            // DestroyImmediate: el manager viejo tiene que desaparecer ANTES de crear el nuevo.
            // Es solo para reiniciar la demostración; en un juego se usa Destroy.
            foreach (GameObject objeto in _objetos)
                if (objeto != null) DestroyImmediate(objeto);
            _objetos.Clear();
        }
    }
}
