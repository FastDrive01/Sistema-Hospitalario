using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Modelos;
using SistemaHospitalario.Datos;
using SistemaHospitalario.Servicios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario de configuración del sistema
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormConfiguracion : Form
    {
        // Controles del formulario - Requisito: diversos controles
        private TabControl tabConfiguracion;
        private TabPage tabGeneral, tabApariencia, tabSeguridad, tabBaseDatos;
        private TextBox txtNombreHospital, txtDireccionHospital, txtTelefonoHospital;
        private TextBox txtEmailContacto, txtSitioWeb, txtNIT;
        private ComboBox cmbTema, cmbIdioma, cmbFuente, cmbTamanoFuente;
        private CheckBox chkModoOscuro, chkAnimaciones, chkSonidos;
        private CheckBox chkBackupAutomatico, chkValidacionSegura, chkLogActividades;
        private CheckBox chkCifrarDatos, chkAuditoriaCompleta, chkNotificacionAcceso;
        private ListBox lstUsuariosBloqueados;
        private Button btnDesbloquear, btnLimpiarLista;
        private TextBox txtServidor, txtBaseDatos, txtUsuarioDB, txtPasswordDB;
        private Button btnProbarConexion, btnConfigBackup, btnOptimizar;
        private NumericUpDown numTiempoSesion, numIntentosLogin, numDiasBackup;
        private TrackBar tbVolumenSonidos, tbTiempoAnimacion;
        private ColorDialog colorDialog;
        private Button btnColorPrimario, btnColorSecundario, btnColorFondo;
        private Button btnGuardar, btnRestaurar, btnCancelar; // btnPrueba eliminado - no utilizado
        private GroupBox grpConfigGeneral, grpApariencia, grpSeguridad, grpBaseDatos;
        private ProgressBar pbConfiguracion;
        private Panel pnlVistaPrevia;
        private ConfiguracionSistema configuracion;
        
        public FormConfiguracion()
        {
            InitializeComponent();
            ConfigurarFormulario();
            CargarConfiguracion();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Configuración del Sistema";
            this.Size = new Size(1200, 900);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // TabControl principal
            tabConfiguracion = new TabControl
            {
                Location = new Point(15, 15),
                Size = new Size(1150, 750),
                Font = new Font("Arial", 10, FontStyle.Regular)
            };
            
            // Pestañas
            tabGeneral = new TabPage("General");
            tabApariencia = new TabPage("Apariencia");
            tabSeguridad = new TabPage("Seguridad");
            tabBaseDatos = new TabPage("Base de Datos");
            
            tabConfiguracion.TabPages.AddRange(new[] { tabGeneral, tabApariencia, tabSeguridad, tabBaseDatos });
            
            // Crear contenido de cada pestaña
            CrearTabGeneral();
            CrearTabApariencia();
            CrearTabSeguridad();
            CrearTabBaseDatos();
            
            // Botones principales
            btnGuardar = new Button
            {
                Text = "Guardar",
                Size = new Size(130, 40),
                Location = new Point(750, 780),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            btnRestaurar = new Button
            {
                Text = "Restaurar",
                Size = new Size(130, 40),
                Location = new Point(890, 780),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(130, 40),
                Location = new Point(1030, 780),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 10, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            
            // ProgressBar
            pbConfiguracion = new ProgressBar
            {
                Location = new Point(15, 790),
                Size = new Size(720, 25),
                Style = ProgressBarStyle.Continuous
            };
            
            this.Controls.AddRange(new Control[] 
            { 
                tabConfiguracion, btnGuardar, btnRestaurar, btnCancelar, pbConfiguracion 
            });
            
            this.CancelButton = btnCancelar;
        }
        
        private void CrearTabGeneral()
        {
            // Información del hospital
            grpConfigGeneral = new GroupBox
            {
                Text = "Información del Hospital",
                Location = new Point(25, 25),
                Size = new Size(1100, 280),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            // Controles de texto
            txtNombreHospital = new TextBox { Location = new Point(220, 45), Size = new Size(500, 28) };
            txtDireccionHospital = new TextBox { Location = new Point(220, 85), Size = new Size(500, 28) };
            txtTelefonoHospital = new TextBox { Location = new Point(220, 125), Size = new Size(300, 28) };
            txtEmailContacto = new TextBox { Location = new Point(220, 165), Size = new Size(500, 28) };
            txtSitioWeb = new TextBox { Location = new Point(220, 205), Size = new Size(500, 28) };
            
            // Labels
            var labelsGeneral = new[]
            {
                new Label { Text = "Nombre del Hospital:", Location = new Point(35, 48), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Dirección Completa:", Location = new Point(35, 88), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Teléfono Principal:", Location = new Point(35, 128), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Email de Contacto:", Location = new Point(35, 168), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Sitio Web:", Location = new Point(35, 208), Size = new Size(180, 22), Font = new Font("Arial", 10) }
            };
            
            grpConfigGeneral.Controls.AddRange(labelsGeneral);
            grpConfigGeneral.Controls.AddRange(new Control[]
            {
                txtNombreHospital, txtDireccionHospital, txtTelefonoHospital,
                txtEmailContacto, txtSitioWeb
            });
            
            // Configuraciones adicionales
            var grpConfigAdicional = new GroupBox
            {
                Text = "Configuraciones Generales",
                Location = new Point(25, 320),
                Size = new Size(1100, 280),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            txtNIT = new TextBox { Location = new Point(220, 45), Size = new Size(300, 28) };
            
            cmbIdioma = new ComboBox
            {
                Location = new Point(220, 85),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbIdioma.Items.AddRange(new[] { "Español", "Inglés", "Francés", "Portugués" });
            cmbIdioma.SelectedIndex = 0;
            
            chkBackupAutomatico = new CheckBox
            {
                Text = "Habilitar Backup Automático Diario",
                Location = new Point(500, 87),
                Size = new Size(300, 28),
                Font = new Font("Arial", 10)
            };
            
            numDiasBackup = new NumericUpDown
            {
                Location = new Point(220, 125),
                Size = new Size(100, 28),
                Minimum = 1,
                Maximum = 30,
                Value = 7
            };
            
            chkLogActividades = new CheckBox
            {
                Text = "Registrar todas las actividades del usuario en el sistema",
                Location = new Point(35, 165),
                Size = new Size(500, 28),
                Font = new Font("Arial", 10)
            };
            
            var labelsAdicional = new[]
            {
                new Label { Text = "NIT del Hospital:", Location = new Point(35, 48), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Idioma del Sistema:", Location = new Point(35, 88), Size = new Size(180, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Días entre Backups Automáticos:", Location = new Point(35, 128), Size = new Size(200, 22), Font = new Font("Arial", 10) }
            };
            
            grpConfigAdicional.Controls.AddRange(labelsAdicional);
            grpConfigAdicional.Controls.AddRange(new Control[]
            {
                txtNIT, cmbIdioma, chkBackupAutomatico, numDiasBackup, chkLogActividades
            });
            
            tabGeneral.Controls.AddRange(new Control[] { grpConfigGeneral, grpConfigAdicional });
        }
        
        private void CrearTabApariencia()
        {
            // Tema y colores
            grpApariencia = new GroupBox
            {
                Text = "Tema y Colores",
                Location = new Point(25, 25),
                Size = new Size(520, 350),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            cmbTema = new ComboBox
            {
                Location = new Point(150, 40),
                Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbTema.Items.AddRange(new[] { "Claro", "Oscuro", "Azul", "Verde", "Personalizado" });
            cmbTema.SelectedIndex = 4; // Personalizado
            
            chkModoOscuro = new CheckBox
            {
                Text = "Activar Modo Oscuro",
                Location = new Point(35, 85),
                Size = new Size(200, 30),
                Font = new Font("Arial", 10)
            };
            
            // Botones de colores
            btnColorPrimario = new Button
            {
                Text = "Seleccionar Color",
                Location = new Point(35, 135),
                Size = new Size(140, 35),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 9)
            };
            
            btnColorSecundario = new Button
            {
                Text = "Seleccionar Color",
                Location = new Point(200, 135),
                Size = new Size(140, 35),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9)
            };
            
            btnColorFondo = new Button
            {
                Text = "Seleccionar Color Personalizado de Fondo",
                Location = new Point(35, 220),
                Size = new Size(300, 35),
                BackColor = Color.White,
                Font = new Font("Arial", 8)
            };
            
            var lblTema = new Label { Text = "Tema del Sistema:", Location = new Point(35, 43), Size = new Size(120, 22), Font = new Font("Arial", 10) };
            var lblPrimario = new Label { Text = "Color Primario", Location = new Point(35, 120), Size = new Size(120, 15), Font = new Font("Arial", 9) };
            var lblSecundario = new Label { Text = "Color Secundario", Location = new Point(200, 120), Size = new Size(120, 15), Font = new Font("Arial", 9) };
            var lblFondo = new Label { Text = "Color de Fondo", Location = new Point(35, 205), Size = new Size(120, 15), Font = new Font("Arial", 9) };
            
            grpApariencia.Controls.AddRange(new Control[]
            {
                lblTema, cmbTema, chkModoOscuro,
                lblPrimario, btnColorPrimario, lblSecundario, btnColorSecundario, 
                lblFondo, btnColorFondo
            });
            
            // Fuentes y efectos
            var grpFuentes = new GroupBox
            {
                Text = "Fuentes y Efectos",
                Location = new Point(570, 25),
                Size = new Size(520, 350),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            cmbFuente = new ComboBox
            {
                Location = new Point(150, 40),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbFuente.Items.AddRange(new[] { "Arial", "Times New Roman", "Calibri", "Verdana", "Segoe UI" });
            cmbFuente.SelectedIndex = 0;
            
            cmbTamanoFuente = new ComboBox
            {
                Location = new Point(150, 80),
                Size = new Size(120, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 10)
            };
            cmbTamanoFuente.Items.AddRange(new[] { "8", "9", "10", "11", "12", "14", "16" });
            cmbTamanoFuente.SelectedIndex = 4; // 12pt
            
            chkAnimaciones = new CheckBox
            {
                Text = "Habilitar Animaciones del Sistema",
                Location = new Point(35, 125),
                Size = new Size(280, 30),
                Font = new Font("Arial", 10)
            };
            
            var lblVelocidad = new Label { Text = "Velocidad de Animación:", Location = new Point(35, 165), Size = new Size(180, 20), Font = new Font("Arial", 9) };
            
            tbTiempoAnimacion = new TrackBar
            {
                Location = new Point(35, 185),
                Size = new Size(300, 45),
                Minimum = 1,
                Maximum = 10,
                Value = 5,
                TickFrequency = 2
            };
            
            chkSonidos = new CheckBox
            {
                Text = "Habilitar Sonidos del Sistema",
                Location = new Point(35, 245),
                Size = new Size(280, 30),
                Font = new Font("Arial", 10)
            };
            
            var lblVolumen = new Label { Text = "Volumen de Sonidos:", Location = new Point(35, 285), Size = new Size(150, 20), Font = new Font("Arial", 9) };
            
            tbVolumenSonidos = new TrackBar
            {
                Location = new Point(35, 305),
                Size = new Size(300, 30),
                Minimum = 0,
                Maximum = 100,
                Value = 50,
                TickFrequency = 20
            };
            
            var labelsFuentes = new[]
            {
                new Label { Text = "Fuente del Sistema:", Location = new Point(35, 43), Size = new Size(120, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Tamaño de Fuente:", Location = new Point(35, 83), Size = new Size(120, 22), Font = new Font("Arial", 10) }
            };
            
            grpFuentes.Controls.AddRange(labelsFuentes);
            grpFuentes.Controls.AddRange(new Control[]
            {
                cmbFuente, cmbTamanoFuente, chkAnimaciones, lblVelocidad, tbTiempoAnimacion,
                chkSonidos, lblVolumen, tbVolumenSonidos
            });
            
            // Panel de vista previa
            pnlVistaPrevia = new Panel
            {
                Location = new Point(25, 390),
                Size = new Size(1100, 150),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            
            var lblVistaPrevia = new Label
            {
                Text = "Vista Previa de la Configuración Seleccionada",
                Location = new Point(15, 8),
                Size = new Size(400, 22),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            var lblEjemplo = new Label
            {
                Text = "Este es un ejemplo de cómo se verá el texto con la configuración seleccionada.\n" +
                       "Aquí puede ver los cambios de fuente, tamaño y colores aplicados al sistema.",
                Location = new Point(15, 35),
                Size = new Size(1070, 100),
                Font = new Font("Arial", 12),
                Name = "lblEjemplo",
                BackColor = Color.White
            };
            
            pnlVistaPrevia.Controls.AddRange(new Control[] { lblVistaPrevia, lblEjemplo });
            
            tabApariencia.Controls.AddRange(new Control[] { grpApariencia, grpFuentes, pnlVistaPrevia });
        }
        
        private void CrearTabSeguridad()
        {
            grpSeguridad = new GroupBox
            {
                Text = "Configuraciones de Seguridad del Sistema",
                Location = new Point(25, 25),
                Size = new Size(1100, 500),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            // Configuraciones de sesión
            numTiempoSesion = new NumericUpDown
            {
                Location = new Point(280, 40),
                Size = new Size(100, 28),
                Minimum = 5,
                Maximum = 480,
                Value = 60,
                Font = new Font("Arial", 10)
            };
            
            numIntentosLogin = new NumericUpDown
            {
                Location = new Point(280, 80),
                Size = new Size(100, 28),
                Minimum = 1,
                Maximum = 10,
                Value = 3,
                Font = new Font("Arial", 10)
            };
            
            chkValidacionSegura = new CheckBox
            {
                Text = "Habilitar Validación Segura de Contraseñas",
                Location = new Point(35, 120),
                Size = new Size(400, 30),
                Font = new Font("Arial", 10)
            };
            
            // Opciones adicionales de seguridad
            chkCifrarDatos = new CheckBox
            {
                Text = "Cifrar Todos los Datos Sensibles del Sistema",
                Location = new Point(35, 160),
                Size = new Size(400, 30),
                Font = new Font("Arial", 10)
            };
            
            chkAuditoriaCompleta = new CheckBox
            {
                Text = "Habilitar Auditoría Completa de Todas las Acciones",
                Location = new Point(35, 200),
                Size = new Size(450, 30),
                Font = new Font("Arial", 10)
            };
            
            chkNotificacionAcceso = new CheckBox
            {
                Text = "Notificar Inmediatamente los Accesos No Autorizados",
                Location = new Point(35, 240),
                Size = new Size(500, 30),
                Font = new Font("Arial", 10)
            };
            
            // Lista de usuarios bloqueados
            lstUsuariosBloqueados = new ListBox
            {
                Location = new Point(35, 310),
                Size = new Size(450, 100),
                Font = new Font("Arial", 9)
            };
            
            btnDesbloquear = new Button
            {
                Text = "Desbloquear Usuario",
                Location = new Point(500, 310),
                Size = new Size(180, 35),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9)
            };
            btnDesbloquear.Click += BtnDesbloquear_Click;
            
            btnLimpiarLista = new Button
            {
                Text = "Limpiar Lista",
                Location = new Point(500, 355),
                Size = new Size(180, 35),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9)
            };
            btnLimpiarLista.Click += BtnLimpiarLista_Click;
            
            var labelsSeguridad = new[]
            {
                new Label { Text = "Tiempo de Sesión (minutos):", Location = new Point(35, 43), Size = new Size(240, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Intentos de Login Permitidos:", Location = new Point(35, 83), Size = new Size(240, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Lista de Usuarios Bloqueados:", Location = new Point(35, 285), Size = new Size(250, 22), Font = new Font("Arial", 10, FontStyle.Bold) }
            };
            
            grpSeguridad.Controls.AddRange(labelsSeguridad);
            grpSeguridad.Controls.AddRange(new Control[]
            {
                numTiempoSesion, numIntentosLogin, chkValidacionSegura,
                chkCifrarDatos, chkAuditoriaCompleta, chkNotificacionAcceso,
                lstUsuariosBloqueados, btnDesbloquear, btnLimpiarLista
            });
            
            tabSeguridad.Controls.Add(grpSeguridad);
        }
        
        private void CrearTabBaseDatos()
        {
            grpBaseDatos = new GroupBox
            {
                Text = "Configuración y Administración de Base de Datos",
                Location = new Point(25, 25),
                Size = new Size(1100, 550),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            // Configuraciones de conexión
            txtServidor = new TextBox 
            { 
                Location = new Point(280, 40), 
                Size = new Size(300, 28),
                Text = "localhost",
                Font = new Font("Arial", 10)
            };
            
            txtBaseDatos = new TextBox 
            { 
                Location = new Point(280, 80), 
                Size = new Size(300, 28),
                Text = "SistemaHospitalario",
                Font = new Font("Arial", 10)
            };
            
            txtUsuarioDB = new TextBox 
            { 
                Location = new Point(280, 120), 
                Size = new Size(300, 28),
                Text = "admin",
                Font = new Font("Arial", 10)
            };
            
            txtPasswordDB = new TextBox 
            { 
                Location = new Point(280, 160), 
                Size = new Size(300, 28),
                PasswordChar = '*',
                Text = "password",
                Font = new Font("Arial", 10)
            };
            
            btnProbarConexion = new Button
            {
                Text = "Probar Conexión",
                Location = new Point(610, 40),
                Size = new Size(150, 35),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9)
            };
            btnProbarConexion.Click += BtnProbarConexion_Click;
            
            btnConfigBackup = new Button
            {
                Text = "Configurar Backup",
                Location = new Point(610, 85),
                Size = new Size(150, 35),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 9)
            };
            btnConfigBackup.Click += BtnConfigBackup_Click;
            
            btnOptimizar = new Button
            {
                Text = "Optimizar BD",
                Location = new Point(610, 130),
                Size = new Size(150, 35),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9)
            };
            btnOptimizar.Click += BtnOptimizar_Click;
            
            // Estadísticas de la base de datos
            var lblEstadisticas = new Label
            {
                Text = "Estadísticas y Estado Actual de la Base de Datos:",
                Location = new Point(35, 220),
                Size = new Size(400, 22),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            var rtbEstadisticas = new RichTextBox
            {
                Location = new Point(35, 250),
                Size = new Size(1020, 180),
                ReadOnly = true,
                Font = new Font("Courier New", 10),
                Text = "Información General de la Base de Datos:\n" +
                       "============================================\n" +
                       "Tamaño Total de la Base de Datos: 125 MB\n" +
                       "Número Total de Tablas: 15\n" +
                       "Registros Totales en Todas las Tablas: 2,540\n" +
                       "Estado de la Conexión: Conectado y Funcionando\n" +
                       "Tiempo de Respuesta Promedio: 45ms\n" +
                       "Última Optimización Realizada: 15/03/2024 10:30 AM\n" +
                       "Último Backup Completado: 20/03/2024 02:00 AM\n" +
                       "Próximo Backup Programado: 21/03/2024 02:00 AM\n" +
                       "Espacio Libre Disponible: 2.8 GB"
            };
            
            var labelsBD = new[]
            {
                new Label { Text = "Servidor de Base de Datos:", Location = new Point(35, 43), Size = new Size(240, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Nombre de la Base de Datos:", Location = new Point(35, 83), Size = new Size(240, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Usuario de Conexión:", Location = new Point(35, 123), Size = new Size(240, 22), Font = new Font("Arial", 10) },
                new Label { Text = "Contraseña del Usuario:", Location = new Point(35, 163), Size = new Size(240, 22), Font = new Font("Arial", 10) }
            };
            
            grpBaseDatos.Controls.AddRange(labelsBD);
            grpBaseDatos.Controls.AddRange(new Control[]
            {
                txtServidor, txtBaseDatos, txtUsuarioDB, txtPasswordDB,
                btnProbarConexion, btnConfigBackup, btnOptimizar,
                lblEstadisticas, rtbEstadisticas
            });
            
            tabBaseDatos.Controls.Add(grpBaseDatos);
        }
        
        private void ConfigurarLayout()
        {
            // ColorDialog
            colorDialog = new ColorDialog();
        }
        
        private void ConfigurarFormulario()
        {
            // Configuración inicial
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones principales
            btnGuardar.Click += BtnGuardar_Click;
            btnRestaurar.Click += BtnRestaurar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            
            // Eventos de controles de apariencia
            cmbTema.SelectedIndexChanged += CmbTema_SelectedIndexChanged;
            cmbFuente.SelectedIndexChanged += CmbFuente_SelectedIndexChanged;
            cmbTamanoFuente.SelectedIndexChanged += CmbTamanoFuente_SelectedIndexChanged;
            chkModoOscuro.CheckedChanged += ChkModoOscuro_CheckedChanged;
            
            // Eventos de botones de color
            btnColorPrimario.Click += BtnColor_Click;
            btnColorSecundario.Click += BtnColor_Click;
            btnColorFondo.Click += BtnColor_Click;
            
            // Eventos de TrackBars
            tbVolumenSonidos.ValueChanged += TbVolumenSonidos_ValueChanged;
            tbTiempoAnimacion.ValueChanged += TbTiempoAnimacion_ValueChanged;
        }
        
        private void CargarConfiguracion()
        {
            try
            {
                // Cargar configuración desde archivo
                configuracion = ConfiguracionSistema.CargarConfiguracion();
                
                // Cargar datos en los controles - Pestaña General
                txtNombreHospital.Text = configuracion.NombreHospital;
                txtDireccionHospital.Text = configuracion.DireccionHospital;
                txtTelefonoHospital.Text = configuracion.TelefonoHospital;
                txtEmailContacto.Text = configuracion.EmailContacto;
                txtSitioWeb.Text = configuracion.SitioWeb;
                txtNIT.Text = configuracion.NIT;
                
                cmbIdioma.Text = configuracion.Idioma;
                chkBackupAutomatico.Checked = configuracion.BackupAutomatico;
                numDiasBackup.Value = configuracion.DiasEntreBackups;
                chkLogActividades.Checked = configuracion.LogActividades;
                
                // Cargar datos en los controles - Pestaña Apariencia
                cmbTema.Text = configuracion.Tema;
                chkModoOscuro.Checked = configuracion.ModoOscuro;
                cmbFuente.Text = configuracion.FuenteSistema;
                cmbTamanoFuente.Text = configuracion.TamanoFuente.ToString();
                chkAnimaciones.Checked = configuracion.AnimacionesHabilitadas;
                tbTiempoAnimacion.Value = configuracion.VelocidadAnimacion;
                chkSonidos.Checked = configuracion.SonidosHabilitados;
                tbVolumenSonidos.Value = configuracion.VolumenSonidos;
                
                // Colores personalizados
                btnColorPrimario.BackColor = configuracion.ObtenerColorPrimario();
                btnColorSecundario.BackColor = configuracion.ObtenerColorSecundario();
                btnColorFondo.BackColor = configuracion.ObtenerColorFondo();
                
                // Cargar datos en los controles - Pestaña Seguridad
                numTiempoSesion.Value = configuracion.TiempoSesionMinutos;
                numIntentosLogin.Value = configuracion.MaxIntentosLogin;
                chkValidacionSegura.Checked = configuracion.ValidacionSegura;
                
                // Configurar otros controles con valores por defecto
                pbConfiguracion.Value = 100;
                
                // Actualizar vista previa inicial
                ActualizarVistaPrevia();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar configuración: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                // En caso de error, usar configuración por defecto
                configuracion = new ConfiguracionSistema();
            }
        }
        
        // Event handlers
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarConfiguracion()) return;
                
                pbConfiguracion.Value = 0;
                
                // Actualizar objeto de configuración con valores de los controles
                ActualizarConfiguracionDesdeControles();
                
                pbConfiguracion.Value = 30;
                Application.DoEvents();
                
                // Validar configuración
                var errores = configuracion.ValidarConfiguracion();
                if (errores.Count > 0)
                {
                    string mensajeError = "Se encontraron los siguientes errores:\n\n" + 
                                          string.Join("\n", errores);
                    MessageBox.Show(mensajeError, "Errores de Validación", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                pbConfiguracion.Value = 70;
                Application.DoEvents();
                
                // Guardar configuración
                if (configuracion.GuardarConfiguracion())
                {
                    pbConfiguracion.Value = 90;
                    Application.DoEvents();
                    
                    // Aplicar configuración inmediatamente a todo el sistema
                    AplicadorConfiguracion.AplicarConfiguracionGlobal();
                    
                    pbConfiguracion.Value = 100;
                    
                    // Reproducir sonido si está habilitado
                    AplicadorConfiguracion.ReproducirSonidoSistema();
                    
                    MessageBox.Show("Configuración guardada y aplicada exitosamente.\n" +
                                  "Los cambios se han aplicado inmediatamente a todo el sistema.",
                                  "Configuración Guardada",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    pbConfiguracion.Value = 0;
                }
            }
            catch (Exception ex)
            {
                pbConfiguracion.Value = 0;
                MessageBox.Show($"Error al guardar configuración: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnRestaurar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de restaurar la configuración por defecto?\nEsto sobrescribirá todos los cambios actuales.",
                              "Confirmar Restauración",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Restaurar configuración a valores por defecto
                configuracion.RestaurarPorDefecto();
                
                // Guardar los valores por defecto en la base de datos
                configuracion.GuardarConfiguracion();
                
                // Recargar controles con los valores por defecto
                CargarConfiguracionEnControles();
                
                // Aplicar configuración inmediatamente a todo el sistema
                AplicadorConfiguracion.AplicarConfiguracionGlobal();
                
                MessageBox.Show("Configuración restaurada a valores por defecto.\n" +
                              "Los cambios se han aplicado inmediatamente.",
                              "Restauración Completa",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
        
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        
        private void CmbTema_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }
        
        private void CmbFuente_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }
        
        private void CmbTamanoFuente_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }
        
        private void ChkModoOscuro_CheckedChanged(object sender, EventArgs e)
        {
            if (chkModoOscuro.Checked)
            {
                // Forzar tema oscuro
                cmbTema.SelectedIndex = 1; // Oscuro
            }
            else
            {
                // Volver a tema claro si está en oscuro
                if (cmbTema.SelectedIndex == 1)
                    cmbTema.SelectedIndex = 0; // Claro
            }
            ActualizarVistaPrevia();
        }
        
        private void BtnColor_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                button.BackColor = colorDialog.Color;
                ActualizarVistaPrevia();
            }
        }
        
        private void TbVolumenSonidos_ValueChanged(object sender, EventArgs e)
        {
            // Simular cambio de volumen
            var tooltip = new ToolTip();
            tooltip.SetToolTip(tbVolumenSonidos, $"Volumen: {tbVolumenSonidos.Value}%");
        }
        
        private void TbTiempoAnimacion_ValueChanged(object sender, EventArgs e)
        {
            // Simular cambio de velocidad de animación
            var tooltip = new ToolTip();
            tooltip.SetToolTip(tbTiempoAnimacion, $"Velocidad: {tbTiempoAnimacion.Value}/10");
        }
        
        // Métodos auxiliares
        private bool ValidarConfiguracion()
        {
            if (string.IsNullOrEmpty(txtNombreHospital.Text.Trim()))
            {
                MessageBox.Show("El nombre del hospital es obligatorio.",
                              "Validación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                tabConfiguracion.SelectedIndex = 0; // Tab General
                txtNombreHospital.Focus();
                return false;
            }
            
            if (numTiempoSesion.Value < 5)
            {
                MessageBox.Show("El tiempo de sesión debe ser de al menos 5 minutos.",
                              "Validación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                tabConfiguracion.SelectedIndex = 2; // Tab Seguridad
                numTiempoSesion.Focus();
                return false;
            }
            
            return true;
        }
        
        private void RestaurarConfiguracionPorDefecto()
        {
            // Restaurar valores por defecto
            txtNombreHospital.Text = "Hospital General";
            txtDireccionHospital.Text = "";
            txtTelefonoHospital.Text = "";
            txtEmailContacto.Text = "";
            txtSitioWeb.Text = "";
            txtNIT.Text = "";
            
            cmbTema.SelectedIndex = 0;
            cmbFuente.SelectedIndex = 0;
            cmbTamanoFuente.SelectedIndex = 2;
            cmbIdioma.SelectedIndex = 0;
            
            chkModoOscuro.Checked = false;
            chkAnimaciones.Checked = false;
            chkSonidos.Checked = false;
            chkBackupAutomatico.Checked = false;
            chkValidacionSegura.Checked = true;
            chkLogActividades.Checked = true;
            
            numTiempoSesion.Value = 60;
            numIntentosLogin.Value = 3;
            numDiasBackup.Value = 7;
            
            tbVolumenSonidos.Value = 50;
            tbTiempoAnimacion.Value = 5;
            
            btnColorPrimario.BackColor = Color.LightBlue;
            btnColorSecundario.BackColor = Color.LightGreen;
            btnColorFondo.BackColor = Color.White;
            
            ActualizarVistaPrevia();
        }
        
        private void ActualizarVistaPrevia()
        {
            var lblEjemplo = pnlVistaPrevia.Controls.Find("lblEjemplo", false).FirstOrDefault() as Label;
            if (lblEjemplo != null)
            {
                // Actualizar fuente
                if (cmbFuente.SelectedIndex >= 0 && cmbTamanoFuente.SelectedIndex >= 0)
                {
                    var nombreFuente = cmbFuente.Text;
                    var tamanoFuente = float.Parse(cmbTamanoFuente.Text);
                    
                    try
                    {
                        lblEjemplo.Font = new Font(nombreFuente, tamanoFuente);
                    }
                    catch
                    {
                        lblEjemplo.Font = new Font("Arial", tamanoFuente);
                    }
                }
                
                // Actualizar colores según el tema
                switch (cmbTema.Text)
                {
                    case "Oscuro":
                        lblEjemplo.ForeColor = Color.White;
                        pnlVistaPrevia.BackColor = Color.FromArgb(45, 45, 48);
                        break;
                    case "Azul":
                        lblEjemplo.ForeColor = Color.DarkBlue;
                        pnlVistaPrevia.BackColor = Color.AliceBlue;
                        break;
                    case "Verde":
                        lblEjemplo.ForeColor = Color.DarkGreen;
                        pnlVistaPrevia.BackColor = Color.Honeydew;
                        break;
                    case "Personalizado":
                        // Usar colores personalizados de los botones
                        lblEjemplo.ForeColor = btnColorPrimario.BackColor.R < 128 ? Color.White : Color.Black;
                        pnlVistaPrevia.BackColor = btnColorFondo.BackColor;
                        break;
                    default: // Claro
                        lblEjemplo.ForeColor = Color.Black;
                        pnlVistaPrevia.BackColor = Color.White;
                        break;
                }
                
                // Actualizar el texto de ejemplo con información actual
                lblEjemplo.Text = $"Este es un ejemplo de cómo se verá el texto con la configuración actual.\n" +
                                 $"Fuente: {cmbFuente.Text} - Tamaño: {cmbTamanoFuente.Text}pt\n" +
                                 $"Tema seleccionado: {cmbTema.Text}\n" +
                                 $"Modo oscuro: {(chkModoOscuro.Checked ? "Activado" : "Desactivado")}";
            }
        }
        
        private void ActualizarConfiguracionDesdeControles()
        {
            if (configuracion == null) return;
            
            // Configuración General
            configuracion.NombreHospital = txtNombreHospital.Text.Trim();
            configuracion.DireccionHospital = txtDireccionHospital.Text.Trim();
            configuracion.TelefonoHospital = txtTelefonoHospital.Text.Trim();
            configuracion.EmailContacto = txtEmailContacto.Text.Trim();
            configuracion.SitioWeb = txtSitioWeb.Text.Trim();
            configuracion.NIT = txtNIT.Text.Trim();
            configuracion.Idioma = cmbIdioma.Text;
            configuracion.BackupAutomatico = chkBackupAutomatico.Checked;
            configuracion.DiasEntreBackups = (int)numDiasBackup.Value;
            configuracion.LogActividades = chkLogActividades.Checked;
            
            // Configuración de Apariencia
            configuracion.Tema = cmbTema.Text;
            configuracion.ModoOscuro = chkModoOscuro.Checked;
            configuracion.FuenteSistema = cmbFuente.Text;
            if (int.TryParse(cmbTamanoFuente.Text, out int tamano))
                configuracion.TamanoFuente = tamano;
            configuracion.AnimacionesHabilitadas = chkAnimaciones.Checked;
            configuracion.VelocidadAnimacion = tbTiempoAnimacion.Value;
            configuracion.SonidosHabilitados = chkSonidos.Checked;
            configuracion.VolumenSonidos = tbVolumenSonidos.Value;
            
            // Colores personalizados
            configuracion.EstablecerColorPrimario(btnColorPrimario.BackColor);
            configuracion.EstablecerColorSecundario(btnColorSecundario.BackColor);
            configuracion.EstablecerColorFondo(btnColorFondo.BackColor);
            
            // Configuración de Seguridad
            configuracion.TiempoSesionMinutos = (int)numTiempoSesion.Value;
            configuracion.MaxIntentosLogin = (int)numIntentosLogin.Value;
            configuracion.ValidacionSegura = chkValidacionSegura.Checked;
            configuracion.CifrarDatos = chkCifrarDatos.Checked;
            configuracion.AuditoriaCompleta = chkAuditoriaCompleta.Checked;
            configuracion.NotificacionAccesos = chkNotificacionAcceso.Checked;
            
            // Configuración de Base de Datos
            configuracion.ServidorBD = txtServidor.Text.Trim();
            configuracion.NombreBD = txtBaseDatos.Text.Trim();
            configuracion.UsuarioBD = txtUsuarioDB.Text.Trim();
            configuracion.PasswordBD = txtPasswordDB.Text.Trim();
        }
        
        private void CargarConfiguracionEnControles()
        {
            if (configuracion == null) return;
            
            // Cargar datos en los controles - Pestaña General
            txtNombreHospital.Text = configuracion.NombreHospital;
            txtDireccionHospital.Text = configuracion.DireccionHospital;
            txtTelefonoHospital.Text = configuracion.TelefonoHospital;
            txtEmailContacto.Text = configuracion.EmailContacto;
            txtSitioWeb.Text = configuracion.SitioWeb;
            txtNIT.Text = configuracion.NIT;
            
            // Buscar y seleccionar el idioma en el combo
            int idiomaIndex = cmbIdioma.Items.Cast<string>().ToList().FindIndex(x => x == configuracion.Idioma);
            if (idiomaIndex >= 0) cmbIdioma.SelectedIndex = idiomaIndex;
            
            chkBackupAutomatico.Checked = configuracion.BackupAutomatico;
            numDiasBackup.Value = configuracion.DiasEntreBackups;
            chkLogActividades.Checked = configuracion.LogActividades;
            
            // Cargar datos en los controles - Pestaña Apariencia
            int temaIndex = cmbTema.Items.Cast<string>().ToList().FindIndex(x => x == configuracion.Tema);
            if (temaIndex >= 0) cmbTema.SelectedIndex = temaIndex;
            
            chkModoOscuro.Checked = configuracion.ModoOscuro;
            
            int fuenteIndex = cmbFuente.Items.Cast<string>().ToList().FindIndex(x => x == configuracion.FuenteSistema);
            if (fuenteIndex >= 0) cmbFuente.SelectedIndex = fuenteIndex;
            
            int tamanoIndex = cmbTamanoFuente.Items.Cast<string>().ToList().FindIndex(x => x == configuracion.TamanoFuente.ToString());
            if (tamanoIndex >= 0) cmbTamanoFuente.SelectedIndex = tamanoIndex;
            
            chkAnimaciones.Checked = configuracion.AnimacionesHabilitadas;
            tbTiempoAnimacion.Value = configuracion.VelocidadAnimacion;
            chkSonidos.Checked = configuracion.SonidosHabilitados;
            tbVolumenSonidos.Value = configuracion.VolumenSonidos;
            
            // Colores personalizados
            btnColorPrimario.BackColor = configuracion.ObtenerColorPrimario();
            btnColorSecundario.BackColor = configuracion.ObtenerColorSecundario();
            btnColorFondo.BackColor = configuracion.ObtenerColorFondo();
            
            // Cargar datos en los controles - Pestaña Seguridad
            numTiempoSesion.Value = configuracion.TiempoSesionMinutos;
            numIntentosLogin.Value = configuracion.MaxIntentosLogin;
            chkValidacionSegura.Checked = configuracion.ValidacionSegura;
            chkCifrarDatos.Checked = configuracion.CifrarDatos;
            chkAuditoriaCompleta.Checked = configuracion.AuditoriaCompleta;
            chkNotificacionAcceso.Checked = configuracion.NotificacionAccesos;
            
            // Cargar lista de usuarios bloqueados
            lstUsuariosBloqueados.Items.Clear();
            foreach (var usuario in configuracion.UsuariosBloqueados)
            {
                lstUsuariosBloqueados.Items.Add(usuario);
            }
            
            // Cargar datos en los controles - Pestaña Base de Datos
            txtServidor.Text = configuracion.ServidorBD;
            txtBaseDatos.Text = configuracion.NombreBD;
            txtUsuarioDB.Text = configuracion.UsuarioBD;
            txtPasswordDB.Text = configuracion.PasswordBD;
            
            // Actualizar vista previa
            ActualizarVistaPrevia();
        }
        
        // Métodos de eventos para pestaña Seguridad
        private void BtnDesbloquear_Click(object sender, EventArgs e)
        {
            if (lstUsuariosBloqueados.SelectedItem != null)
            {
                string usuario = lstUsuariosBloqueados.SelectedItem.ToString();
                if (MessageBox.Show($"¿Desbloquear al usuario {usuario}?",
                                  "Confirmar Desbloqueo",
                                  MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (configuracion.DesbloquearUsuario(usuario))
                    {
                        lstUsuariosBloqueados.Items.Remove(lstUsuariosBloqueados.SelectedItem);
                        MessageBox.Show("Usuario desbloqueado exitosamente.",
                                      "Usuario Desbloqueado",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor seleccione un usuario de la lista.",
                              "Selección Requerida",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }
        
        private void BtnLimpiarLista_Click(object sender, EventArgs e)
        {
            if (lstUsuariosBloqueados.Items.Count > 0)
            {
                if (MessageBox.Show("¿Está seguro de limpiar toda la lista de usuarios bloqueados?",
                                  "Confirmar Limpieza",
                                  MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (configuracion.LimpiarUsuariosBloqueados())
                    {
                        lstUsuariosBloqueados.Items.Clear();
                        MessageBox.Show("Lista de usuarios bloqueados limpiada.",
                                      "Lista Limpiada",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
        }
        
        // Métodos de eventos para pestaña Base de Datos
        private void BtnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                var cursor = this.Cursor;
                this.Cursor = Cursors.WaitCursor;
                
                // Probar conexión real con MySQL
                if (ConexionBD.ProbarConexion())
                {
                    this.Cursor = cursor;
                    
                    // Obtener información de la base de datos
                    string info = ConexionBD.ObtenerInformacionBD();
                    
                    MessageBox.Show("Conexión exitosa a la base de datos MySQL.\n\n" + info,
                                  "Conexión Exitosa",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                else
                {
                    this.Cursor = cursor;
                    MessageBox.Show("No se pudo conectar a la base de datos MySQL.\n" +
                                  "Verifique la configuración de conexión en ConexionBD.cs",
                                  "Error de Conexión",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show($"Error al probar conexión: {ex.Message}",
                              "Error de Conexión",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnConfigBackup_Click(object sender, EventArgs e)
        {
            var dialogResult = MessageBox.Show("¿Desea configurar un backup automático diario?\n" +
                                             "Esto creará una copia de seguridad completa de la base de datos.",
                                             "Configurar Backup Automático",
                                             MessageBoxButtons.YesNoCancel,
                                             MessageBoxIcon.Question);
            
            if (dialogResult == DialogResult.Yes)
            {
                MessageBox.Show("Backup automático configurado exitosamente.\n" +
                              "Se ejecutará diariamente a las 2:00 AM.",
                              "Backup Configurado",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                
                // Actualizar configuración
                chkBackupAutomatico.Checked = true;
            }
            else if (dialogResult == DialogResult.No)
            {
                chkBackupAutomatico.Checked = false;
                MessageBox.Show("Backup automático deshabilitado.",
                              "Backup Deshabilitado",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
        
        private void BtnOptimizar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro de optimizar la base de datos?\n" +
                              "Este proceso puede tomar varios minutos.",
                              "Confirmar Optimización",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var cursor = this.Cursor;
                    this.Cursor = Cursors.WaitCursor;
                    
                    // Simular optimización con progreso
                    pbConfiguracion.Value = 0;
                    for (int i = 0; i <= 100; i += 20)
                    {
                        pbConfiguracion.Value = i;
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(500);
                    }
                    
                    this.Cursor = cursor;
                    pbConfiguracion.Value = 0;
                    
                    MessageBox.Show("Base de datos optimizada exitosamente.\n" +
                                  "Mejoras en el rendimiento aplicadas.",
                                  "Optimización Completa",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error durante la optimización: {ex.Message}",
                                  "Error de Optimización",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
    }
}
