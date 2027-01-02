using System.Collections.Generic;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 05 — OBSERVER
    ///
    /// GUÍA
    /// Uno avisa "me pasó algo" y reaccionan todos los que se suscribieron.
    /// El que avisa no sabe quién lo escucha.
    /// Es como un canal de YouTube: publica un video y avisa; vos elegís suscribirte.
    ///
    /// Para aprender la técnica alcanza con leer Jugador.cs, JugadorMalo.cs y Sistema.cs.
    /// Este script solo arma la escena: pega golpes y va sumando sistemas nuevos.
    ///
    /// Qué mirar: el cubo azul es el jugador. Abajo llegan sistemas nuevos. Se ponen naranjas
    /// cuando se enteran del golpe, y el número cuenta cuántas veces se enteraron.
    ///   MODO MALO:  solo se entera la barra, la única que el jugador conoce.
    ///   MODO BUENO: cada uno se suscribe al llegar y se entera desde ese momento.
    ///
    /// Cuidado: los avisos no se guardan. El que llega tarde se perdió los golpes anteriores.
    /// </summary>
    public class T05_Observer : TechniqueBase
    {
        const float SegundosEntreGolpes = 0.6f;
        const float SegundosEntreSistemas = 1.2f;
        const float SegundosEncendido = 0.3f;

        static readonly string[] s_nombres = { "Barra", "Sonido", "Cámara", "Joystick" };
        static readonly Color s_azul = new Color(0.3f, 0.6f, 1f);
        static readonly Color s_rojo = new Color(0.95f, 0.3f, 0.3f);
        static readonly Color s_naranja = new Color(1f, 0.6f, 0.2f);
        static readonly Color s_gris = new Color(0.45f, 0.45f, 0.45f);

        public override string Titulo => "05 · Observer";
        public override bool MostrarRendimiento => false;
        public override string Explicacion => $"Golpes recibidos: <b>{_golpes}</b>";

        readonly List<Sistema> _sistemas = new List<Sistema>();
        readonly List<GameObject> _carteles = new List<GameObject>();
        Jugador _jugador;
        JugadorMalo _jugadorMalo;
        GameObject _cuboJugador;
        float _proximoGolpe, _proximoSistema, _ultimoGolpe;
        int _golpes;

        void Start()
        {
            Pintura.UbicarCamara(new Vector3(0, 0, -9), Vector3.zero);
            Camera.main.orthographic = true;
            Camera.main.orthographicSize = 4.7f;
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.13f, 0.16f, 0.22f);

            _cuboJugador = Pintura.Crear(PrimitiveType.Cube, "Jugador", new Vector3(0, 1.2f, 0), Vector3.one * 2f, s_azul);
            Pintura.Escribir(_cuboJugador.transform, "100");
            CrearCartel("Jugador", new Vector3(0, -0.2f, 0));
            Reiniciar();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            _proximoSistema -= Time.deltaTime;
            if (_proximoSistema <= 0 && _sistemas.Count < s_nombres.Length) LlegaUnSistema();

            _proximoGolpe -= Time.deltaTime;
            if (_proximoGolpe <= 0) Golpear();

            Dibujar();
        }

        void Golpear()
        {
            _proximoGolpe = SegundosEntreGolpes;
            _ultimoGolpe = Time.time;
            _golpes++;
            if (modoBueno) _jugador.RecibirGolpe();
            else _jugadorMalo.RecibirGolpe();

            if (Vida() <= 0) Reiniciar();
        }

        void LlegaUnSistema()
        {
            _proximoSistema = SegundosEntreSistemas;
            int lugar = _sistemas.Count;
            var posicion = new Vector3(-4.8f + lugar * 3.2f, -2f, 0);

            GameObject cubo = Pintura.Crear(PrimitiveType.Cube, s_nombres[lugar], posicion, Vector3.one * 1.6f, s_gris);
            Pintura.Escribir(cubo.transform, "0");
            _carteles.Add(CrearCartel(s_nombres[lugar], posicion + Vector3.down * 1.3f));

            Sistema sistema = cubo.AddComponent<Sistema>();
            _sistemas.Add(sistema);

            if (modoBueno) sistema.Suscribirse(_jugador);       // se anota solo
            else if (lugar == 0) _jugadorMalo.barra = sistema;  // el jugador solo conoce a la barra
        }

        int Vida()
        {
            if (modoBueno) return _jugador.vida;
            return _jugadorMalo.vida;
        }

        // ---- De acá para abajo es solo dibujo y reinicio: no hace falta leerlo ----

        void Dibujar()
        {
            Mostrar(_cuboJugador, Vida(), Time.time - _ultimoGolpe < SegundosEncendido ? s_rojo : s_azul);
            foreach (Sistema sistema in _sistemas)
            {
                bool encendido = sistema.vecesQueReacciono > 0 && Time.time - sistema.ultimaReaccion < SegundosEncendido;
                Mostrar(sistema.gameObject, sistema.vecesQueReacciono, encendido ? s_naranja : s_gris);
            }
        }

        static void Mostrar(GameObject cubo, int numero, Color color)
        {
            cubo.GetComponentInChildren<TextMesh>().text = numero.ToString();
            Pintura.Pintar(cubo.GetComponent<Renderer>(), color);
        }

        static GameObject CrearCartel(string texto, Vector3 posicion)
        {
            var cartel = new GameObject("Cartel " + texto);
            cartel.transform.position = posicion;
            Pintura.Escribir(cartel.transform, texto);
            cartel.GetComponentInChildren<TextMesh>().color = Color.white;
            return cartel;
        }

        protected override void OnModoCambiado() => Reiniciar();

        void Reiniciar()
        {
            foreach (Sistema sistema in _sistemas) Destroy(sistema.gameObject);
            foreach (GameObject cartel in _carteles) Destroy(cartel);
            _sistemas.Clear();
            _carteles.Clear();

            _jugador = new Jugador();
            _jugadorMalo = new JugadorMalo();
            _golpes = 0;
            _ultimoGolpe = -1f;
            _proximoGolpe = SegundosEntreGolpes;
            LlegaUnSistema();
        }
    }
}
