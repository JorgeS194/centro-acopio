using CentroAcopio.WinForms.Presentacion;

namespace CentroAcopio.WinForms
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Red de seguridad: si algo no previsto falla, se avisa al usuario en lugar de cerrar el programa.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
                MessageBox.Show("Ocurrió un error inesperado: " + e.Exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new FrmMenuPrincipal());
        }
    }
}
