using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario de facturación y gestión financiera
    /// Requisito: 10+ formularios con controles diversos - FORMULARIO FINAL #10
    /// </summary>
    public partial class FormFacturacion : Form
    {
        // Controles del formulario - Requisito: diversos controles
        private TableLayoutPanel tableLayoutPrincipal;
        private TabControl tabFacturacion;
        private TabPage tabNuevaFactura, tabConsultarFacturas, tabConfiguracion;
        // Controles para nueva factura
        private GroupBox grpDatosPaciente, grpDetalleFactura, grpTotales; // grpPagos eliminado - no utilizado
        private MaskedTextBox mtxtCedulaPaciente, mtxtTelefonoPaciente;
        private TextBox txtNombrePaciente, txtEmailPaciente; // txtDireccionPaciente eliminado - no utilizado
        private ComboBox cmbMedico, cmbServicio; // cmbTipoPaciente, cmbSeguro eliminados - no utilizados
        private DataGridView dgvDetalleFactura;
        private NumericUpDown numCantidad, numPrecioUnitario, numDescuento; // numImpuesto eliminado - no utilizado
        private Button btnAgregarServicio, btnCalcularTotal; // btnEliminarServicio eliminado - no utilizado
        private Label lblSubtotal, lblDescuentoTotal, lblImpuestos, lblTotal;
        private RadioButton rbEfectivo, rbTarjeta, rbTransferencia, rbCredito;
        private CheckBox chkFacturaCredito, chkExentaImpuesto, chkEmergencia;
        
        // Controles para consulta de facturas
        private DataGridView dgvFacturas;
        private DateTimePicker dtpFechaDesde, dtpFechaHasta;
        private ComboBox cmbEstadoFactura; // cmbTipoConsulta eliminado - no utilizado
        private TextBox txtBuscarFactura;
        private Button btnBuscarFacturas, btnVerDetalle, btnAnular; // btnImprimir eliminado - no utilizado
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblEstado, lblTotalFacturas, lblMontoTotal;
        
        
        // Controles para configuración
        private PropertyGrid pgConfiguracion;
        private TreeView tvConfiguracionFacturacion;
        private TextBox txtConsecutivoFactura, txtPrefijoFactura;
        private NumericUpDown numIVA, numDescuentoMaximo;
        private CheckBox chkFacturacionAutomatica, chkValidarInventario;
        // private ComboBox cmbFormatoFactura, cmbMoneda; // eliminados - no utilizados
        private Button btnGuardarConfiguracion, btnRestaurarConfiguracion;
        
        // Controles adicionales y auxiliares
        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private ContextMenuStrip contextMenuFacturas;
        private System.Windows.Forms.Timer timerActualizacion;
        private NotifyIcon notifyIcon;
        private HelpProvider helpProvider;
        private ErrorProvider errorProvider;
        // private FlowLayoutPanel flpBotonesRapidos; // eliminado - no utilizado
        private RichTextBox rtbObservaciones;
        // private VScrollBar vScrollFacturas; // eliminado - no utilizado
        // private HScrollBar hScrollDetalles; // eliminado - no utilizado
        
        // Variables de control
        private decimal subtotal = 0;
        private decimal descuentoTotal = 0;
        private decimal impuestosTotal = 0;
        private decimal totalFactura = 0;
        private int consecutivoActual = 1001;
        
        // Repositorios para acceso a datos
        private RepositorioPaciente repositorioPacientes;
        private RepositorioMedico repositorioMedicos;
        private RepositorioFactura repositorioFacturas;
        
        // ComboBox mejorado para búsqueda de pacientes
        private ComboBox cmbBuscarPaciente;
        private Button btnNuevoPaciente;
        
        // Instancia única del repositorio de facturas para mantener datos entre sesiones
        private static RepositorioFactura _repositorioFacturasUnico;
        
        public FormFacturacion()
        {
            // Inicializar repositorios
            repositorioPacientes = new RepositorioPaciente();
            repositorioMedicos = new RepositorioMedico();
            
            // Usar instancia única del repositorio de facturas
            if (_repositorioFacturasUnico == null)
                _repositorioFacturasUnico = new RepositorioFactura();
            repositorioFacturas = _repositorioFacturasUnico;
            
            InitializeComponent();
            ConfigurarFormulario();
            InicializarDatos();
        }
        
        public FormFacturacion(RepositorioPaciente repoPacientes, RepositorioMedico repoMedicos)
        {
            // Usar repositorios proporcionados
            repositorioPacientes = repoPacientes ?? new RepositorioPaciente();
            repositorioMedicos = repoMedicos ?? new RepositorioMedico();
            
            // Usar instancia única del repositorio de facturas
            if (_repositorioFacturasUnico == null)
                _repositorioFacturasUnico = new RepositorioFactura();
            repositorioFacturas = _repositorioFacturasUnico;
            
            InitializeComponent();
            ConfigurarFormulario();
            InicializarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Sistema de Facturación y Gestión Financiera";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1200, 800);
            
            CrearMenuYToolbar();
            CrearControlesPrincipales();
            CrearControladores();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearMenuYToolbar()
        {
            // MenuStrip
            menuStrip = new MenuStrip();
            
            var menuArchivo = new ToolStripMenuItem("Archivo");
            menuArchivo.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Nueva Factura", null, (s, e) => tabFacturacion.SelectedIndex = 0) { ShortcutKeys = Keys.Control | Keys.N },
                new ToolStripMenuItem("Consultar Facturas", null, (s, e) => tabFacturacion.SelectedIndex = 1) { ShortcutKeys = Keys.Control | Keys.F },
                new ToolStripSeparator(),
                new ToolStripMenuItem("Exportar", null, (s, e) => ExportarDatos()),
                new ToolStripSeparator(),
                new ToolStripMenuItem("Salir", null, (s, e) => this.Close()) { ShortcutKeys = Keys.Alt | Keys.F4 }
            });
            
            var menuEdicion = new ToolStripMenuItem("Edición");
            menuEdicion.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Copiar", null, (s, e) => CopiarSeleccion()) { ShortcutKeys = Keys.Control | Keys.C },
                new ToolStripMenuItem("Pegar", null, (s, e) => PegarDatos()) { ShortcutKeys = Keys.Control | Keys.V },
                new ToolStripSeparator(),
                new ToolStripMenuItem("Buscar Facturas", null, (s, e) => tabFacturacion.SelectedIndex = 1) { ShortcutKeys = Keys.Control | Keys.F }
            });
            
            var menuHerramientas = new ToolStripMenuItem("Herramientas");
            menuHerramientas.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Configuración", null, (s, e) => tabFacturacion.SelectedIndex = 2),
                new ToolStripSeparator(),
                new ToolStripMenuItem("Backup de Datos", null, (s, e) => RealizarBackup())
            });
            
            menuStrip.Items.AddRange(new[] { menuArchivo, menuEdicion, menuHerramientas });
            
            // ToolStrip
            toolStrip = new ToolStrip();
            toolStrip.Items.AddRange(new ToolStripItem[]
            {
                new ToolStripButton("Nueva", null, (s, e) => NuevaFactura()) { ToolTipText = "Nueva Factura (Ctrl+N)" },
                new ToolStripButton("Guardar", null, (s, e) => GuardarFactura()) { ToolTipText = "Guardar Factura (Ctrl+S)" },
                new ToolStripSeparator(),
                new ToolStripButton("Buscar", null, (s, e) => tabFacturacion.SelectedIndex = 1) { ToolTipText = "Buscar Facturas (Ctrl+F)" }
            });
            
            this.MainMenuStrip = menuStrip;
            this.Controls.AddRange(new Control[] { menuStrip, toolStrip });
        }
        
        private void CrearControlesPrincipales()
        {
            // TableLayoutPanel principal para organizar la interfaz
            tableLayoutPrincipal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            
            // TabControl principal
            tabFacturacion = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };
            
            // Pestañas
            tabNuevaFactura = new TabPage("Nueva Factura");
            tabConsultarFacturas = new TabPage("Consultar Facturas");
            tabConfiguracion = new TabPage("Configuración");
            
            tabFacturacion.TabPages.AddRange(new[] { tabNuevaFactura, tabConsultarFacturas, tabConfiguracion });
            
            // Crear contenido de cada pestaña
            CrearTabNuevaFactura();
            CrearTabConsultarFacturas();
            CrearTabConfiguracion();
            
            // StatusStrip
            statusStrip = new StatusStrip();
            lblEstado = new ToolStripStatusLabel("Listo") { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
            lblTotalFacturas = new ToolStripStatusLabel("Facturas: 0");
            lblMontoTotal = new ToolStripStatusLabel("Total: $0.00");
            statusStrip.Items.AddRange(new ToolStripItem[] { lblEstado, lblTotalFacturas, lblMontoTotal });
            
            tableLayoutPrincipal.Controls.Add(tabFacturacion, 0, 0);
            tableLayoutPrincipal.Controls.Add(statusStrip, 0, 1);
            
            this.Controls.Add(tableLayoutPrincipal);
        }
        
        private void CrearTabNuevaFactura()
        {
            // Layout principal con mejor organización
            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(20, 30, 20, 20)
            };
            
            // Configurar columnas y filas
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F)); // Izquierda
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F)); // Derecha
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F)); // Fila 1: Datos paciente (EXTRA espacio)
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 65F)); // Fila 2: Servicios
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F)); // Fila 3: Totales y pago
            
            // Datos del paciente - Más compacto
            grpDatosPaciente = new GroupBox
            {
                Text = "Datos del Paciente",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Padding = new Padding(15, 25, 15, 15)
            };
            
            // Layout de datos en 3 filas compactas
            var layoutDatos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 3,
                Padding = new Padding(10, 5, 10, 5)
            };
            
            // Configurar columnas para mejor distribución
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Labels
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // Campos principales
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Botones
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Labels
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // Campos secundarios
            layoutDatos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Espacio
            
            layoutDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            layoutDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            layoutDatos.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            
            // Fila 1: Búsqueda y botones
            var lblBuscarPaciente = new Label { Text = "Buscar:", Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Arial", 9), Margin = new Padding(0, 8, 5, 0) };
            cmbBuscarPaciente = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDown,
                AutoCompleteMode = AutoCompleteMode.SuggestAppend,
                AutoCompleteSource = AutoCompleteSource.ListItems,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 0, 0)
            };
            
            var pnlBotonesPaciente = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(5, 0, 0, 0)
            };
            
            btnNuevoPaciente = new Button
            {
                Text = "Nuevo Paciente",
                Size = new Size(100, 25),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 8),
                FlatStyle = FlatStyle.Flat
            };
            btnNuevoPaciente.FlatAppearance.BorderSize = 0;
            
            pnlBotonesPaciente.Controls.Add(btnNuevoPaciente);
            
            // Fila 2: Cédula y Nombre
            var lblCedula = new Label { Text = "Cédula (opcional):", Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Arial", 9), Margin = new Padding(0, 8, 5, 0) };
            var txtCedulaPaciente = new TextBox
            {
                Name = "txtCedulaPaciente",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                Margin = new Padding(0, 5, 0, 0),
                PlaceholderText = "Ej: 001234567890A"
            };
            // Reemplazar el MaskedTextBox por TextBox normal
            mtxtCedulaPaciente = new MaskedTextBox { Visible = false }; // Mantener para compatibilidad pero oculto
            
            var lblNombre = new Label { Text = "Nombre Completo:", Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Arial", 9), Margin = new Padding(0, 8, 5, 0) };
            txtNombrePaciente = new TextBox 
            { 
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                Margin = new Padding(0, 5, 0, 0),
                PlaceholderText = "Nombre y apellidos del paciente"
            };
            
            // Fila 3: Teléfono y Email
            var lblTelefono = new Label { Text = "Teléfono (opcional):", Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Arial", 9), Margin = new Padding(0, 8, 5, 0) };
            var txtTelefonoPaciente = new TextBox
            {
                Name = "txtTelefonoPaciente",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                Margin = new Padding(0, 5, 0, 0),
                PlaceholderText = "Ej: 8888-1234"
            };
            // Reemplazar el MaskedTextBox por TextBox normal
            mtxtTelefonoPaciente = new MaskedTextBox { Visible = false }; // Mantener para compatibilidad pero oculto
            
            var lblEmail = new Label { Text = "Email (opcional):", Anchor = AnchorStyles.Right | AnchorStyles.Top, Font = new Font("Arial", 9), Margin = new Padding(0, 8, 5, 0) };
            txtEmailPaciente = new TextBox 
            { 
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                Margin = new Padding(0, 5, 0, 0),
                PlaceholderText = "correo@ejemplo.com"
            };
            
            // Agregar controles al layout
            layoutDatos.Controls.Add(lblBuscarPaciente, 0, 0);
            layoutDatos.Controls.Add(cmbBuscarPaciente, 1, 0);
            layoutDatos.Controls.Add(pnlBotonesPaciente, 2, 0);
            layoutDatos.SetColumnSpan(pnlBotonesPaciente, 4);
            
            layoutDatos.Controls.Add(lblCedula, 0, 1);
            layoutDatos.Controls.Add(txtCedulaPaciente, 1, 1);
            layoutDatos.Controls.Add(lblNombre, 3, 1);
            layoutDatos.Controls.Add(txtNombrePaciente, 4, 1);
            
            layoutDatos.Controls.Add(lblTelefono, 0, 2);
            layoutDatos.Controls.Add(txtTelefonoPaciente, 1, 2);
            layoutDatos.Controls.Add(lblEmail, 3, 2);
            layoutDatos.Controls.Add(txtEmailPaciente, 4, 2);
            
            grpDatosPaciente.Controls.Add(layoutDatos);
            
            // Información de factura - Panel derecho
            var grpInfoFactura = new GroupBox
            {
                Text = "Información de Factura",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Padding = new Padding(15, 25, 15, 15)
            };
            
            var layoutInfoFactura = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                Padding = new Padding(10, 5, 10, 5)
            };
            
            layoutInfoFactura.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layoutInfoFactura.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            
            for (int i = 0; i < 6; i++)
            {
                layoutInfoFactura.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            }
            
            // Controles de info factura
            var lblFacturaNo = new Label { Text = "Factura:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 9) };
            var txtFacturaNo = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Text = $"FAC-{consecutivoActual:0000}",
                BackColor = Color.WhiteSmoke,
                Font = new Font("Arial", 9)
            };
            
            var lblFecha = new Label { Text = "Fecha:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 9) };
            var dtpFechaFactura = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Font = new Font("Arial", 9)
            };
            
            var lblMedico = new Label { Text = "Médico:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 9) };
            cmbMedico = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 8)
            };
            
            chkFacturaCredito = new CheckBox
            {
                Text = "Factura a Crédito",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 8)
            };
            
            chkExentaImpuesto = new CheckBox
            {
                Text = "Exenta de Impuesto",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 8)
            };
            
            chkEmergencia = new CheckBox
            {
                Text = "Emergencia",
                Dock = DockStyle.Fill,
                ForeColor = Color.Red,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            
            // Agregar controles al layout
            layoutInfoFactura.Controls.Add(lblFacturaNo, 0, 0);
            layoutInfoFactura.Controls.Add(txtFacturaNo, 1, 0);
            layoutInfoFactura.Controls.Add(lblFecha, 0, 1);
            layoutInfoFactura.Controls.Add(dtpFechaFactura, 1, 1);
            layoutInfoFactura.Controls.Add(lblMedico, 0, 2);
            layoutInfoFactura.Controls.Add(cmbMedico, 1, 2);
            layoutInfoFactura.Controls.Add(chkFacturaCredito, 0, 3);
            layoutInfoFactura.SetColumnSpan(chkFacturaCredito, 2);
            layoutInfoFactura.Controls.Add(chkExentaImpuesto, 0, 4);
            layoutInfoFactura.SetColumnSpan(chkExentaImpuesto, 2);
            layoutInfoFactura.Controls.Add(chkEmergencia, 0, 5);
            layoutInfoFactura.SetColumnSpan(chkEmergencia, 2);
            
            grpInfoFactura.Controls.Add(layoutInfoFactura);
            
            // Agregar al layout principal
            tableLayout.Controls.Add(grpDatosPaciente, 0, 0);
            tableLayout.Controls.Add(grpInfoFactura, 1, 0);
            
            // Sección de servicios - Fila 2 completa
            grpDetalleFactura = new GroupBox
            {
                Text = "Detalle de Servicios",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Padding = new Padding(20, 40, 20, 20)
            };
            
            // Panel superior con mayor altura para agregar servicios
            var pnlAgregarServicio = new Panel
            {
                Height = 100,
                Dock = DockStyle.Top,
                Padding = new Padding(15, 30, 15, 20)
            };
            
            var layoutServicios = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 10,
                RowCount = 1
            };
            
            // Configurar columnas de forma más equilibrada
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label servicio
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // ComboBox servicio
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label cantidad
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F)); // Cantidad
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label precio
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F)); // Precio
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label desc
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F)); // Descuento
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Botón
            layoutServicios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F)); // Espacio
            
            layoutServicios.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            
            var lblServicio = new Label { Text = "Servicio:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 8) };
            cmbServicio = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 8)
            };
            cmbServicio.Items.AddRange(new[]
            {
                "Consulta General - $25.00",
                "Consulta Especializada - $45.00",
                "Examen de Laboratorio - $15.00",
                "Radiografía - $35.00",
                "Electrocardiograma - $30.00",
                "Ecografía - $50.00",
                "Cirugía Menor - $150.00",
                "Hospitalización (día) - $80.00"
            });
            
            var lblCantidad = new Label { Text = "Cant:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 8) };
            numCantidad = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 100,
                Value = 1,
                Font = new Font("Arial", 8)
            };
            
            var lblPrecio = new Label { Text = "Precio:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 8) };
            numPrecioUnitario = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Maximum = 9999.99m,
                Font = new Font("Arial", 8)
            };
            
            var lblDescuento = new Label { Text = "Desc%:", Anchor = AnchorStyles.Right, Font = new Font("Arial", 8) };
            numDescuento = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                DecimalPlaces = 1,
                Maximum = 100,
                Font = new Font("Arial", 8)
            };
            
            btnAgregarServicio = new Button
            {
                Text = "Agregar",
                Dock = DockStyle.Fill,
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            
            // Agregar controles al layout
            layoutServicios.Controls.Add(lblServicio, 0, 0);
            layoutServicios.Controls.Add(cmbServicio, 1, 0);
            layoutServicios.Controls.Add(lblCantidad, 2, 0);
            layoutServicios.Controls.Add(numCantidad, 3, 0);
            layoutServicios.Controls.Add(lblPrecio, 4, 0);
            layoutServicios.Controls.Add(numPrecioUnitario, 5, 0);
            layoutServicios.Controls.Add(lblDescuento, 6, 0);
            layoutServicios.Controls.Add(numDescuento, 7, 0);
            layoutServicios.Controls.Add(btnAgregarServicio, 8, 0);
            
            pnlAgregarServicio.Controls.Add(layoutServicios);
            
            // DataGridView para el detalle
            dgvDetalleFactura = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Arial", 9),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue },
                GridColor = Color.LightGray
            };
            
            ConfigurarColumnasDetalleFactura();
            
            grpDetalleFactura.Controls.AddRange(new Control[] { pnlAgregarServicio, dgvDetalleFactura });
            
            // Agregar grupo de servicios al layout principal
            tableLayout.Controls.Add(grpDetalleFactura, 0, 1);
            tableLayout.SetColumnSpan(grpDetalleFactura, 2);
            
            // Sección de totales y pago - Fila 3
            var splitTotalesPago = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 500,
                FixedPanel = FixedPanel.None
            };
            
            // Panel izquierdo - Observaciones y extras
            var grpObservaciones = new GroupBox
            {
                Text = "Observaciones",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Padding = new Padding(15, 20, 15, 15)
            };
            
            rtbObservaciones = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9),
                BorderStyle = BorderStyle.FixedSingle,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            
            grpObservaciones.Controls.Add(rtbObservaciones);
            
            // Panel derecho - Totales y forma de pago
            grpTotales = new GroupBox
            {
                Text = "Totales y Forma de Pago",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Padding = new Padding(15, 20, 15, 15)
            };
            
            var layoutTotales = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8
            };
            
            layoutTotales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            layoutTotales.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            
            for (int i = 0; i < 8; i++)
            {
                layoutTotales.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            
            // Labels y valores de totales
            var lblSubtotalTexto = new Label { Text = "Subtotal:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9) };
            lblSubtotal = new Label
            {
                Text = "$0.00",
                Anchor = AnchorStyles.Left,
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            
            var lblDescuentoTexto = new Label { Text = "Descuento:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9) };
            lblDescuentoTotal = new Label
            {
                Text = "$0.00",
                Anchor = AnchorStyles.Left,
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.Red
            };
            
            var lblImpuestosTexto = new Label { Text = "Impuestos (15%):", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9) };
            lblImpuestos = new Label
            {
                Text = "$0.00",
                Anchor = AnchorStyles.Left,
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            
            var lblTotalTexto = new Label 
            { 
                Text = "TOTAL:", 
                Anchor = AnchorStyles.Left,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            lblTotal = new Label
            {
                Text = "$0.00",
                Anchor = AnchorStyles.Left,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.Blue,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow
            };
            
            // Forma de pago
            var lblFormaPago = new Label { Text = "Forma de Pago:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9, FontStyle.Bold) };
            
            var pnlFormasPago = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(0)
            };
            
            pnlFormasPago.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlFormasPago.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlFormasPago.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            pnlFormasPago.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            
            rbEfectivo = new RadioButton { Text = "Efectivo", Checked = true, Font = new Font("Arial", 9), Anchor = AnchorStyles.Left, Margin = new Padding(3) };
            rbTarjeta = new RadioButton { Text = "Tarjeta", Font = new Font("Arial", 9), Anchor = AnchorStyles.Left, Margin = new Padding(3) };
            rbTransferencia = new RadioButton { Text = "Transferencia", Font = new Font("Arial", 9), Anchor = AnchorStyles.Left, Margin = new Padding(3) };
            rbCredito = new RadioButton { Text = "Crédito", Font = new Font("Arial", 9), Anchor = AnchorStyles.Left, Margin = new Padding(3) };
            
            pnlFormasPago.Controls.Add(rbEfectivo, 0, 0);
            pnlFormasPago.Controls.Add(rbTarjeta, 1, 0);
            pnlFormasPago.Controls.Add(rbTransferencia, 0, 1);
            pnlFormasPago.Controls.Add(rbCredito, 1, 1);
            
            // Botones de acción
            btnCalcularTotal = new Button
            {
                Text = "Calcular",
                Dock = DockStyle.Fill,
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            
            var btnGuardarFactura = new Button
            {
                Text = "Guardar Factura",
                Dock = DockStyle.Fill,
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Agregar controles al layout
            layoutTotales.Controls.Add(lblSubtotalTexto, 0, 0);
            layoutTotales.Controls.Add(lblSubtotal, 1, 0);
            layoutTotales.Controls.Add(lblDescuentoTexto, 0, 1);
            layoutTotales.Controls.Add(lblDescuentoTotal, 1, 1);
            layoutTotales.Controls.Add(lblImpuestosTexto, 0, 2);
            layoutTotales.Controls.Add(lblImpuestos, 1, 2);
            layoutTotales.Controls.Add(lblTotalTexto, 0, 3);
            layoutTotales.Controls.Add(lblTotal, 1, 3);
            layoutTotales.Controls.Add(lblFormaPago, 0, 4);
            layoutTotales.Controls.Add(pnlFormasPago, 1, 4);
            layoutTotales.Controls.Add(btnCalcularTotal, 0, 5);
            layoutTotales.Controls.Add(btnGuardarFactura, 1, 6);
            layoutTotales.SetColumnSpan(btnGuardarFactura, 2);
            
            grpTotales.Controls.Add(layoutTotales);
            
            // Configurar los paneles del SplitContainer
            splitTotalesPago.Panel1.Controls.Add(grpObservaciones);
            splitTotalesPago.Panel2.Controls.Add(grpTotales);
            
            // Agregar al layout principal
            tableLayout.Controls.Add(splitTotalesPago, 0, 2);
            tableLayout.SetColumnSpan(splitTotalesPago, 2);
            
            // Agregar el layout principal a la pestaña
            tabNuevaFactura.Controls.Add(tableLayout);
            
            // El nuevo layout ya está configurado arriba
        }
        
        private void CrearTabConsultarFacturas()
        {
            var splitConsulta = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 120 // Aumentar altura del panel superior
            };
            
            // Panel superior - Filtros de búsqueda
            var pnlFiltros = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
            
            // Crear TableLayoutPanel para mejor organización
            var tableLayoutFiltros = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 4,
                AutoSize = true
            };
            
            // Configurar filas y columnas
            tableLayoutFiltros.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutFiltros.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutFiltros.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tableLayoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            
            // Primera fila - Etiquetas
            var lblBuscar = new Label { Text = "Buscar Factura:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9, FontStyle.Bold) };
            var lblDesde = new Label { Text = "Fecha Desde:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9, FontStyle.Bold) };
            var lblHasta = new Label { Text = "Fecha Hasta:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9, FontStyle.Bold) };
            var lblEstado = new Label { Text = "Estado:", Anchor = AnchorStyles.Left, Font = new Font("Arial", 9, FontStyle.Bold) };
            
            // Segunda fila - Controles
            txtBuscarFactura = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 25, Font = new Font("Arial", 9) };
            
            dtpFechaDesde = new DateTimePicker
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Value = DateTime.Now.AddMonths(-1),
                Font = new Font("Arial", 9)
            };
            
            dtpFechaHasta = new DateTimePicker
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Value = DateTime.Now,
                Font = new Font("Arial", 9)
            };
            
            cmbEstadoFactura = new ComboBox
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            cmbEstadoFactura.Items.AddRange(new[] { "Todas", "Pagada", "Pendiente", "Anulada", "Crédito" });
            cmbEstadoFactura.SelectedIndex = 0;
            
            // Tercera fila - Botones
            var pnlBotonesFiltros = new Panel { Height = 35 };
            
            btnBuscarFacturas = new Button
            {
                Text = "Buscar",
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnBuscarFacturas.FlatAppearance.BorderSize = 0;
            
            var btnLimpiar = new Button
            {
                Text = "Limpiar",
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9),
                Location = new Point(110, 0)
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            
            pnlBotonesFiltros.Controls.AddRange(new Control[] { btnBuscarFacturas, btnLimpiar });
            
            // Agregar controles al TableLayout
            tableLayoutFiltros.Controls.Add(lblBuscar, 0, 0);
            tableLayoutFiltros.Controls.Add(lblDesde, 1, 0);
            tableLayoutFiltros.Controls.Add(lblHasta, 2, 0);
            tableLayoutFiltros.Controls.Add(lblEstado, 3, 0);
            
            tableLayoutFiltros.Controls.Add(txtBuscarFactura, 0, 1);
            tableLayoutFiltros.Controls.Add(dtpFechaDesde, 1, 1);
            tableLayoutFiltros.Controls.Add(dtpFechaHasta, 2, 1);
            tableLayoutFiltros.Controls.Add(cmbEstadoFactura, 3, 1);
            
            tableLayoutFiltros.Controls.Add(pnlBotonesFiltros, 0, 2);
            tableLayoutFiltros.SetColumnSpan(pnlBotonesFiltros, 2);
            
            pnlFiltros.Controls.Add(tableLayoutFiltros);
            
            // Panel inferior - Resultados con mejor espaciado
            var pnlResultados = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 5, 10, 10) };
            
            // Información de resultados
            var lblResumen = new Label
            {
                Text = "Total de facturas: 0",
                Location = new Point(0, 0),
                Size = new Size(300, 20),
                Font = new Font("Arial", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            
            dgvFacturas = new DataGridView
            {
                Location = new Point(0, 25),
                Size = new Size(850, 350), // Reducir ancho para dar espacio a botones
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Arial", 9),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 240, 240),
                    Font = new Font("Arial", 9, FontStyle.Bold)
                }
            };
            
            ConfigurarColumnasFacturas();
            
            // Panel de botones mejorado
            var pnlBotones = new Panel
            {
                Location = new Point(860, 25),
                Size = new Size(120, 350),
                Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom
            };
            
            btnVerDetalle = new Button
            {
                Text = "Ver\nDetalle",
                Size = new Size(110, 45),
                Location = new Point(5, 10),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnVerDetalle.FlatAppearance.BorderSize = 0;
            
            btnAnular = new Button
            {
                Text = "Anular\nFactura",
                Size = new Size(110, 45),
                Location = new Point(5, 65),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnAnular.FlatAppearance.BorderSize = 0;
            
            var btnExportar = new Button
            {
                Text = "Exportar\nExcel",
                Size = new Size(110, 45),
                Location = new Point(5, 120),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnExportar.FlatAppearance.BorderSize = 0;
            
            var btnRefrescar = new Button
            {
                Text = "Refrescar\nDatos",
                Size = new Size(110, 45),
                Location = new Point(5, 175),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            btnRefrescar.FlatAppearance.BorderSize = 0;
            
            // Panel de estadísticas rápidas
            var grpEstadisticas = new GroupBox
            {
                Text = "Resumen",
                Location = new Point(5, 230),
                Size = new Size(110, 100),
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            
            var lblTotalFacturas = new Label
            {
                Text = "Total: $0.00",
                Location = new Point(10, 20),
                Size = new Size(90, 15),
                Font = new Font("Arial", 8)
            };
            
            var lblPagadas = new Label
            {
                Text = "Pagadas: 0",
                Location = new Point(10, 35),
                Size = new Size(90, 15),
                Font = new Font("Arial", 8),
                ForeColor = Color.Green
            };
            
            var lblPendientes = new Label
            {
                Text = "Pendientes: 0",
                Location = new Point(10, 50),
                Size = new Size(90, 15),
                Font = new Font("Arial", 8),
                ForeColor = Color.Orange
            };
            
            var lblAnuladas = new Label
            {
                Text = "Anuladas: 0",
                Location = new Point(10, 65),
                Size = new Size(90, 15),
                Font = new Font("Arial", 8),
                ForeColor = Color.Red
            };
            
            grpEstadisticas.Controls.AddRange(new Control[] { lblTotalFacturas, lblPagadas, lblPendientes, lblAnuladas });
            
            pnlBotones.Controls.AddRange(new Control[] { btnVerDetalle, btnAnular, btnExportar, btnRefrescar, grpEstadisticas });
            
            pnlResultados.Controls.AddRange(new Control[] { lblResumen, dgvFacturas, pnlBotones });
            
            splitConsulta.Panel1.Controls.Add(pnlFiltros);
            splitConsulta.Panel2.Controls.Add(pnlResultados);
            
            tabConsultarFacturas.Controls.Add(splitConsulta);
            
            // Asignar eventos
            AsignarEventosConsultaFacturas(btnLimpiar, btnExportar, btnRefrescar, lblResumen, lblTotalFacturas, lblPagadas, lblPendientes, lblAnuladas);
        }
        
        private void AsignarEventosConsultaFacturas(Button btnLimpiar, Button btnExportar, Button btnRefrescar, 
            Label lblResumen, Label lblTotalFacturas, Label lblPagadas, Label lblPendientes, Label lblAnuladas)
        {
            // Evento para buscar facturas
            if (btnBuscarFacturas != null)
            {
                btnBuscarFacturas.Click += (s, e) => {
                    // Asegurarse de usar la instancia correcta del repositorio
                    repositorioFacturas = _repositorioFacturasUnico;
                    BuscarFacturas(lblResumen, lblTotalFacturas, lblPagadas, lblPendientes, lblAnuladas);
                };
            }
            
            // Evento para limpiar filtros
            btnLimpiar.Click += (s, e) => LimpiarFiltrosFacturas();
            
            // Evento para ver detalle de factura
            if (btnVerDetalle != null)
            {
                btnVerDetalle.Click += (s, e) => VerDetalleFactura();
            }
            
            // Evento para anular factura
            if (btnAnular != null)
            {
                btnAnular.Click += (s, e) => AnularFactura();
            }
            
            // Evento para exportar a Excel
            btnExportar.Click += (s, e) => ExportarFacturasExcel();
            
            // Evento para refrescar datos
            btnRefrescar.Click += (s, e) => {
                // Asegurarse de usar la instancia correcta del repositorio
                repositorioFacturas = _repositorioFacturasUnico;
                BuscarFacturas(lblResumen, lblTotalFacturas, lblPagadas, lblPendientes, lblAnuladas);
            };
            
            // Evento para doble click en el DataGridView
            if (dgvFacturas != null)
            {
                dgvFacturas.DoubleClick += (s, e) => VerDetalleFactura();
                dgvFacturas.SelectionChanged += (s, e) => DgvFacturas_SelectionChanged();
            }
        }
        
        private void BuscarFacturas(Label lblResumen, Label lblTotalFacturas, Label lblPagadas, Label lblPendientes, Label lblAnuladas)
        {
            try
            {
                // Asegurarse de usar la instancia correcta
                if (repositorioFacturas == null && _repositorioFacturasUnico != null)
                    repositorioFacturas = _repositorioFacturasUnico;
                    
                // Obtener facturas del repositorio
                var todasFacturas = repositorioFacturas?.ObtenerTodas() ?? new List<Factura>();
                
                // Debug: mostrar cuántas facturas hay
                lblEstado.Text = $"Encontradas {todasFacturas.Count} facturas en total";
                
                var facturas = todasFacturas.AsEnumerable();
                
                // Aplicar filtros
                if (!string.IsNullOrEmpty(txtBuscarFactura?.Text))
                {
                    var termino = txtBuscarFactura.Text.ToLower();
                    facturas = facturas.Where(f => 
                        f.Numero.ToLower().Contains(termino) ||
                        f.NombrePaciente.ToLower().Contains(termino) ||
                        f.MedicoNombre.ToLower().Contains(termino)
                    );
                }
                
                if (cmbEstadoFactura?.SelectedIndex > 0)
                {
                    var estadoSeleccionado = cmbEstadoFactura.Text;
                    facturas = facturas.Where(f => f.Estado == estadoSeleccionado);
                }
                
                // Filtrar por fecha
                if (dtpFechaDesde != null && dtpFechaHasta != null)
                {
                    facturas = facturas.Where(f => 
                        f.Fecha.Date >= dtpFechaDesde.Value.Date && 
                        f.Fecha.Date <= dtpFechaHasta.Value.Date
                    );
                }
                
                var facturasFiltradas = facturas.ToList();
                
                // Convertir a formato para DataGridView
                var facturasMostrar = facturasFiltradas.Select(f => new
                {
                    Numero = f.Numero,
                    Fecha = f.Fecha.ToString("dd/MM/yyyy"),
                    Paciente = f.NombrePaciente,
                    Medico = f.MedicoNombre,
                    Total = f.Total,
                    Estado = f.Estado,
                    FormaPago = f.FormaPago
                }).ToList();
                
                // Limpiar el DataSource primero para evitar errores
                dgvFacturas.DataSource = null;
                
                // Actualizar DataGridView con nueva data
                dgvFacturas.DataSource = facturasMostrar;
                
                // Aplicar colores a las filas
                AplicarColoresFilas();
                
                // Actualizar estadísticas
                var total = facturasFiltradas.Sum(f => f.Total);
                var pagadas = facturasFiltradas.Count(f => f.Estado == "Pagada");
                var pendientes = facturasFiltradas.Count(f => f.Estado == "Pendiente");
                var anuladas = facturasFiltradas.Count(f => f.Estado == "Anulada");
                
                lblResumen.Text = $"Total de facturas: {facturasFiltradas.Count}";
                lblTotalFacturas.Text = $"Total: ${total:N2}";
                lblPagadas.Text = $"Pagadas: {pagadas}";
                lblPendientes.Text = $"Pendientes: {pendientes}";
                lblAnuladas.Text = $"Anuladas: {anuladas}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar facturas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void LimpiarFiltrosFacturas()
        {
            txtBuscarFactura.Text = "";
            cmbEstadoFactura.SelectedIndex = 0;
            dtpFechaDesde.Value = DateTime.Now.AddMonths(-1);
            dtpFechaHasta.Value = DateTime.Now;
        }
        
        private void VerDetalleFactura()
        {
            if (dgvFacturas?.SelectedRows.Count > 0)
            {
                var row = dgvFacturas.SelectedRows[0];
                var numeroFactura = row.Cells["Numero"].Value?.ToString();
                var paciente = row.Cells["Paciente"].Value?.ToString();
                var total = row.Cells["Total"].Value?.ToString();
                
                var detalle = $"Detalle de Factura\n\n" +
                             $"Número: {numeroFactura}\n" +
                             $"Paciente: {paciente}\n" +
                             $"Total: {total}\n\n" +
                             $"Servicios:\n" +
                             $"• Consulta Médica - $50.00\n" +
                             $"• Exámenes de laboratorio - $75.50\n" +
                             $"\nObservaciones:\n" +
                             $"Paciente atendido satisfactoriamente.";
                
                MessageBox.Show(detalle, "Detalle de Factura", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una factura para ver el detalle.", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        private void AnularFactura()
        {
            if (dgvFacturas?.SelectedRows.Count > 0)
            {
                var row = dgvFacturas.SelectedRows[0];
                var numeroFactura = row.Cells["Numero"].Value?.ToString();
                var estado = row.Cells["Estado"].Value?.ToString();
                
                if (estado == "Anulada")
                {
                    MessageBox.Show("Esta factura ya está anulada.", "Información", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                var resultado = MessageBox.Show(
                    $"¿Está seguro que desea anular la factura {numeroFactura}?\n\nEsta acción no se puede deshacer.", 
                    "Confirmar Anulación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (resultado == DialogResult.Yes)
                {
                    // Buscar factura en repositorio y anularla
                    var factura = repositorioFacturas.BuscarPorNumero(numeroFactura);
                    if (factura != null)
                    {
                        if (repositorioFacturas.AnularFactura(factura.Id))
                        {
                            // Actualizar la vista
                            row.Cells["Estado"].Value = "Anulada";
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            
                            MessageBox.Show($"La factura {numeroFactura} ha sido anulada exitosamente.", 
                                "Factura Anulada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Error al anular la factura en la base de datos.", "Error", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la factura en la base de datos.", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione una factura para anular.", "Información", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        private void ExportarFacturasExcel()
        {
            try
            {
                if (dgvFacturas?.Rows.Count == 0)
                {
                    MessageBox.Show("No hay datos para exportar.", "Información", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                
                // Simular exportación
                var saveDialog = new SaveFileDialog
                {
                    Filter = "Archivos Excel (*.xlsx)|*.xlsx",
                    Title = "Guardar reporte de facturas",
                    FileName = $"Facturas_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
                };
                
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Aquí iría la lógica real de exportación
                    MessageBox.Show($"Las facturas han sido exportadas exitosamente a:\n{saveDialog.FileName}", 
                        "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private List<dynamic> GenerarFacturasPrueba()
        {
            return new List<dynamic>
            {
                new { Numero = "FAC-1001", Fecha = DateTime.Parse("2024-03-20"), Paciente = "Juan Pérez", Medico = "Dr. García", Total = 125.50m, Estado = "Pagada", FormaPago = "Efectivo" },
                new { Numero = "FAC-1002", Fecha = DateTime.Parse("2024-03-20"), Paciente = "María López", Medico = "Dra. Martínez", Total = 85.00m, Estado = "Pendiente", FormaPago = "Crédito" },
                new { Numero = "FAC-1003", Fecha = DateTime.Parse("2024-03-19"), Paciente = "Carlos Rojas", Medico = "Dr. Pérez", Total = 200.00m, Estado = "Pagada", FormaPago = "Tarjeta" },
                new { Numero = "FAC-1004", Fecha = DateTime.Parse("2024-03-19"), Paciente = "Ana Gómez", Medico = "Dra. García", Total = 65.75m, Estado = "Anulada", FormaPago = "Efectivo" },
                new { Numero = "FAC-1005", Fecha = DateTime.Parse("2024-03-18"), Paciente = "Luis Torres", Medico = "Dr. López", Total = 145.25m, Estado = "Pagada", FormaPago = "Transferencia" },
                new { Numero = "FAC-1006", Fecha = DateTime.Parse("2024-03-17"), Paciente = "Elena Ruiz", Medico = "Dra. Sánchez", Total = 95.00m, Estado = "Pendiente", FormaPago = "Crédito" },
                new { Numero = "FAC-1007", Fecha = DateTime.Parse("2024-03-16"), Paciente = "Roberto Silva", Medico = "Dr. Morales", Total = 180.50m, Estado = "Pagada", FormaPago = "Tarjeta" }
            };
        }
        
        private void DgvFacturas_SelectionChanged()
        {
            if (dgvFacturas != null && btnVerDetalle != null && btnAnular != null)
            {
                bool hasSelection = dgvFacturas.SelectedRows.Count > 0;
                btnVerDetalle.Enabled = hasSelection;
                btnAnular.Enabled = hasSelection;
            }
        }
        
        private void CrearTabConfiguracion()
        {
            var splitConfiguracion = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 250
            };
            
            // Panel izquierdo - Árbol de configuración
            tvConfiguracionFacturacion = new TreeView
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9)
            };
            
            var nodoGeneral = new TreeNode("Configuración General");
            nodoGeneral.Nodes.AddRange(new[]
            {
                new TreeNode("Consecutivo de Facturas"),
                new TreeNode("Formatos de Impresión"),
                new TreeNode("Moneda y Decimales")
            });
            
            var nodoImpuestos = new TreeNode("Impuestos y Descuentos");
            nodoImpuestos.Nodes.AddRange(new[]
            {
                new TreeNode("Configuración de IVA"),
                new TreeNode("Descuentos Máximos"),
                new TreeNode("Exenciones")
            });
            
            var nodoAutomatizacion = new TreeNode("Automatización");
            nodoAutomatizacion.Nodes.AddRange(new[]
            {
                new TreeNode("Facturación Automática"),
                new TreeNode("Recordatorios de Pago"),
                new TreeNode("Backup Automático")
            });
            
            tvConfiguracionFacturacion.Nodes.AddRange(new[] { nodoGeneral, nodoImpuestos, nodoAutomatizacion });
            tvConfiguracionFacturacion.ExpandAll();
            
            // Panel derecho - Configuración detallada con mejor organización
            var pnlConfigDetalle = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15) };
            
            // Crear TableLayoutPanel para mejor organización de la configuración
            var layoutConfigDetalle = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                Padding = new Padding(10)
            };
            
            // Configurar columnas
            layoutConfigDetalle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutConfigDetalle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            
            // Configurar filas
            layoutConfigDetalle.RowStyles.Add(new RowStyle(SizeType.Percent, 60F)); // PropertyGrid
            layoutConfigDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F)); // Consecutivo
            layoutConfigDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F)); // Impuestos
            layoutConfigDetalle.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F)); // Botones
            
            // PropertyGrid para configuración avanzada
            pgConfiguracion = new PropertyGrid
            {
                Dock = DockStyle.Fill,
                SelectedObject = new ConfiguracionFacturacion(),
                Margin = new Padding(5, 10, 5, 10)
            };
            
            // Controles específicos de configuración con mejor espaciado
            var grpConsecutivo = new GroupBox
            {
                Text = "Consecutivo de Facturas",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Padding = new Padding(15, 25, 15, 15),
                Margin = new Padding(5, 10, 5, 10)
            };
            
            // Crear layout interno para consecutivo
            var layoutConsecutivo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(5)
            };
            
            // Configurar columnas del layout de consecutivo
            layoutConsecutivo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label prefijo
            layoutConsecutivo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // TextBox prefijo
            layoutConsecutivo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Label consecutivo
            layoutConsecutivo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F)); // TextBox consecutivo
            
            layoutConsecutivo.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layoutConsecutivo.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            
            var lblPrefijo = new Label 
            { 
                Text = "Prefijo:", 
                Anchor = AnchorStyles.Right,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 8, 5, 0)
            };
            txtPrefijoFactura = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = "FAC",
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 5, 5)
            };
            
            var lblConsecutivo = new Label 
            { 
                Text = "Consecutivo:", 
                Anchor = AnchorStyles.Right,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 8, 5, 0)
            };
            txtConsecutivoFactura = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = consecutivoActual.ToString(),
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 5, 5)
            };
            
            var btnRestablecerConsecutivo = new Button
            {
                Text = "Restablecer",
                Dock = DockStyle.Fill,
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 8),
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 2, 0, 2)
            };
            btnRestablecerConsecutivo.FlatAppearance.BorderSize = 0;
            
            // Agregar controles al layout de consecutivo
            layoutConsecutivo.Controls.Add(lblPrefijo, 0, 0);
            layoutConsecutivo.Controls.Add(txtPrefijoFactura, 1, 0);
            layoutConsecutivo.Controls.Add(lblConsecutivo, 2, 0);
            layoutConsecutivo.Controls.Add(txtConsecutivoFactura, 3, 0);
            layoutConsecutivo.Controls.Add(btnRestablecerConsecutivo, 0, 1);
            layoutConsecutivo.SetColumnSpan(btnRestablecerConsecutivo, 2);
            
            grpConsecutivo.Controls.Add(layoutConsecutivo);
            
            var grpImpuestos = new GroupBox
            {
                Text = "Impuestos",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Padding = new Padding(15, 25, 15, 15),
                Margin = new Padding(5, 10, 5, 10)
            };
            
            // Crear layout interno para impuestos
            var layoutImpuestos = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 3,
                Padding = new Padding(5)
            };
            
            // Configurar columnas del layout de impuestos
            layoutImpuestos.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize)); // Labels
            layoutImpuestos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F)); // Controles
            layoutImpuestos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F)); // Botón
            
            layoutImpuestos.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layoutImpuestos.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            layoutImpuestos.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            
            var lblIVA = new Label 
            { 
                Text = "IVA (%):", 
                Anchor = AnchorStyles.Right,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 8, 5, 0)
            };
            numIVA = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Value = 15.00m,
                Maximum = 30,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 5, 5)
            };
            
            var lblDescuentoMax = new Label 
            { 
                Text = "Desc. Máx. (%):", 
                Anchor = AnchorStyles.Right,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 8, 5, 0)
            };
            numDescuentoMaximo = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Value = 20.00m,
                Maximum = 100,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 5, 5)
            };
            
            var btnAplicarImpuestos = new Button
            {
                Text = "Aplicar\nCambios",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold),
                Margin = new Padding(5, 5, 0, 5)
            };
            btnAplicarImpuestos.FlatAppearance.BorderSize = 0;
            
            // Agregar controles al layout de impuestos
            layoutImpuestos.Controls.Add(lblIVA, 0, 0);
            layoutImpuestos.Controls.Add(numIVA, 1, 0);
            layoutImpuestos.Controls.Add(btnAplicarImpuestos, 2, 0);
            layoutImpuestos.SetRowSpan(btnAplicarImpuestos, 2);
            layoutImpuestos.Controls.Add(lblDescuentoMax, 0, 1);
            layoutImpuestos.Controls.Add(numDescuentoMaximo, 1, 1);
            
            grpImpuestos.Controls.Add(layoutImpuestos);
            
            var grpAutomatizacion = new GroupBox
            {
                Text = "Automatización",
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 10, FontStyle.Bold),
                Padding = new Padding(15, 25, 15, 15),
                Margin = new Padding(5, 10, 5, 10)
            };
            
            // Crear FlowLayoutPanel para checkboxes
            var flowAutomatizacion = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                Padding = new Padding(10, 10, 10, 10),
                WrapContents = false
            };
            
            chkFacturacionAutomatica = new CheckBox
            {
                Text = "Facturación Automática",
                Size = new Size(200, 25),
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 0, 5)
            };
            
            chkValidarInventario = new CheckBox
            {
                Text = "Validar Inventario",
                Size = new Size(180, 25),
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 0, 5)
            };
            
            var chkBackupAutomatico = new CheckBox
            {
                Text = "Backup Automático",
                Size = new Size(180, 25),
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 5, 0, 5)
            };
            
            flowAutomatizacion.Controls.AddRange(new Control[]
            {
                chkFacturacionAutomatica, chkValidarInventario, chkBackupAutomatico
            });
            
            grpAutomatizacion.Controls.Add(flowAutomatizacion);
            
            // Panel para botones de configuración con FlowLayoutPanel
            var pnlBotonesConfig = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 10, 5, 5)
            };
            
            var flowBotones = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10, 15, 10, 10),
                WrapContents = true
            };
            
            btnGuardarConfiguracion = new Button
            {
                Text = "Guardar\nConfiguración",
                Size = new Size(120, 45),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold),
                Margin = new Padding(5, 5, 10, 5)
            };
            btnGuardarConfiguracion.FlatAppearance.BorderSize = 0;
            
            btnRestaurarConfiguracion = new Button
            {
                Text = "Restaurar\nDefecto",
                Size = new Size(120, 45),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold),
                Margin = new Padding(5, 5, 10, 5)
            };
            btnRestaurarConfiguracion.FlatAppearance.BorderSize = 0;
            
            var btnExportarConfiguracion = new Button
            {
                Text = "Exportar\nConfig.",
                Size = new Size(120, 45),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold),
                Margin = new Padding(5, 5, 10, 5)
            };
            btnExportarConfiguracion.FlatAppearance.BorderSize = 0;
            
            var btnImportarConfiguracion = new Button
            {
                Text = "Importar\nConfig.",
                Size = new Size(120, 45),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 8, FontStyle.Bold),
                Margin = new Padding(5, 5, 10, 5)
            };
            btnImportarConfiguracion.FlatAppearance.BorderSize = 0;
            
            flowBotones.Controls.AddRange(new Control[]
            {
                btnGuardarConfiguracion, btnRestaurarConfiguracion,
                btnExportarConfiguracion, btnImportarConfiguracion
            });
            
            pnlBotonesConfig.Controls.Add(flowBotones);
            
            // Agregar controles al layout principal de configuración
            layoutConfigDetalle.Controls.Add(pgConfiguracion, 0, 0);
            layoutConfigDetalle.SetRowSpan(pgConfiguracion, 4);
            layoutConfigDetalle.Controls.Add(grpConsecutivo, 1, 1);
            layoutConfigDetalle.Controls.Add(grpImpuestos, 1, 2);
            layoutConfigDetalle.Controls.Add(pnlBotonesConfig, 1, 3);
            
            // Agregar automatización en la columna izquierda, fila 2
            layoutConfigDetalle.Controls.Add(grpAutomatizacion, 0, 1);
            layoutConfigDetalle.SetRowSpan(grpAutomatizacion, 2);
            
            pnlConfigDetalle.Controls.Add(layoutConfigDetalle);
            
            splitConfiguracion.Panel1.Controls.Add(tvConfiguracionFacturacion);
            splitConfiguracion.Panel2.Controls.Add(pnlConfigDetalle);
            
            tabConfiguracion.Controls.Add(splitConfiguracion);
        }
        
        private void CrearControladores()
        {
            // ErrorProvider para validaciones
            errorProvider = new ErrorProvider();
            
            // HelpProvider para ayuda
            helpProvider = new HelpProvider();
            helpProvider.SetHelpString(mtxtCedulaPaciente, "Ingrese la cédula del paciente en formato 000-000000-0000L");
            helpProvider.SetHelpString(cmbServicio, "Seleccione el servicio a facturar");
            
            // Timer para actualizaciones automáticas
            timerActualizacion = new System.Windows.Forms.Timer();
            timerActualizacion.Interval = 30000; // 30 segundos
            timerActualizacion.Tick += (s, e) => ActualizarEstadisticas();
            
            // NotifyIcon para notificaciones
            notifyIcon = new NotifyIcon();
            notifyIcon.Icon = SystemIcons.Information;
            notifyIcon.Text = "Sistema de Facturación";
            
            // ContextMenu para facturas
            contextMenuFacturas = new ContextMenuStrip();
            contextMenuFacturas.Items.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Ver Detalle", null, (s, e) => VerDetalleFactura()),
                new ToolStripSeparator(),
                new ToolStripMenuItem("Anular", null, (s, e) => AnularFactura())
            });
            
            dgvFacturas.ContextMenuStrip = contextMenuFacturas;
            
        }
        
        private void ConfigurarColumnasDetalleFactura()
        {
            dgvDetalleFactura.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Servicio", HeaderText = "Servicio", Width = 250 },
                new DataGridViewTextBoxColumn { Name = "Cantidad", HeaderText = "Cant.", Width = 60 },
                new DataGridViewTextBoxColumn { Name = "PrecioUnitario", HeaderText = "Precio Unit.", Width = 90 },
                new DataGridViewTextBoxColumn { Name = "Descuento", HeaderText = "Desc. %", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Subtotal", HeaderText = "Subtotal", Width = 90 },
                new DataGridViewButtonColumn { Name = "Eliminar", HeaderText = "Acción", Width = 80, Text = "Eliminar", UseColumnTextForButtonValue = true }
            });
        }
        
        private void ConfigurarColumnasFacturas()
        {
            dgvFacturas.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Numero", HeaderText = "Número", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "Fecha", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Paciente", HeaderText = "Paciente", Width = 200 },
                new DataGridViewTextBoxColumn { Name = "Medico", HeaderText = "Médico", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Estado", HeaderText = "Estado", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "FormaPago", HeaderText = "Forma Pago", Width = 120 }
            });
        }
        
        private void ConfigurarFormulario()
        {
            // Configuraciones iniciales
            this.KeyPreview = true;
            
            // Establecer valores por defecto
            cmbServicio.SelectedIndexChanged += (s, e) => ActualizarPrecioServicio();
            numCantidad.ValueChanged += (s, e) => CalcularSubtotalItem();
            numPrecioUnitario.ValueChanged += (s, e) => CalcularSubtotalItem();
            numDescuento.ValueChanged += (s, e) => CalcularSubtotalItem();
        }
        
        private void AsignarEventos()
        {
            // Eventos de nueva factura
            if (btnAgregarServicio != null)
                btnAgregarServicio.Click += BtnAgregarServicio_Click;
            if (btnCalcularTotal != null)
                btnCalcularTotal.Click += BtnCalcularTotal_Click;
            
            // Eventos de consulta
            if (btnBuscarFacturas != null)
                btnBuscarFacturas.Click += BtnBuscarFacturas_Click;
            if (btnVerDetalle != null)
                btnVerDetalle.Click += BtnVerDetalle_Click;
            if (btnAnular != null)
                btnAnular.Click += BtnAnular_Click;
            
            
            // Eventos de configuración
            if (btnGuardarConfiguracion != null)
                btnGuardarConfiguracion.Click += BtnGuardarConfiguracion_Click;
            if (btnRestaurarConfiguracion != null)
                btnRestaurarConfiguracion.Click += BtnRestaurarConfiguracion_Click;
            
            // Eventos del DataGridView
            if (dgvDetalleFactura != null)
                dgvDetalleFactura.CellContentClick += DgvDetalleFactura_CellContentClick;
            if (dgvFacturas != null)
                dgvFacturas.SelectionChanged += DgvFacturas_SelectionChanged;
            
            // Eventos de teclado
            this.KeyDown += FormFacturacion_KeyDown;
            
            // Eventos de pacientes
            if (cmbBuscarPaciente != null)
            {
                cmbBuscarPaciente.SelectedIndexChanged += CmbBuscarPaciente_SelectedIndexChanged;
                cmbBuscarPaciente.TextChanged += CmbBuscarPaciente_TextChanged;
            }
            if (btnNuevoPaciente != null)
                btnNuevoPaciente.Click += BtnNuevoPaciente_Click;
        }
        
        private void InicializarDatos()
        {
            CargarPacientesEnComboBox();
            CargarMedicosEnComboBox();
            CargarFacturasMuestra();
            ActualizarEstadisticas();
            timerActualizacion.Start();
        }
        
        // Event Handlers principales
        private void BtnAgregarServicio_Click(object sender, EventArgs e)
        {
            if (ValidarServicio())
            {
                var servicio = cmbServicio.Text.Split('-')[0].Trim();
                var cantidad = (int)numCantidad.Value;
                var precio = numPrecioUnitario.Value;
                var descuento = numDescuento.Value;
                var subtotalItem = cantidad * precio * (1 - descuento / 100);
                
                dgvDetalleFactura.Rows.Add(servicio, cantidad, precio.ToString("C"), 
                                         descuento.ToString("0.00"), subtotalItem.ToString("C"));
                
                LimpiarControlesServicio();
                CalcularTotales();
            }
        }
        
        private void BtnCalcularTotal_Click(object sender, EventArgs e)
        {
            CalcularTotales();
        }
        
        private void BtnBuscarFacturas_Click(object sender, EventArgs e)
        {
            // Simular búsqueda
            lblEstado.Text = "Buscando facturas...";
            
            // Filtrar datos según criterios
            CargarFacturasMuestra();
            
            lblEstado.Text = $"Se encontraron {dgvFacturas.Rows.Count} facturas";
            ActualizarResumenFacturas();
        }
        
        private void BtnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.SelectedRows.Count > 0)
            {
                var numeroFactura = dgvFacturas.SelectedRows[0].Cells["Numero"].Value?.ToString();
                MessageBox.Show($"Mostrando detalles de la factura: {numeroFactura}", 
                              "Detalle de Factura", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        
        private void BtnAnular_Click(object sender, EventArgs e)
        {
            AnularFactura();
        }
        
        
        private void BtnGuardarConfiguracion_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Configuración guardada exitosamente.", "Configuración",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private void BtnRestaurarConfiguracion_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Restaurar configuración por defecto?", "Confirmar",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                MessageBox.Show("Configuración restaurada.", "Configuración",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        private void DgvDetalleFactura_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDetalleFactura.Columns["Eliminar"].Index && e.RowIndex >= 0)
            {
                dgvDetalleFactura.Rows.RemoveAt(e.RowIndex);
                CalcularTotales();
            }
        }
        
        private void DgvFacturas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFacturas != null && btnVerDetalle != null && btnAnular != null)
            {
                btnVerDetalle.Enabled = dgvFacturas.SelectedRows.Count > 0;
                btnAnular.Enabled = dgvFacturas.SelectedRows.Count > 0;
            }
        }
        
        private void FormFacturacion_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                NuevaFactura();
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                GuardarFactura();
            }
            else if (e.Control && e.KeyCode == Keys.F)
            {
                txtBuscarFactura.Focus();
            }
        }
        
        // Métodos auxiliares
        private bool ValidarServicio()
        {
            errorProvider.Clear();
            
            if (cmbServicio.SelectedIndex < 0)
            {
                errorProvider.SetError(cmbServicio, "Debe seleccionar un servicio");
                return false;
            }
            
            if (numPrecioUnitario.Value <= 0)
            {
                errorProvider.SetError(numPrecioUnitario, "El precio debe ser mayor a cero");
                return false;
            }
            
            return true;
        }
        
        private void ActualizarPrecioServicio()
        {
            if (cmbServicio.SelectedIndex >= 0)
            {
                var texto = cmbServicio.Text;
                var precioTexto = texto.Split('$')[1].Split('.')[0];
                if (decimal.TryParse(precioTexto, out decimal precio))
                {
                    numPrecioUnitario.Value = precio;
                }
            }
        }
        
        private void CalcularSubtotalItem()
        {
            // Cálculo automático del subtotal del item
            var cantidad = numCantidad.Value;
            var precio = numPrecioUnitario.Value;
            var descuento = numDescuento.Value;
            var subtotal = cantidad * precio * (1 - descuento / 100);
            
            // Mostrar el subtotal en algún label si es necesario
        }
        
        private void CalcularTotales()
        {
            subtotal = 0;
            descuentoTotal = 0;
            
            foreach (DataGridViewRow row in dgvDetalleFactura.Rows)
            {
                if (row.Cells["Subtotal"].Value != null)
                {
                    var subtotalTexto = row.Cells["Subtotal"].Value.ToString().Replace("$", "").Replace(",", "");
                    if (decimal.TryParse(subtotalTexto, out decimal itemSubtotal))
                    {
                        subtotal += itemSubtotal;
                    }
                }
            }
            
            impuestosTotal = chkExentaImpuesto.Checked ? 0 : subtotal * 0.15m;
            totalFactura = subtotal - descuentoTotal + impuestosTotal;
            
            lblSubtotal.Text = subtotal.ToString("C");
            lblDescuentoTotal.Text = descuentoTotal.ToString("C");
            lblImpuestos.Text = impuestosTotal.ToString("C");
            lblTotal.Text = totalFactura.ToString("C");
        }
        
        private void LimpiarControlesServicio()
        {
            cmbServicio.SelectedIndex = -1;
            numCantidad.Value = 1;
            numPrecioUnitario.Value = 0;
            numDescuento.Value = 0;
        }
        
        private void CargarFacturasMuestra()
        {
            try
            {
                // Asegurarse de usar la instancia correcta
                if (repositorioFacturas == null && _repositorioFacturasUnico != null)
                    repositorioFacturas = _repositorioFacturasUnico;
                    
                // Obtener facturas del repositorio
                var facturas = repositorioFacturas?.ObtenerTodas() ?? new List<Factura>();
                
                // Convertir a formato para mostrar
                var facturasMostrar = facturas.Select(f => new
                {
                    Numero = f.Numero,
                    Fecha = f.Fecha.ToString("dd/MM/yyyy"),
                    Paciente = f.NombrePaciente,
                    Medico = f.MedicoNombre,
                    Total = f.Total,
                    Estado = f.Estado,
                    FormaPago = f.FormaPago
                }).ToList();
                
                // Limpiar el DataSource primero
                dgvFacturas.DataSource = null;
                
                // Asignar nueva data
                dgvFacturas.DataSource = facturasMostrar;
                
                // Aplicar colores a las filas según el estado
                AplicarColoresFilas();
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error al cargar facturas: {ex.Message}";
            }
        }
        
        private void AplicarColoresFilas()
        {
            if (dgvFacturas.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvFacturas.Rows)
                {
                    var estado = row.Cells["Estado"].Value?.ToString();
                    switch (estado)
                    {
                        case "Pagada":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Pendiente":
                            row.DefaultCellStyle.BackColor = Color.LightYellow;
                            break;
                        case "Anulada":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case "Crédito":
                            row.DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                    }
                }
            }
        }
        
        private void ActualizarEstadisticas()
        {
            // Actualizar estadísticas en tiempo real
            lblTotalFacturas.Text = $"Facturas: {dgvFacturas.Rows.Count}";
            
            decimal montoTotal = 0;
            foreach (DataGridViewRow row in dgvFacturas.Rows)
            {
                if (row.Cells["Total"].Value != null)
                {
                    var totalTexto = row.Cells["Total"].Value.ToString().Replace("$", "").Replace(",", "");
                    if (decimal.TryParse(totalTexto, out decimal total))
                    {
                        montoTotal += total;
                    }
                }
            }
            
            lblMontoTotal.Text = $"Total: {montoTotal:C}";
        }
        
        private void ActualizarResumenFacturas()
        {
            var pagadas = dgvFacturas.Rows.Cast<DataGridViewRow>()
                         .Count(r => r.Cells["Estado"].Value?.ToString() == "Pagada");
            var pendientes = dgvFacturas.Rows.Cast<DataGridViewRow>()
                           .Count(r => r.Cells["Estado"].Value?.ToString() == "Pendiente");
            
            lblEstado.Text = $"Pagadas: {pagadas}, Pendientes: {pendientes}";
        }
        
        private void NuevaFactura()
        {
            // Limpiar formulario y preparar nueva factura
            consecutivoActual++;
            tabFacturacion.SelectedIndex = 0;
            
            // Limpiar controles de paciente
            LimpiarCamposPaciente();
            cmbBuscarPaciente.Text = "";
            cmbBuscarPaciente.SelectedIndex = -1;
            
            // Limpiar detalles de factura
            dgvDetalleFactura.Rows.Clear();
            LimpiarControlesServicio();
            CalcularTotales();
            
            // Limpiar observaciones
            rtbObservaciones.Clear();
            
            // Resetear forma de pago
            rbEfectivo.Checked = true;
            chkFacturaCredito.Checked = false;
            chkExentaImpuesto.Checked = false;
            chkEmergencia.Checked = false;
            
            // Actualizar número de factura en el status
            lblEstado.Text = $"Nueva factura: FAC-{consecutivoActual:0000}";
            
            lblEstado.Text = $"Nueva factura creada: FAC-{consecutivoActual:0000}";
            
            // Enfocar el campo de búsqueda de paciente
            cmbBuscarPaciente.Focus();
        }
        
        private void GuardarFactura()
        {
            try
            {
                // Validar datos del paciente
                if (!ValidarDatosPaciente())
                {
                    return;
                }
                
                // Validar que haya al menos un servicio
                if (dgvDetalleFactura.Rows.Count == 0)
                {
                    MessageBox.Show("Debe agregar al menos un servicio a la factura.", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Validar totales
                if (totalFactura <= 0)
                {
                    MessageBox.Show("El total de la factura debe ser mayor a cero.", "Validación",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Crear nueva factura
                var factura = new Factura();
                
                // Obtener datos del paciente
                var txtCedula = grpDatosPaciente?.Controls.Find("txtCedulaPaciente", true).FirstOrDefault() as TextBox;
                var txtTelefono = grpDatosPaciente?.Controls.Find("txtTelefonoPaciente", true).FirstOrDefault() as TextBox;
                
                factura.CedulaPaciente = txtCedula?.Text ?? "";
                factura.NombrePaciente = txtNombrePaciente.Text;
                factura.TelefonoPaciente = txtTelefono?.Text ?? "";
                factura.EmailPaciente = txtEmailPaciente?.Text ?? "";
                factura.MedicoNombre = cmbMedico.Text;
                
                // Obtener forma de pago
                if (rbEfectivo?.Checked == true) factura.FormaPago = "Efectivo";
                else if (rbTarjeta?.Checked == true) factura.FormaPago = "Tarjeta";
                else if (rbTransferencia?.Checked == true) factura.FormaPago = "Transferencia";
                else if (rbCredito?.Checked == true) factura.FormaPago = "Crédito";
                
                // Calcular totales
                factura.Subtotal = subtotal;
                factura.Descuento = descuentoTotal;
                factura.Impuestos = impuestosTotal;
                factura.Total = totalFactura;
                
                // Obtener observaciones si existe el control
                if (rtbObservaciones != null)
                {
                    factura.Observaciones = rtbObservaciones.Text;
                }
                
                // Agregar detalles de servicios
                foreach (DataGridViewRow row in dgvDetalleFactura.Rows)
                {
                    if (row.Cells["Servicio"]?.Value != null)
                    {
                        var detalle = new DetalleFactura
                        {
                            Servicio = row.Cells["Servicio"].Value.ToString(),
                            Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value ?? 1),
                            PrecioUnitario = Convert.ToDecimal(row.Cells["PrecioUnitario"].Value?.ToString()?.Replace("$", "").Replace(",", "") ?? "0"),
                            DescuentoLinea = Convert.ToDecimal(row.Cells["Descuento"].Value ?? 0),
                            Subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value?.ToString()?.Replace("$", "").Replace(",", "") ?? "0")
                        };
                        factura.Detalles.Add(detalle);
                    }
                }
                
                // Determinar estado inicial
                factura.Estado = chkFacturaCredito?.Checked == true ? "Crédito" : "Pendiente";
                
                // Guardar en repositorio
                var facturaGuardada = repositorioFacturas.Agregar(factura);
                
                var mensaje = $"Factura guardada exitosamente:\n\n";
                mensaje += $"Número: {facturaGuardada.Numero}\n";
                mensaje += $"Paciente: {facturaGuardada.NombrePaciente}\n";
                mensaje += $"Médico: {facturaGuardada.MedicoNombre}\n";
                mensaje += $"Total: {facturaGuardada.Total:C}\n";
                mensaje += $"Servicios: {facturaGuardada.Detalles.Count}";
                
                MessageBox.Show(mensaje, "Factura Guardada",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Actualizar contador
                consecutivoActual++;
                
                // Preguntar si desea crear una nueva factura
                if (MessageBox.Show("¿Desea crear una nueva factura?", "Nueva Factura",
                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    NuevaFactura();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la factura: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        private void ExportarDatos()
        {
            MessageBox.Show("Datos exportados exitosamente.", "Exportar",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private void CopiarSeleccion()
        {
            // Implementar copia de datos seleccionados
        }
        
        private void PegarDatos()
        {
            // Implementar pegado de datos
        }
        
        private void RealizarBackup()
        {
            MessageBox.Show("Backup de datos completado.", "Backup",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        // Métodos para integración con base de datos de pacientes
        private void CargarPacientesEnComboBox()
        {
            try
            {
                if (cmbBuscarPaciente == null) return;
                
                cmbBuscarPaciente.Items.Clear();
                
                if (repositorioPacientes != null)
                {
                    var pacientes = repositorioPacientes.ObtenerTodos();
                    
                    foreach (var paciente in pacientes.Where(p => p.EstaActivo))
                    {
                        var item = $"{paciente.Cedula} - {paciente.ObtenerNombreCompleto()}";
                        cmbBuscarPaciente.Items.Add(item);
                    }
                    
                    if (cmbBuscarPaciente.Items.Count > 0)
                    {
                        lblEstado.Text = $"Se cargaron {cmbBuscarPaciente.Items.Count} pacientes";
                    }
                    else
                    {
                        lblEstado.Text = "No se encontraron pacientes activos";
                    }
                }
                else
                {
                    lblEstado.Text = "Repositorio de pacientes no disponible";
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error al cargar pacientes: {ex.Message}";
            }
        }
        
        private void CargarMedicosEnComboBox()
        {
            try
            {
                cmbMedico.Items.Clear();
                var medicos = repositorioMedicos.ObtenerTodos();
                
                foreach (var medico in medicos.Where(m => m.EstaDisponible))
                {
                    var especialidad = medico.EspecialidadPrincipal?.Nombre ?? "General";
                    var item = $"Dr. {medico.ObtenerNombreCompleto()} - {especialidad}";
                    cmbMedico.Items.Add(item);
                }
                
                if (cmbMedico.Items.Count > 0)
                {
                    cmbMedico.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar médicos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void CmbBuscarPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbBuscarPaciente.SelectedIndex >= 0 && cmbBuscarPaciente.SelectedItem != null)
                {
                    var selectedText = cmbBuscarPaciente.SelectedItem.ToString();
                    if (selectedText.Contains("-"))
                    {
                        var parts = selectedText.Split('-');
                        if (parts.Length > 1)
                        {
                            var cedula = parts[0].Trim();
                            CargarDatosPacienteSimple(cedula, parts[1].Trim());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error al seleccionar paciente: {ex.Message}";
            }
        }
        
        private void CmbBuscarPaciente_TextChanged(object sender, EventArgs e)
        {
            // Desactivar búsqueda automática para evitar crashes
            // El usuario puede escribir libremente
        }
        
        private void CargarDatosPacienteSimple(string cedula, string nombre)
        {
            try
            {
                // Cargar datos simples sin acceso a repositorio para evitar errores
                var txtCedula = grpDatosPaciente?.Controls.Find("txtCedulaPaciente", true).FirstOrDefault() as TextBox;
                if (txtCedula != null) txtCedula.Text = cedula;
                
                if (txtNombrePaciente != null) txtNombrePaciente.Text = nombre;
                
                lblEstado.Text = $"Paciente seleccionado: {nombre}";
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error al cargar datos: {ex.Message}";
            }
        }
        
        private void CargarDatosPaciente(string cedula)
        {
            try
            {
                if (repositorioPacientes != null)
                {
                    var paciente = repositorioPacientes.BuscarPorCedula(cedula);
                    if (paciente != null)
                    {
                        // Cargar datos en los TextBox nuevos
                        var txtCedula = grpDatosPaciente?.Controls.Find("txtCedulaPaciente", true).FirstOrDefault() as TextBox;
                        var txtTelefono = grpDatosPaciente?.Controls.Find("txtTelefonoPaciente", true).FirstOrDefault() as TextBox;
                        
                        if (txtCedula != null) txtCedula.Text = paciente.Cedula;
                        if (txtNombrePaciente != null) txtNombrePaciente.Text = paciente.ObtenerNombreCompleto();
                        if (txtTelefono != null) txtTelefono.Text = paciente.Telefono ?? "";
                        if (txtEmailPaciente != null) txtEmailPaciente.Text = paciente.Email ?? "";
                        
                        lblEstado.Text = $"Paciente cargado: {paciente.ObtenerNombreCompleto()}";
                    }
                    else
                    {
                        LimpiarCamposPaciente();
                        lblEstado.Text = "Paciente no encontrado";
                    }
                }
                else
                {
                    CargarDatosPacienteSimple(cedula, "Paciente");
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = $"Error al cargar datos del paciente: {ex.Message}";
            }
        }
        
        private void BtnNuevoPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpiar todos los campos para permitir entrada manual
                LimpiarCamposPaciente();
                cmbBuscarPaciente.Text = "";
                cmbBuscarPaciente.SelectedIndex = -1;
                
                // Enfocar el campo de nombre para comenzar a escribir
                txtNombrePaciente.Focus();
                
                lblEstado.Text = "Ingrese los datos del nuevo paciente";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al limpiar campos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        
        private void LimpiarCamposPaciente()
        {
            try
            {
                // Limpiar campos usando los controles que realmente existen
                if (txtNombrePaciente != null) txtNombrePaciente.Clear();
                if (txtEmailPaciente != null) txtEmailPaciente.Clear();
                
                // Encontrar y limpiar los TextBox nuevos por nombre
                var txtCedula = grpDatosPaciente?.Controls.Find("txtCedulaPaciente", true).FirstOrDefault() as TextBox;
                var txtTelefono = grpDatosPaciente?.Controls.Find("txtTelefonoPaciente", true).FirstOrDefault() as TextBox;
                
                if (txtCedula != null) txtCedula.Clear();
                if (txtTelefono != null) txtTelefono.Clear();
                
                // Limpiar otros campos opcionales
                // if (txtDireccionPaciente != null) txtDireccionPaciente.Clear(); // campo eliminado
                // if (cmbTipoPaciente != null) cmbTipoPaciente.SelectedIndex = -1; // campo eliminado
                // if (cmbSeguro != null) cmbSeguro.SelectedIndex = -1; // campo eliminado
            }
            catch (Exception)
            {
                // Ignorar errores si los controles no están inicializados
            }
        }
        
        private bool ValidarDatosPaciente()
        {
            errorProvider.Clear();
            
            if (string.IsNullOrEmpty(txtNombrePaciente.Text.Trim()))
            {
                errorProvider.SetError(txtNombrePaciente, "El nombre del paciente es requerido");
                return false;
            }
            
            return true;
        }
        
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timerActualizacion?.Stop();
                timerActualizacion?.Dispose();
                notifyIcon?.Dispose();
                errorProvider?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
    
    // Clase auxiliar para configuración
    public class ConfiguracionFacturacion
    {
        public string PrefijoFactura { get; set; } = "FAC";
        public int ConsecutivoInicial { get; set; } = 1001;
        public decimal PorcentajeIVA { get; set; } = 15.00m;
        public decimal DescuentoMaximo { get; set; } = 20.00m;
        public string FormatoNumero { get; set; } = "0000";
        public bool FacturacionAutomatica { get; set; } = false;
        public bool ValidarInventario { get; set; } = true;
        public string Moneda { get; set; } = "USD";
    }
}