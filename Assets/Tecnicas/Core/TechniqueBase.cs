using UnityEngine;

namespace Tecnicas
{
    /// <summary>
    /// Base de todas las técnicas. Cada escena tiene UN script que hereda de esta clase.
    /// - Espacio: alterna entre "modo MALO" y "modo BUENO" para comparar.
    /// - Escape: vuelve al menú.
    /// El texto de Titulo/Explicacion aparece en pantalla (lo dibuja PerfOverlay).
    /// </summary>
    public abstract class TechniqueBase : MonoBehaviour
    {
        public abstract string Titulo { get; }
        public abstract string Explicacion { get; }

        /// <summary>Nombre del ProfilerMarker de la técnica: el contador muestra cuántos ms cuesta.</summary>
        public virtual string Marcador => null;

        /// <summary>false = no mostrar ms ni memoria, para técnicas donde esos números distraen.</summary>
        public virtual bool MostrarRendimiento => true;

        [Tooltip("false = modo MALO, true = modo BUENO")]
        public bool modoBueno;

        public string NombreModo => modoBueno ? "BUENO" : "MALO";

        protected virtual void Update()
        {
            if (Teclas.Bajada(KeyCode.Space))
                CambiarModo(!modoBueno);
        }

        public void CambiarModo(bool bueno)
        {
            if (modoBueno == bueno) return;
            modoBueno = bueno;
            Debug.Log($"[{Titulo}] Cambiaste a modo {NombreModo}");
            OnModoCambiado();
        }

        /// <summary>Se llama cuando cambiás de modo, por si la técnica necesita resetear algo.</summary>
        protected virtual void OnModoCambiado() { }
    }
}
