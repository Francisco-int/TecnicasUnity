using System.Collections.Generic;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 04 — SINGLETON
    ///
    /// GUÍA
    /// Propósito: garantizar que exista UNA sola instancia de algo y poder llegar a ella
    ///            desde cualquier script (puntaje, audio, guardado).
    /// Idea: es como el presidente de un club. Hay uno solo, y si aparece otro diciendo
    ///       que es presidente, no se lo acepta.
    ///
    /// Cómo funciona (mirá PuntajeSingleton.cs):
    ///   1) "static Instancia": pertenece a la clase, no a un objeto. Por eso se accede de cualquier lado.
    ///   2) En Awake: si ya hay una instancia, la copia nueva se destruye.
    ///   3) DontDestroyOnLoad: el objeto no se borra al cambiar de escena.
    ///
    /// Qué mirar: cada 2 segundos simulamos "volver a cargar la escena", que trae otra copia del
    /// administrador de puntaje. La torre amarilla muestra los puntos.
    ///   MODO MALO:  se acumulan cubos rojos (copias) y la torre vuelve a cero.
    ///   MODO BUENO: queda un solo cubo verde y la torre sigue creciendo.
    ///
    /// Cuidado: es una variable global. Si todo es Singleton, todo depende de todo y es difícil de probar.
    /// </summary>
    public class T04_Singleton : TechniqueBase
    {
        const float SegundosEntrePuntos = 0.2f;
        const float SegundosEntreCargas = 2f;
        const float AlturaPorPunto = 0.1f;

        public override string Titulo => "04 · Singleton";
        public override string Explicacion =>
            $"Puntos: {Puntos}   |   Administradores vivos: {ContarVivos()}   |   Cargas de escena: {_cargas}\n" +
            "Cada 2 segundos se 'recarga la escena' y aparece otra copia del administrador.\n" +
            "En modo MALO la copia borra tus puntos. En modo BUENO se destruye sola.";

        readonly List<GameObject> _administradores = new List<GameObject>();
        Transform _torre;
        float _proximoPunto, _proximaCarga;
        int _cargas;

        int Puntos
        {
            get
            {
                if (modoBueno) return PuntajeSingleton.Instancia != null ? PuntajeSingleton.Instancia.Puntos : 0;
                return PuntajeSinProteger.Instancia != null ? PuntajeSinProteger.Instancia.puntos : 0;
            }
        }

        void Start()
        {
            _torre = Pintura.Crear(PrimitiveType.Cube, "Torre de puntos", Vector3.zero, Vector3.one, new Color(1f, 0.85f, 0.2f)).transform;
            Pintura.UbicarCamara(new Vector3(0, 5, -15), new Vector3(0, 3, 0));
            Reiniciar();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            if (Time.time >= _proximaCarga) SimularCargaDeEscena();
            if (Time.time >= _proximoPunto) SumarPunto();

            float altura = Mathf.Max(0.05f, Puntos * AlturaPorPunto);
            _torre.localScale = new Vector3(1.5f, altura, 1.5f);
            _torre.position = new Vector3(4f, altura / 2f, 0);
        }

        void SumarPunto()
        {
            _proximoPunto = Time.time + SegundosEntrePuntos;
            // Desde cualquier script, sin buscar nada: eso es lo cómodo del Singleton.
            if (modoBueno) PuntajeSingleton.Instancia.Sumar(1);
            else PuntajeSinProteger.Instancia.puntos++;
        }

        void SimularCargaDeEscena()
        {
            _proximaCarga = Time.time + SegundosEntreCargas;
            _cargas++;

            // En un juego real, esta copia viene dentro de la escena que se vuelve a cargar.
            int lugar = _administradores.Count;
            var posicion = new Vector3(-7f + lugar % 6 * 1.4f, 0.5f + lugar / 6 * 1.4f, 0);
            Color color = modoBueno ? new Color(0.3f, 0.9f, 0.4f) : new Color(0.95f, 0.3f, 0.3f);
            GameObject copia = Pintura.Crear(PrimitiveType.Cube, "Administrador de puntaje", posicion, Vector3.one, color);

            if (modoBueno) copia.AddComponent<PuntajeSingleton>();
            else copia.AddComponent<PuntajeSinProteger>();
            _administradores.Add(copia);
        }

        int ContarVivos()
        {
            _administradores.RemoveAll(a => a == null); // las copias rechazadas ya se destruyeron
            return _administradores.Count;
        }

        protected override void OnModoCambiado() => Reiniciar();

        void Reiniciar()
        {
            BorrarAdministradores();
            _cargas = 0;
            SimularCargaDeEscena();
            _proximoPunto = Time.time + SegundosEntrePuntos;
        }

        void OnDestroy() => BorrarAdministradores();

        void BorrarAdministradores()
        {
            // DestroyImmediate para que la instancia vieja ya no exista cuando se crea la nueva.
            // En un juego se usa Destroy; acá solo sirve para reiniciar la demostración.
            foreach (GameObject administrador in _administradores)
                if (administrador != null) DestroyImmediate(administrador);
            _administradores.Clear();
        }
    }
}
