namespace Tecnicas
{
    #region Captura: Sin Observer
    public class JugadorMalo
    {
        public int vida = 100;
        public Sistema barra;              // tiene que conocer a cada sistema

        public void RecibirGolpe()
        {
            vida -= 5;
            barra.Reaccionar();
            // ¿Llega el sonido, la cámara o el joystick? Hay que volver acá y agregarlos.
        }
    }
    #endregion
}
