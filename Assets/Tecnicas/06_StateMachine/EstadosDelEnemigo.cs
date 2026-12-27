using UnityEngine;

namespace Tecnicas
{
    /// <summary>MODO BUENO: cada comportamiento es una clase y sabe a qué estado puede pasar.</summary>
    public class CerebroConEstados
    {
        public readonly MaquinaDeEstados Maquina = new MaquinaDeEstados();
        public readonly IEstado Patrullar, Perseguir, Atacar;

        public CerebroConEstados(Enemigo enemigo)
        {
            // Se crean una sola vez y se reutilizan: cambiar de estado no genera basura.
            Patrullar = new EstadoPatrullar(enemigo, this);
            Perseguir = new EstadoPerseguir(enemigo, this);
            Atacar = new EstadoAtacar(enemigo, this);
            Maquina.CambiarA(Patrullar);
        }
    }

    public class EstadoPatrullar : IEstado
    {
        readonly Enemigo _enemigo;
        readonly CerebroConEstados _cerebro;

        public EstadoPatrullar(Enemigo enemigo, CerebroConEstados cerebro) { _enemigo = enemigo; _cerebro = cerebro; }

        public void Entrar() => _enemigo.Pintar(Color.green);

        public void Actualizar()
        {
            _enemigo.CaminarPatrulla();
            if (_enemigo.Distancia < Enemigo.DistanciaVer) _cerebro.Maquina.CambiarA(_cerebro.Perseguir);
        }

        public void Salir() { }
    }

    #region Captura: Un estado
    public class EstadoPerseguir : IEstado
    {
        readonly Enemigo _enemigo;
        readonly CerebroConEstados _cerebro;

        public EstadoPerseguir(Enemigo enemigo, CerebroConEstados cerebro) { _enemigo = enemigo; _cerebro = cerebro; }

        public void Entrar() => _enemigo.Pintar(Color.yellow);

        public void Actualizar()
        {
            _enemigo.CorrerAlObjetivo();

            float distancia = _enemigo.Distancia;
            if (distancia < Enemigo.DistanciaAtacar) _cerebro.Maquina.CambiarA(_cerebro.Atacar);
            else if (distancia > Enemigo.DistanciaPerder) _cerebro.Maquina.CambiarA(_cerebro.Patrullar);
        }

        public void Salir() { }
    }
    #endregion

    public class EstadoAtacar : IEstado
    {
        readonly Enemigo _enemigo;
        readonly CerebroConEstados _cerebro;

        public EstadoAtacar(Enemigo enemigo, CerebroConEstados cerebro) { _enemigo = enemigo; _cerebro = cerebro; }

        public void Entrar() => _enemigo.Pintar(Color.red);

        public void Actualizar()
        {
            _enemigo.Golpear();
            // Se aleja un poco más de lo que pide para atacar: evita que cambie de estado en cada frame.
            if (_enemigo.Distancia > Enemigo.DistanciaAtacar + 0.5f) _cerebro.Maquina.CambiarA(_cerebro.Perseguir);
        }

        public void Salir() { }
    }
}
