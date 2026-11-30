using CentroAcopio.WinForms.Servicios;

namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Muestra al usuario los errores de la API y los avisos del sistema de forma clara.
    /// </summary>
    internal static class Mensajes
    {
        /// <summary>
        /// Muestra el mensaje de la API tal como llega, con el ícono según el código de estado:
        /// 400, 404 y 409 son advertencias; la falta de conexión (0) y el 500 son errores.
        /// </summary>
        public static void MostrarError(ApiException ex)
        {
            switch (ex.Estado)
            {
                case 400:
                    MessageBox.Show(ex.Message, "Revise los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case 404:
                    MessageBox.Show(ex.Message, "No encontrado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case 409:
                    MessageBox.Show(ex.Message, "No se puede completar la operación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
                case 0:
                    MessageBox.Show(ex.Message, "Sin conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                default:
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        /// <summary>
        /// Aviso por un dato obvio que falta o es incorrecto (campo vacío, nada seleccionado).
        /// </summary>
        public static void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(mensaje, "Revise los datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// Confirma al usuario que la operación se realizó.
        /// </summary>
        public static void MostrarInformacion(string mensaje)
        {
            MessageBox.Show(mensaje, "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Pregunta Sí/No antes de una acción que no se puede deshacer. Devuelve true si el usuario acepta.
        /// </summary>
        public static bool Confirmar(string pregunta)
        {
            DialogResult respuesta = MessageBox.Show(pregunta, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return respuesta == DialogResult.Yes;
        }
    }
}
