using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario de búsqueda avanzada de pacientes
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormBusquedaPacientes : Form
    {
        private RepositorioPaciente repositorio;
        public Paciente PacienteSeleccionado { get; private set; }
        
        // Controles del formulario
        private TextBox txtNombre, txtApellido, txtCedula, txtSeguroSocial;
        private ComboBox cmbTipoSangre; // cmbEstado eliminado - no utilizado
        private DateTimePicker dtpFechaInicio, dtpFechaFin;
        private CheckBox chkUsarRangoFechas; // chkSoloActivos eliminado - no utilizado
        private DataGridView dgvResultados;
        private Button btnBuscar, btnLimpiar, btnSeleccionar, btnCancelar;
        private GroupBox grpFiltros, grpResultados;
        private Label lblCantidadResultados;
        private RadioButton rbTodos, rbActivos, rbInactivos;
        
        public FormBusquedaPacientes(RepositorioPaciente repositorioPacientes)
        {
            repositorio = repositorioPacientes ?? throw new ArgumentNullException(nameof(repositorioPacientes));
            InitializeComponent();
            ConfigurarFormulario();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Búsqueda de Pacientes";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.MinimumSize = new Size(700, 500);
            this.MaximizeBox = false;
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // GroupBox para filtros con mejor organización
            grpFiltros = new GroupBox
            {
                Text = "Filtros de Búsqueda",
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(15, 25, 15, 15),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Crear TableLayoutPanel principal para los filtros
            var layoutFiltros = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 5,
                Padding = new Padding(10, 5, 10, 5)
            };
            
            // Configurar columnas
            layoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            layoutFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            
            // Configurar filas
            layoutFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // Fila 1
            layoutFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // Fila 2
            layoutFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // Fila 3
            layoutFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Fila 4 - fechas
            layoutFiltros.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F)); // Fila 5 - botones
            
            // Crear paneles para cada grupo de controles
            
            // Panel 1: Nombre
            var pnlNombre = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblNombre = new Label 
            { 
                Text = "Nombre:", 
                Location = new Point(0, 8), 
                Size = new Size(60, 20),
                Font = new Font("Arial", 9)
            };
            txtNombre = new TextBox 
            { 
                Location = new Point(65, 5), 
                Size = new Size(120, 23),
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlNombre.Controls.AddRange(new Control[] { lblNombre, txtNombre });
            
            // Panel 2: Apellido
            var pnlApellido = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblApellido = new Label 
            { 
                Text = "Apellido:", 
                Location = new Point(0, 8), 
                Size = new Size(60, 20),
                Font = new Font("Arial", 9)
            };
            txtApellido = new TextBox 
            { 
                Location = new Point(65, 5), 
                Size = new Size(120, 23),
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlApellido.Controls.AddRange(new Control[] { lblApellido, txtApellido });
            
            // Panel 3: Cédula
            var pnlCedula = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblCedula = new Label 
            { 
                Text = "Cédula:", 
                Location = new Point(0, 8), 
                Size = new Size(60, 20),
                Font = new Font("Arial", 9)
            };
            txtCedula = new TextBox 
            { 
                Location = new Point(65, 5), 
                Size = new Size(120, 23),
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlCedula.Controls.AddRange(new Control[] { lblCedula, txtCedula });
            
            // Panel 4: Seguro Social
            var pnlSeguro = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblSeguro = new Label 
            { 
                Text = "Seguro:", 
                Location = new Point(0, 8), 
                Size = new Size(60, 20),
                Font = new Font("Arial", 9)
            };
            txtSeguroSocial = new TextBox 
            { 
                Location = new Point(65, 5), 
                Size = new Size(120, 23),
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlSeguro.Controls.AddRange(new Control[] { lblSeguro, txtSeguroSocial });
            
            // Panel 5: Tipo de Sangre
            var pnlTipoSangre = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblTipoSangre = new Label 
            { 
                Text = "Tipo Sangre:", 
                Location = new Point(0, 8), 
                Size = new Size(80, 20),
                Font = new Font("Arial", 9)
            };
            cmbTipoSangre = new ComboBox
            {
                Location = new Point(85, 5),
                Size = new Size(100, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            cmbTipoSangre.Items.AddRange(new[] { "Todos", "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            cmbTipoSangre.SelectedIndex = 0;
            pnlTipoSangre.Controls.AddRange(new Control[] { lblTipoSangre, cmbTipoSangre });
            
            // Panel 6: Estado (RadioButtons)
            var pnlEstado = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 15, 3) };
            var lblEstado = new Label 
            { 
                Text = "Estado:", 
                Location = new Point(0, 2), 
                Size = new Size(50, 20),
                Font = new Font("Arial", 9)
            };
            
            var pnlRadioButtons = new FlowLayoutPanel
            {
                Location = new Point(0, 20),
                Size = new Size(180, 25),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0)
            };
            
            rbTodos = new RadioButton 
            { 
                Text = "Todos", 
                Size = new Size(60, 20), 
                Checked = true,
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 0, 5, 0)
            };
            rbActivos = new RadioButton 
            { 
                Text = "Activos", 
                Size = new Size(60, 20),
                Font = new Font("Arial", 9),
                Margin = new Padding(0, 0, 5, 0)
            };
            rbInactivos = new RadioButton 
            { 
                Text = "Inactivos", 
                Size = new Size(70, 20),
                Font = new Font("Arial", 9)
            };
            
            pnlRadioButtons.Controls.AddRange(new Control[] { rbTodos, rbActivos, rbInactivos });
            pnlEstado.Controls.AddRange(new Control[] { lblEstado, pnlRadioButtons });
            
            // Panel 7 y 8: Espacio adicional
            var pnlEspacio1 = new Panel { Dock = DockStyle.Fill };
            var pnlEspacio2 = new Panel { Dock = DockStyle.Fill };
            
            // Panel 9: CheckBox para fechas (span 2 columnas)
            var pnlFechas = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            chkUsarRangoFechas = new CheckBox
            {
                Text = "Filtrar por fecha de registro:",
                Location = new Point(0, 8),
                Size = new Size(200, 23),
                Font = new Font("Arial", 9)
            };
            pnlFechas.Controls.Add(chkUsarRangoFechas);
            
            // Panel 10: Fecha Desde
            var pnlFechaDesde = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblDesde = new Label 
            { 
                Text = "Desde:", 
                Location = new Point(0, 8), 
                Size = new Size(50, 20),
                Font = new Font("Arial", 9)
            };
            dtpFechaInicio = new DateTimePicker 
            { 
                Location = new Point(55, 5), 
                Size = new Size(120, 23),
                Format = DateTimePickerFormat.Short,
                Enabled = false,
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlFechaDesde.Controls.AddRange(new Control[] { lblDesde, dtpFechaInicio });
            
            // Panel 11: Fecha Hasta
            var pnlFechaHasta = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 3, 5, 3) };
            var lblHasta = new Label 
            { 
                Text = "Hasta:", 
                Location = new Point(0, 8), 
                Size = new Size(50, 20),
                Font = new Font("Arial", 9)
            };
            dtpFechaFin = new DateTimePicker 
            { 
                Location = new Point(55, 5), 
                Size = new Size(120, 23),
                Format = DateTimePickerFormat.Short,
                Enabled = false,
                Font = new Font("Arial", 9),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlFechaHasta.Controls.AddRange(new Control[] { lblHasta, dtpFechaFin });
            
            // Panel 12: Espacio
            var pnlEspacio3 = new Panel { Dock = DockStyle.Fill };
            
            // Panel 13-14: Botones (span 2 columnas)
            var pnlBotones = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 8, 5, 3) };
            
            btnBuscar = new Button 
            { 
                Text = "Buscar", 
                Size = new Size(100, 32), 
                Location = new Point(50, 0),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnBuscar.FlatAppearance.BorderSize = 0;
            
            btnLimpiar = new Button 
            { 
                Text = "Limpiar", 
                Size = new Size(100, 32), 
                Location = new Point(160, 0),
                BackColor = Color.FromArgb(220, 220, 220),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9)
            };
            btnLimpiar.FlatAppearance.BorderSize = 0;
            
            pnlBotones.Controls.AddRange(new Control[] { btnBuscar, btnLimpiar });
            
            // Agregar paneles al TableLayoutPanel
            // Fila 1
            layoutFiltros.Controls.Add(pnlNombre, 0, 0);
            layoutFiltros.Controls.Add(pnlApellido, 1, 0);
            layoutFiltros.Controls.Add(pnlCedula, 2, 0);
            layoutFiltros.Controls.Add(pnlSeguro, 3, 0);
            
            // Fila 2
            layoutFiltros.Controls.Add(pnlTipoSangre, 0, 1);
            layoutFiltros.Controls.Add(pnlEstado, 1, 1);
            layoutFiltros.SetColumnSpan(pnlEstado, 2);
            layoutFiltros.Controls.Add(pnlEspacio1, 3, 1);
            
            // Fila 3
            layoutFiltros.Controls.Add(pnlFechas, 0, 2);
            layoutFiltros.SetColumnSpan(pnlFechas, 2);
            layoutFiltros.Controls.Add(pnlFechaDesde, 2, 2);
            layoutFiltros.Controls.Add(pnlFechaHasta, 3, 2);
            
            // Fila 4 - espacio
            layoutFiltros.Controls.Add(new Panel(), 0, 3);
            
            // Fila 5 - botones
            layoutFiltros.Controls.Add(pnlBotones, 1, 4);
            layoutFiltros.SetColumnSpan(pnlBotones, 2);
            
            grpFiltros.Controls.Add(layoutFiltros);
            
            // GroupBox para resultados con mejor organización
            grpResultados = new GroupBox
            {
                Text = "Resultados de Búsqueda",
                Dock = DockStyle.Fill,
                Margin = new Padding(10, 10, 10, 10),
                Padding = new Padding(15, 25, 15, 15),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Crear TableLayoutPanel para los resultados
            var layoutResultados = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(5)
            };
            
            // Configurar filas
            layoutResultados.RowStyles.Add(new RowStyle(SizeType.Percent, 85F)); // DataGridView
            layoutResultados.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F)); // Label de conteo
            layoutResultados.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F)); // Botones
            
            // DataGridView para resultados
            dgvResultados = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Arial", 9),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.AliceBlue },
                GridColor = Color.LightGray,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 240, 240),
                    Font = new Font("Arial", 9, FontStyle.Bold)
                },
                Margin = new Padding(5)
            };
            
            // Panel para el label de cantidad
            var pnlConteo = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 5, 5, 0) };
            lblCantidadResultados = new Label
            {
                Text = "Resultados encontrados: 0",
                Location = new Point(5, 8),
                Size = new Size(300, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 130, 180)
            };
            pnlConteo.Controls.Add(lblCantidadResultados);
            
            // Panel para botones con mejor organización
            var pnlBotonesResultados = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5, 5, 5, 5) };
            
            btnSeleccionar = new Button
            {
                Text = "Seleccionar",
                Size = new Size(120, 35),
                Location = new Point(0, 5),
                BackColor = Color.FromArgb(60, 179, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false,
                Anchor = AnchorStyles.Right
            };
            btnSeleccionar.FlatAppearance.BorderSize = 0;
            
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(120, 35),
                Location = new Point(130, 5),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Arial", 9, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
                Anchor = AnchorStyles.Right
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            
            // Calcular posición de botones para alinearlos a la derecha
            this.Resize += (s, e) => {
                var formWidth = this.ClientSize.Width;
                btnCancelar.Location = new Point(formWidth - 140, 5);
                btnSeleccionar.Location = new Point(formWidth - 270, 5);
            };
            
            pnlBotonesResultados.Controls.AddRange(new Control[] { btnSeleccionar, btnCancelar });
            
            // Agregar controles al layout de resultados
            layoutResultados.Controls.Add(dgvResultados, 0, 0);
            layoutResultados.Controls.Add(pnlConteo, 0, 1);
            layoutResultados.Controls.Add(pnlBotonesResultados, 0, 2);
            
            grpResultados.Controls.Add(layoutResultados);
            
            // Crear TableLayoutPanel principal para organizar todo el formulario
            var layoutPrincipal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 220F)); // Filtros
            layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Resultados
            
            // Agregar controles al layout principal
            layoutPrincipal.Controls.Add(grpFiltros, 0, 0);
            layoutPrincipal.Controls.Add(grpResultados, 0, 1);
            
            // Agregar el layout principal al formulario
            this.Controls.Add(layoutPrincipal);
            
            this.CancelButton = btnCancelar;
        }
        
        private void ConfigurarLayout()
        {
            // Configurar columnas del DataGridView
            dgvResultados.Columns.Add("Id", "ID");
            dgvResultados.Columns.Add("NombreCompleto", "Nombre Completo");
            dgvResultados.Columns.Add("Cedula", "Cédula");
            dgvResultados.Columns.Add("TipoSangre", "Tipo Sangre");
            dgvResultados.Columns.Add("Telefono", "Teléfono");
            dgvResultados.Columns.Add("FechaRegistro", "F. Registro");
            dgvResultados.Columns.Add("Estado", "Estado");
            
            // Ajustar ancho de columnas
            dgvResultados.Columns[0].Width = 50;
            dgvResultados.Columns[1].Width = 200;
            dgvResultados.Columns[2].Width = 100;
            dgvResultados.Columns[3].Width = 80;
            dgvResultados.Columns[4].Width = 100;
            dgvResultados.Columns[5].Width = 80;
            dgvResultados.Columns[6].Width = 70;
        }
        
        private void ConfigurarFormulario()
        {
            // Configuración inicial
            dtpFechaInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Today;
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones
            btnBuscar.Click += BtnBuscar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            btnSeleccionar.Click += BtnSeleccionar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            
            // Eventos de controles
            chkUsarRangoFechas.CheckedChanged += ChkUsarRangoFechas_CheckedChanged;
            dgvResultados.SelectionChanged += DgvResultados_SelectionChanged;
            dgvResultados.DoubleClick += DgvResultados_DoubleClick;
            
            // Eventos de teclas
            txtNombre.KeyPress += TxtBusqueda_KeyPress;
            txtApellido.KeyPress += TxtBusqueda_KeyPress;
            txtCedula.KeyPress += TxtBusqueda_KeyPress;
            txtSeguroSocial.KeyPress += TxtBusqueda_KeyPress;
        }
        
        // Event handlers
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                RealizarBusqueda();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la búsqueda: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFiltros();
            LimpiarResultados();
        }
        
        private void BtnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvResultados.SelectedRows.Count > 0)
            {
                PacienteSeleccionado = dgvResultados.SelectedRows[0].Tag as Paciente;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            PacienteSeleccionado = null;
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        
        private void ChkUsarRangoFechas_CheckedChanged(object sender, EventArgs e)
        {
            dtpFechaInicio.Enabled = chkUsarRangoFechas.Checked;
            dtpFechaFin.Enabled = chkUsarRangoFechas.Checked;
        }
        
        private void DgvResultados_SelectionChanged(object sender, EventArgs e)
        {
            btnSeleccionar.Enabled = dgvResultados.SelectedRows.Count > 0;
        }
        
        private void DgvResultados_DoubleClick(object sender, EventArgs e)
        {
            if (dgvResultados.SelectedRows.Count > 0)
            {
                BtnSeleccionar_Click(sender, e);
            }
        }
        
        private void TxtBusqueda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnBuscar_Click(sender, EventArgs.Empty);
            }
        }
        
        // Métodos principales
        private void RealizarBusqueda()
        {
            LimpiarResultados();
            
            var criterios = new Dictionary<string, object>();
            var resultados = new List<Paciente>();
            
            // Aplicar filtros básicos de texto
            if (!string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                var pacientesPorNombre = repositorio.BuscarPorNombre(txtNombre.Text.Trim());
                resultados = resultados.Count == 0 ? pacientesPorNombre : 
                           resultados.Intersect(pacientesPorNombre).ToList();
            }
            
            if (!string.IsNullOrEmpty(txtApellido.Text.Trim()))
            {
                var pacientesPorApellido = repositorio.BuscarPorTexto(txtApellido.Text.Trim())
                    .Where(p => p.Apellido.Contains(txtApellido.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    .ToList();
                resultados = resultados.Count == 0 ? pacientesPorApellido :
                           resultados.Intersect(pacientesPorApellido).ToList();
            }
            
            if (!string.IsNullOrEmpty(txtCedula.Text.Trim()))
            {
                var pacientesPorCedula = repositorio.BuscarPorTexto(txtCedula.Text.Trim())
                    .Where(p => p.Cedula.Contains(txtCedula.Text.Trim()))
                    .ToList();
                resultados = resultados.Count == 0 ? pacientesPorCedula :
                           resultados.Intersect(pacientesPorCedula).ToList();
            }
            
            if (!string.IsNullOrEmpty(txtSeguroSocial.Text.Trim()))
            {
                var paciente = repositorio.BuscarPorSeguroSocial(txtSeguroSocial.Text.Trim());
                if (paciente != null)
                {
                    resultados = resultados.Count == 0 ? new List<Paciente> { paciente } :
                               resultados.Where(p => p.Id == paciente.Id).ToList();
                }
                else
                {
                    resultados.Clear();
                }
            }
            
            // Si no se especificaron filtros de texto, obtener todos
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()) &&
                string.IsNullOrEmpty(txtApellido.Text.Trim()) &&
                string.IsNullOrEmpty(txtCedula.Text.Trim()) &&
                string.IsNullOrEmpty(txtSeguroSocial.Text.Trim()))
            {
                resultados = repositorio.ObtenerTodos();
            }
            
            // Aplicar filtro por tipo de sangre
            if (cmbTipoSangre.SelectedIndex > 0) // No es "Todos"
            {
                var tipoSangre = cmbTipoSangre.Text;
                resultados = resultados.Where(p => p.TipoSangre == tipoSangre).ToList();
            }
            
            // Aplicar filtro por estado
            if (rbActivos.Checked)
            {
                resultados = resultados.Where(p => p.EstaActivo).ToList();
            }
            else if (rbInactivos.Checked)
            {
                resultados = resultados.Where(p => !p.EstaActivo).ToList();
            }
            
            // Aplicar filtro por rango de fechas
            if (chkUsarRangoFechas.Checked)
            {
                var fechaInicio = dtpFechaInicio.Value.Date;
                var fechaFin = dtpFechaFin.Value.Date.AddDays(1);
                
                resultados = resultados.Where(p => 
                    p.FechaRegistro.Date >= fechaInicio && 
                    p.FechaRegistro.Date < fechaFin).ToList();
            }
            
            // Cargar resultados en el grid
            CargarResultados(resultados);
        }
        
        private void CargarResultados(List<Paciente> pacientes)
        {
            dgvResultados.Rows.Clear();
            
            // Control de sentencia - cargar resultados
            foreach (var paciente in pacientes.OrderBy(p => p.Apellido).ThenBy(p => p.Nombre))
            {
                var fila = dgvResultados.Rows.Add();
                dgvResultados.Rows[fila].Cells[0].Value = paciente.Id;
                dgvResultados.Rows[fila].Cells[1].Value = paciente.ObtenerNombreCompleto();
                dgvResultados.Rows[fila].Cells[2].Value = paciente.Cedula;
                dgvResultados.Rows[fila].Cells[3].Value = paciente.TipoSangre;
                dgvResultados.Rows[fila].Cells[4].Value = paciente.Telefono;
                dgvResultados.Rows[fila].Cells[5].Value = paciente.FechaRegistro.ToString("dd/MM/yyyy");
                dgvResultados.Rows[fila].Cells[6].Value = paciente.EstaActivo ? "Activo" : "Inactivo";
                dgvResultados.Rows[fila].Tag = paciente;
                
                // Colorear filas según estado
                if (!paciente.EstaActivo)
                {
                    dgvResultados.Rows[fila].DefaultCellStyle.BackColor = Color.LightGray;
                }
            }
            
            lblCantidadResultados.Text = $"Resultados encontrados: {pacientes.Count}";
            
            // Control de sentencia - mensaje según cantidad de resultados
            if (pacientes.Count == 0)
            {
                MessageBox.Show("No se encontraron pacientes con los criterios especificados.",
                              "Sin resultados",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            else if (pacientes.Count > 100)
            {
                MessageBox.Show($"Se encontraron {pacientes.Count} resultados. " +
                              "Considere refinar los filtros para obtener resultados más específicos.",
                              "Muchos resultados",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
        
        private void LimpiarFiltros()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            txtSeguroSocial.Clear();
            cmbTipoSangre.SelectedIndex = 0;
            rbTodos.Checked = true;
            chkUsarRangoFechas.Checked = false;
            dtpFechaInicio.Value = DateTime.Today.AddMonths(-1);
            dtpFechaFin.Value = DateTime.Today;
        }
        
        private void LimpiarResultados()
        {
            dgvResultados.Rows.Clear();
            lblCantidadResultados.Text = "Resultados encontrados: 0";
            btnSeleccionar.Enabled = false;
            PacienteSeleccionado = null;
        }
    }
}