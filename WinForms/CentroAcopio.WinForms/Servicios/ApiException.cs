namespace CentroAcopio.WinForms.Servicios
{
    /// <summary>
    /// Error al comunicarse con la API. El mensaje ya está listo para mostrarse al usuario.
    /// </summary>
    public class ApiException : Exception
    {
        /// <summary>
        /// Código HTTP de la respuesta (0 = sin conexión o tiempo agotado).
        /// </summary>
        public int Estado { get; }

        public ApiException(string mensaje, int estado) : base(mensaje)
        {
            Estado = estado;
        }
    }
}
