using System;
using System.Windows.Forms;
using SistemaHospitalario.Formularios;

namespace SistemaHospitalario
{
    /// <summary>
    /// Punto de entrada principal del Sistema Hospitalario
    /// Programación Orientada a Objetos - UNIDEP
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Configuración de la aplicación para alta resolución DPI
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // Mostrar splash screen (simulado)
                MostrarSplashScreen();

                // Inicializar y ejecutar el formulario principal
                Application.Run(new FormPrincipalSimple());
            }
            catch (Exception ex)
            {
                // Manejo global de excepciones
                MessageBox.Show(
                    $"Error crítico en la aplicación:\n{ex.Message}\n\nLa aplicación se cerrará.",
                    "Error del Sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Simula la pantalla de inicio del sistema
        /// </summary>
        private static void MostrarSplashScreen()
        {
            // En una implementación real, aquí se mostraría un splash screen
            // Por simplicidad, solo mostramos un mensaje
            MessageBox.Show(
                "Sistema Hospitalario v1.0\n\n" +
                "Desarrollado para UNIDEP\n" +
                "Programación Orientada a Objetos\n\n" +
                "Iniciando sistema...",
                "Sistema Hospitalario",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}