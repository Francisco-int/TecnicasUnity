using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// TÉCNICA 06 — STATE MACHINE (MÁQUINA DE ESTADOS)
    ///
    /// GUÍA
    /// Propósito: ordenar comportamientos que se excluyen entre sí (patrullar, perseguir, atacar).
    /// Idea: es como un semáforo. Está en verde, amarillo o rojo, nunca en dos a la vez,
    ///       y cada color sabe cuál sigue.
    ///
    /// Cómo funciona:
    ///   1) IEstado define Entrar, Actualizar y Salir.
    ///   2) Cada comportamiento es una clase que cumple esa interfaz (EstadosDelEnemigo.cs).
    ///   3) MaquinaDeEstados guarda UN estado actual. Al cambiar: Salir del viejo, Entrar al nuevo.
    ///
    /// Qué mirar: la esfera azul es el jugador; el cubo es el enemigo.
    ///   VERDE patrulla, AMARILLO persigue, ROJO ataca (gira).
    ///   MODO MALO: usa bools. Alguien se olvidó de apagar dos, y el enemigo queda
    ///              girando mientras camina. Se pinta MAGENTA cuando se contradice.
    ///   MODO BUENO: el mismo error no se puede escribir, porque hay un solo estado.
    ///
    /// Esta técnica no mejora los ms: mejora el orden del código. No todo es rendimiento.
    /// </summary>
    public class T06_StateMachine : TechniqueBase
    {
        public override string Titulo => "06 · State Machine";
        public override string Explicacion =>
            $"Estado: {_descripcion}\nTiempo contradiciéndose: {_segundosContradictorios:0.0} s\n" +
            "Verde = patrulla, amarillo = persigue, rojo = ataca, magenta = bug.\n" +
            "En modo BUENO, la Consola muestra cada cambio de estado.";

        Transform _jugador;
        GameObject _cuerpo;
        Enemigo _enemigo;
        CerebroConBools _conBools;
        CerebroConEstados _conEstados;
        float _angulo;
        float _segundosContradictorios;
        string _descripcion = "";

        void Start()
        {
            Pintura.Crear(PrimitiveType.Cube, "Piso", new Vector3(0, -0.55f, 0), new Vector3(24, 0.1f, 18), new Color(0.25f, 0.27f, 0.3f));
            _jugador = Pintura.Crear(PrimitiveType.Sphere, "Jugador", Vector3.zero, Vector3.one, new Color(0.2f, 0.5f, 1f)).transform;
            _cuerpo = Pintura.Crear(PrimitiveType.Cube, "Enemigo", Vector3.zero, Vector3.one, Color.green);
            Pintura.UbicarCamara(new Vector3(0, 15, -13), new Vector3(0, 0, 1));
            Reiniciar();
        }

        protected override void Update()
        {
            base.Update(); // maneja la tecla Espacio
            MoverJugador();

            if (modoBueno)
            {
                _conEstados.Maquina.Actualizar();
                _descripcion = NombreDe(_conEstados.Maquina.Actual);
            }
            else
            {
                _conBools.Actualizar();
                _descripcion = _conBools.Descripcion;
                if (_conBools.SeContradice) _segundosContradictorios += Time.deltaTime;
                PintarSegunBools();
            }
        }

        void MoverJugador()
        {
            // Da vueltas acelerando y frenando: a veces lo alcanzan y a veces se escapa.
            float velocidad = 7f - 5f * Mathf.Sin(_angulo * 2f);
            _angulo += velocidad / 7f * Time.deltaTime;
            _jugador.position = new Vector3(Mathf.Cos(_angulo) * 9f, 0, Mathf.Sin(_angulo) * 4f);
        }

        void PintarSegunBools()
        {
            Color color = _conBools.SeContradice ? Color.magenta
                : _descripcion.StartsWith("Patrullar") ? Color.green
                : Color.yellow;
            _enemigo.Pintar(color);
        }

        protected override void OnModoCambiado() => Reiniciar();

        void Reiniciar()
        {
            _angulo = 0f;
            _segundosContradictorios = 0f;
            _cuerpo.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            _enemigo = new Enemigo(_cuerpo, _jugador);
            _conBools = new CerebroConBools(_enemigo);
            _conEstados = new CerebroConEstados(_enemigo);
            _conEstados.Maquina.Cambio += (anterior, nuevo) =>
                Debug.Log($"[T06] {NombreDe(anterior)} → {NombreDe(nuevo)}");
        }

        static string NombreDe(IEstado estado) => estado.GetType().Name.Replace("Estado", "");
    }
}
