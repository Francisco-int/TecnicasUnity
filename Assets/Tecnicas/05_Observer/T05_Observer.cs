using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 05 — OBSERVER (OBSERVADOR)
    ///
    /// GUÍA
    /// Propósito: que un objeto avise "me pasó algo" y otros reaccionen, sin que se conozcan.
    /// Idea: es como suscribirse a un canal. No entrás cada minuto a ver si hay video nuevo
    ///       (modo MALO): te suscribís y te llega la notificación (modo BUENO).
    ///
    /// Cómo funciona:
    ///   1) El Jugador declara un evento:      public event Action&lt;int&gt; VidaCambiada;
    ///   2) Cada barra se suscribe:            jugador.VidaCambiada += Mostrar;
    ///   3) Cuando recibe daño, el Jugador avisa: VidaCambiada?.Invoke(Vida);
    ///   4) Al irse, la barra se desuscribe:   jugador.VidaCambiada -= Mostrar;
    ///
    /// Qué mirar: 1000 barras muestran la vida del jugador, que recibe daño una vez por segundo.
    /// Se ve igual en los dos modos, pero compará "Llamadas por segundo".
    ///
    /// La ventaja más grande no es el rendimiento: el Jugador no menciona a las barras.
    /// Podés sumar sonido o logros sin tocar Jugador.cs.
    ///
    /// Cuidado: si no te desuscribís, el evento sigue llamando a un objeto que ya no debería existir.
    /// </summary>
    public class T05_Observer : TechniqueBase
    {
        public override string Titulo => "05 · Observer (eventos)";
        public override string Marcador => "T05.AvisarBarras";
        public override string Explicacion =>
            $"Vida del jugador: {_jugador.Vida}   |   Llamadas por segundo: {_llamadasPorSegundo:N0}\n" +
            $"{cantidadBarras} barras muestran la vida, que cambia una vez por segundo.\n" +
            "MALO: todas preguntan en cada frame. BUENO: esperan el aviso.";

        static readonly ProfilerMarker s_marcador = new ProfilerMarker("T05.AvisarBarras");

        [SerializeField] int cantidadBarras = 1000;

        readonly Jugador _jugador = new Jugador();
        readonly List<BarraDeVida> _barras = new List<BarraDeVida>();
        float _proximoGolpe, _proximoConteo;
        int _llamadas, _llamadasPorSegundo;

        void Start()
        {
            int lado = Mathf.CeilToInt(Mathf.Sqrt(cantidadBarras));
            for (int i = 0; i < cantidadBarras; i++)
            {
                float x = i % lado - lado / 2f, z = i / lado;
                float altura = 2f + 2f * Mathf.PerlinNoise(x * 0.15f + 50f, z * 0.15f);
                Color color = Color.Lerp(new Color(0.2f, 0.6f, 1f), new Color(0.6f, 0.3f, 1f), Mathf.Floor(z / lado * 6f) / 6f);
                GameObject cubo = Pintura.Crear(PrimitiveType.Cube, "Barra", new Vector3(x, 0, z), Vector3.one, color);
                _barras.Add(new BarraDeVida(_jugador, cubo.transform, altura));
            }
            Pintura.UbicarCamara(new Vector3(0, lado * 0.8f, -lado * 0.6f), new Vector3(0, 0, lado * 0.45f));
            _proximoGolpe = _proximoConteo = Time.time + 1f;
            if (modoBueno) OnModoCambiado();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio

            using (s_marcador.Auto())
            {
                if (Time.time >= _proximoGolpe)
                {
                    _proximoGolpe += 1f;
                    _jugador.RecibirDanio(20);              // en modo BUENO, esto avisa a las barras
                    if (modoBueno) _llamadas += _barras.Count;
                }
                if (!modoBueno) PreguntarTodas();
            }

            if (Time.time >= _proximoConteo)
            {
                _proximoConteo += 1f;
                _llamadasPorSegundo = _llamadas;
                _llamadas = 0;
            }
        }

        void PreguntarTodas()
        {
            // Equivale a que cada barra tenga su propio Update preguntando "¿cambió la vida?".
            foreach (BarraDeVida barra in _barras) barra.Preguntar();
            _llamadas += _barras.Count;
        }

        protected override void OnModoCambiado()
        {
            foreach (BarraDeVida barra in _barras)
            {
                if (modoBueno) barra.Suscribirse();
                else barra.Desuscribirse();
            }
            _llamadas = _llamadasPorSegundo = 0;
            _proximoConteo = Time.time + 1f;
        }

        void OnDestroy()
        {
            foreach (BarraDeVida barra in _barras) barra.Desuscribirse();
        }
    }
}
