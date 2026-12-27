using System;

namespace Tecnicas
{
    #region Captura: La maquina de estados
    public interface IEstado
    {
        void Entrar();       // una vez, al empezar
        void Actualizar();   // en cada frame
        void Salir();        // una vez, al terminar
    }

    /// <summary>Guarda UN solo estado actual: es imposible estar en dos a la vez.</summary>
    public class MaquinaDeEstados
    {
        public IEstado Actual { get; private set; }
        public event Action<IEstado, IEstado> Cambio;

        public void CambiarA(IEstado nuevo)
        {
            IEstado anterior = Actual;
            anterior?.Salir();
            Actual = nuevo;
            nuevo.Entrar();
            Cambio?.Invoke(anterior, nuevo);
        }

        public void Actualizar() => Actual.Actualizar();
    }
    #endregion
}
