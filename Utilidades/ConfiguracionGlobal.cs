using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaHospitalario.Utilidades
{
    /// <summary>
    /// Configuración global del sistema hospitalario
    /// Implementa el patrón Singleton para mantener una única instancia
    /// </summary>
    public sealed class ConfiguracionGlobal
    {
        private static ConfiguracionGlobal _instancia;
        private static readonly object _lock = new object();

        // Configuraciones del sistema
        public string NombreHospital { get; set; } = "Hospital General Cabo San Lucas";
        public string Version { get; set; } = "1.0.0";
        public Color ColorPrimario { get; set; } = Color.DodgerBlue;
        public Color ColorSecundario { get; set; } = Color.LightGreen;
        public Font FuentePorDefecto { get; set; } = new Font("Arial", 9);
        public string CadenaConexionBD { get; set; } = "Data Source=localhost;Initial Catalog=SistemaHospitalario;Integrated Security=True";

        // Constructor privado para implementar Singleton
        private ConfiguracionGlobal()
        {
            CargarConfiguracion();
        }

        /// <summary>
        /// Obtiene la única instancia de la configuración global
        /// </summary>
        public static ConfiguracionGlobal Instancia
        {
            get
            {
                if (_instancia == null)
                {
                    lock (_lock)
                    {
                        if (_instancia == null)
                            _instancia = new ConfiguracionGlobal();
                    }
                }
                return _instancia;
            }
        }

        /// <summary>
        /// Carga la configuración desde archivo o base de datos
        /// </summary>
        private void CargarConfiguracion()
        {
            try
            {
                // Aquí se cargaría la configuración desde un archivo XML, JSON o base de datos
                // Por simplicidad, usamos valores por defecto
                Console.WriteLine("Configuración cargada exitosamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuración: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Guarda la configuración actual
        /// </summary>
        public void GuardarConfiguracion()
        {
            try
            {
                // Aquí se guardaría la configuración en un archivo o base de datos
                MessageBox.Show("Configuración guardada exitosamente", "Información",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar configuración: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Restaura la configuración por defecto
        /// </summary>
        public void RestaurarDefecto()
        {
            NombreHospital = "Hospital General Cabo San Lucas";
            ColorPrimario = Color.DodgerBlue;
            ColorSecundario = Color.LightGreen;
            FuentePorDefecto = new Font("Arial", 9);
        }
    }
}