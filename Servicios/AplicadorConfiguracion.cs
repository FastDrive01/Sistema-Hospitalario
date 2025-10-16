using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;
using SistemaHospitalario.Modelos;
using SistemaHospitalario.Datos;

namespace SistemaHospitalario.Servicios
{
    public static class AplicadorConfiguracion
    {
        private static ConfiguracionSistema _configuracionActual;
        
        /// <summary>
        /// Obtiene la configuración actual del sistema
        /// </summary>
        public static ConfiguracionSistema ConfiguracionActual 
        { 
            get 
            { 
                if (_configuracionActual == null)
                {
                    _configuracionActual = ConfiguracionSistema.CargarConfiguracion();
                }
                return _configuracionActual; 
            } 
        }
        
        /// <summary>
        /// Recarga la configuración desde la base de datos
        /// </summary>
        public static void RecargarConfiguracion()
        {
            _configuracionActual = ConfiguracionSistema.CargarConfiguracion();
            Application.DoEvents();
        }
        
        /// <summary>
        /// Aplica la configuración actual a todo el sistema
        /// </summary>
        public static void AplicarConfiguracionGlobal()
        {
            try
            {
                RecargarConfiguracion();
                
                // Aplicar a todos los formularios abiertos
                foreach (Form formulario in Application.OpenForms)
                {
                    AplicarConfiguracionAFormulario(formulario);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar configuración global: {ex.Message}",
                              "Error de Configuración",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }
        
        /// <summary>
        /// Aplica la configuración a un formulario específico
        /// </summary>
        /// <param name="formulario">Formulario al que aplicar la configuración</param>
        public static void AplicarConfiguracionAFormulario(Form formulario)
        {
            if (formulario == null || ConfiguracionActual == null) return;
            
            try
            {
                // Aplicar tema y colores
                AplicarTemaYColores(formulario);
                
                // Aplicar fuente
                AplicarFuente(formulario);
                
                // Configurar animaciones (si están habilitadas)
                ConfigurarAnimaciones(formulario);
                
                formulario.Refresh();
            }
            catch (Exception ex)
            {
                // Error silencioso para no interrumpir la aplicación
                System.Diagnostics.Debug.WriteLine($"Error aplicando configuración a {formulario.Name}: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Aplica el tema y colores al formulario
        /// </summary>
        private static void AplicarTemaYColores(Form formulario)
        {
            Color colorFondo, colorTexto, colorPrimario, colorSecundario;
            
            // Determinar colores según el tema
            switch (ConfiguracionActual.Tema.ToLower())
            {
                case "oscuro":
                    colorFondo = Color.FromArgb(45, 45, 48);
                    colorTexto = Color.White;
                    colorPrimario = Color.FromArgb(0, 122, 204);
                    colorSecundario = Color.FromArgb(60, 60, 60);
                    break;
                    
                case "azul":
                    colorFondo = Color.AliceBlue;
                    colorTexto = Color.DarkBlue;
                    colorPrimario = Color.CornflowerBlue;
                    colorSecundario = Color.LightSteelBlue;
                    break;
                    
                case "verde":
                    colorFondo = Color.Honeydew;
                    colorTexto = Color.DarkGreen;
                    colorPrimario = Color.ForestGreen;
                    colorSecundario = Color.LightGreen;
                    break;
                    
                case "personalizado":
                    colorFondo = ConfiguracionActual.ObtenerColorFondo();
                    colorPrimario = ConfiguracionActual.ObtenerColorPrimario();
                    colorSecundario = ConfiguracionActual.ObtenerColorSecundario();
                    // Determinar color de texto basado en el brillo del fondo
                    colorTexto = EsBrillanteColor(colorFondo) ? Color.Black : Color.White;
                    break;
                    
                default: // "claro"
                    colorFondo = Color.White;
                    colorTexto = Color.Black;
                    colorPrimario = Color.CornflowerBlue;
                    colorSecundario = Color.LightGray;
                    break;
            }
            
            // Aplicar colores al formulario
            formulario.BackColor = colorFondo;
            formulario.ForeColor = colorTexto;
            
            // Aplicar colores a los controles
            AplicarColoresAControles(formulario, colorFondo, colorTexto, colorPrimario, colorSecundario);
        }
        
        /// <summary>
        /// Aplica colores a todos los controles del formulario
        /// </summary>
        private static void AplicarColoresAControles(Control contenedor, Color fondo, Color texto, Color primario, Color secundario)
        {
            foreach (Control control in contenedor.Controls)
            {
                try
                {
                    switch (control)
                    {
                        case Button btn:
                            btn.BackColor = primario;
                            btn.ForeColor = EsBrillanteColor(primario) ? Color.Black : Color.White;
                            btn.FlatStyle = FlatStyle.Flat;
                            btn.FlatAppearance.BorderColor = secundario;
                            break;
                            
                        case TextBox txt:
                            txt.BackColor = fondo;
                            txt.ForeColor = texto;
                            txt.BorderStyle = BorderStyle.FixedSingle;
                            break;
                            
                        case ComboBox cmb:
                            cmb.BackColor = fondo;
                            cmb.ForeColor = texto;
                            break;
                            
                        case ListBox lst:
                            lst.BackColor = fondo;
                            lst.ForeColor = texto;
                            break;
                            
                        case DataGridView dgv:
                            dgv.BackgroundColor = fondo;
                            dgv.DefaultCellStyle.BackColor = fondo;
                            dgv.DefaultCellStyle.ForeColor = texto;
                            dgv.DefaultCellStyle.SelectionBackColor = primario;
                            dgv.DefaultCellStyle.SelectionForeColor = EsBrillanteColor(primario) ? Color.Black : Color.White;
                            dgv.ColumnHeadersDefaultCellStyle.BackColor = secundario;
                            dgv.ColumnHeadersDefaultCellStyle.ForeColor = texto;
                            break;
                            
                        case GroupBox grp:
                            grp.ForeColor = texto;
                            break;
                            
                        case Label lbl:
                            // Solo cambiar si no tiene color personalizado
                            if (lbl.ForeColor == SystemColors.ControlText || lbl.ForeColor == Color.Black)
                                lbl.ForeColor = texto;
                            break;
                            
                        case Panel pnl:
                            if (pnl.BackColor == SystemColors.Control)
                                pnl.BackColor = fondo;
                            break;
                    }
                    
                    // Aplicar recursivamente a controles hijos
                    if (control.HasChildren)
                    {
                        AplicarColoresAControles(control, fondo, texto, primario, secundario);
                    }
                }
                catch
                {
                    // Ignorar errores en controles específicos
                    continue;
                }
            }
        }
        
        /// <summary>
        /// Aplica la fuente configurada al formulario
        /// </summary>
        private static void AplicarFuente(Form formulario)
        {
            try
            {
                string nombreFuente = ConfiguracionActual.FuenteSistema;
                float tamanoFuente = ConfiguracionActual.TamanoFuente;
                
                Font nuevaFuente = new Font(nombreFuente, tamanoFuente, FontStyle.Regular);
                
                // Aplicar fuente al formulario
                formulario.Font = nuevaFuente;
                
                // Aplicar fuente a todos los controles
                AplicarFuenteAControles(formulario, nuevaFuente);
            }
            catch
            {
                // Fallback a fuente por defecto
                Font fuentePorDefecto = new Font("Arial", 10);
                formulario.Font = fuentePorDefecto;
                AplicarFuenteAControles(formulario, fuentePorDefecto);
            }
        }
        
        /// <summary>
        /// Aplica fuente a todos los controles
        /// </summary>
        private static void AplicarFuenteAControles(Control contenedor, Font fuente)
        {
            foreach (Control control in contenedor.Controls)
            {
                try
                {
                    // Solo cambiar si no tiene fuente personalizada específica
                    if (control.Font.Name == "Microsoft Sans Serif" || control.Font.Name == "Segoe UI")
                    {
                        control.Font = new Font(fuente.FontFamily, fuente.Size, control.Font.Style);
                    }
                    
                    // Aplicar recursivamente a controles hijos
                    if (control.HasChildren)
                    {
                        AplicarFuenteAControles(control, fuente);
                    }
                }
                catch
                {
                    // Ignorar errores en controles específicos
                    continue;
                }
            }
        }
        
        /// <summary>
        /// Configura las animaciones del formulario
        /// </summary>
        private static void ConfigurarAnimaciones(Form formulario)
        {
            if (!ConfiguracionActual.AnimacionesHabilitadas) return;
            
            try
            {
                // Configurar double buffer para animaciones más suaves
                typeof(Control).InvokeMember("DoubleBuffered",
                    System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                    null, formulario, new object[] { true });
            }
            catch
            {
                // Ignorar si no se pueden aplicar animaciones
            }
        }
        
        /// <summary>
        /// Determina si un color es brillante (para elegir color de texto)
        /// </summary>
        private static bool EsBrillanteColor(Color color)
        {
            // Usar la fórmula de luminancia
            double luminancia = (0.299 * color.R + 0.587 * color.G + 0.114 * color.B) / 255;
            return luminancia > 0.5;
        }
        
        /// <summary>
        /// Obtiene el color de fondo adecuado para el tema actual
        /// </summary>
        public static Color ObtenerColorFondoActual()
        {
            switch (ConfiguracionActual.Tema.ToLower())
            {
                case "oscuro": return Color.FromArgb(45, 45, 48);
                case "azul": return Color.AliceBlue;
                case "verde": return Color.Honeydew;
                case "personalizado": return ConfiguracionActual.ObtenerColorFondo();
                default: return Color.White;
            }
        }
        
        /// <summary>
        /// Obtiene el color de texto adecuado para el tema actual
        /// </summary>
        public static Color ObtenerColorTextoActual()
        {
            switch (ConfiguracionActual.Tema.ToLower())
            {
                case "oscuro": return Color.White;
                case "azul": return Color.DarkBlue;
                case "verde": return Color.DarkGreen;
                case "personalizado": 
                    Color fondo = ConfiguracionActual.ObtenerColorFondo();
                    return EsBrillanteColor(fondo) ? Color.Black : Color.White;
                default: return Color.Black;
            }
        }
        
        /// <summary>
        /// Aplica efectos de sonido si están habilitados
        /// </summary>
        public static void ReproducirSonidoSistema()
        {
            if (ConfiguracionActual.SonidosHabilitados)
            {
                try
                {
                    SystemSounds.Asterisk.Play();
                }
                catch
                {
                    // Ignorar si no se puede reproducir sonido
                }
            }
        }
    }
}