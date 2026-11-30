namespace CentroAcopio.WinForms.Presentacion
{
    /// <summary>
    /// Métodos de apoyo para llenar y leer controles de los formularios.
    /// </summary>
    internal static class Controles
    {
        /// <summary>
        /// Llena una lista desplegable con los valores indicados y la deja sin selección,
        /// para que el usuario deba elegir. Si conTodos es true agrega primero la opción "Todos".
        /// </summary>
        public static void LlenarCombo(ComboBox combo, string[] valores, bool conTodos = false)
        {
            combo.Items.Clear();

            if (conTodos)
            {
                combo.Items.Add(Catalogo.TODOS);
            }

            foreach (string valor in valores)
            {
                combo.Items.Add(valor);
            }

            combo.SelectedIndex = -1;
        }

        /// <summary>
        /// Convierte el texto del filtro en el valor que se envía a la API:
        /// null (no se envía el parámetro) si no hay selección o se eligió "Todos".
        /// </summary>
        public static string? ValorFiltro(ComboBox combo)
        {
            string? valor = combo.SelectedItem as string;
            return valor == Catalogo.TODOS ? null : valor;
        }

        /// <summary>
        /// Valida letra por letra: solo deja escribir los caracteres permitidos (los de control, como Retroceso, siempre pasan).
        /// </summary>
        public static void FiltrarTecla(KeyPressEventArgs e, Func<char, bool> esPermitida)
        {
            if (!char.IsControl(e.KeyChar) && !esPermitida(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
