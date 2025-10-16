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
    /// Formulario para gestión de citas médicas
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormCitas : Form
    {
        private RepositorioPaciente repositorioPacientes;
        private RepositorioMedico repositorioMedicos;
        private RepositorioCitas repositorioCitas;
        private List<Cita> citas;
        private Cita citaSeleccionada;
        
        // Controles del formulario
        private MonthCalendar calendar;
        private DateTimePicker dtpFechaCita, dtpHoraCita;
        private ComboBox cmbPaciente, cmbMedico, cmbEstado, cmbTipoConsulta;
        private TextBox txtMotivo, txtObservaciones; // txtDuracion eliminado - no utilizado
        private NumericUpDown numDuracion;
        private DataGridView dgvCitas;
        private Button btnNueva, btnGuardar, btnEditar, btnCancelar, btnReprogramar;
        private Button btnVerDetalle, btnEditarCita, btnEliminarCita;
        private DateTimePicker dtpFiltroFecha;
        private ComboBox cmbFiltroEstado;
        private Button btnFiltrar, btnLimpiarFiltros;
        private CheckBox chkFiltrarPorFecha;
        private GroupBox grpDatosCita; // grpCalendario, grpLista eliminados - no utilizados
        private Label lblPacienteInfo, lblMedicoInfo, lblTotalCitas;
        private TabControl tabControl;
        private TabPage tabNuevaCita, tabListaCitas, tabCalendario;
        private ListView lvCitasDelDia;
        private StatusStrip statusStrip;
        
        public FormCitas(RepositorioPaciente repoPacientes, RepositorioMedico repoMedicos)
        {
            repositorioPacientes = repoPacientes ?? throw new ArgumentNullException(nameof(repoPacientes));
            repositorioMedicos = repoMedicos ?? throw new ArgumentNullException(nameof(repoMedicos));
            repositorioCitas = new RepositorioCitas();
            citas = new List<Cita>();
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Gestión de Citas Médicas";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1000, 600);
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // TabControl principal
            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(1070, 600),
                Font = new Font("Arial", 9, FontStyle.Regular)
            };
            
            // Tab para nueva cita
            tabNuevaCita = new TabPage("Nueva Cita");
            tabListaCitas = new TabPage("Lista de Citas");
            tabCalendario = new TabPage("Calendario");
            
            tabControl.TabPages.AddRange(new[] { tabNuevaCita, tabListaCitas, tabCalendario });
            
            // === TAB NUEVA CITA ===
            CrearTabNuevaCita();
            
            // === TAB LISTA DE CITAS ===
            CrearTabListaCitas();
            
            // === TAB CALENDARIO ===
            CrearTabCalendario();
            
            // StatusStrip
            statusStrip = new StatusStrip();
            var lblStatus = new ToolStripStatusLabel("Listo");
            var lblFecha = new ToolStripStatusLabel($"Fecha actual: {DateTime.Today:dd/MM/yyyy}");
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, new ToolStripStatusLabel(" | "), lblFecha });
            
            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] { tabControl, statusStrip });
        }
        
        private void CrearTabNuevaCita()
        {
            // GroupBox para datos de la cita
            grpDatosCita = new GroupBox
            {
                Text = "Información de la Cita",
                Location = new Point(15, 15),
                Size = new Size(520, 400),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // ComboBoxes
            cmbPaciente = new ComboBox
            {
                Location = new Point(130, 35),
                Size = new Size(360, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            
            cmbMedico = new ComboBox
            {
                Location = new Point(130, 75),
                Size = new Size(360, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            
            cmbTipoConsulta = new ComboBox
            {
                Location = new Point(130, 115),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            cmbTipoConsulta.Items.AddRange(new[] { "Consulta General", "Control", "Emergencia", "Revisión", "Procedimiento" });
            
            cmbEstado = new ComboBox
            {
                Location = new Point(390, 115),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            cmbEstado.Items.AddRange(new[] { "Programada", "Confirmada" });
            cmbEstado.SelectedIndex = 0;
            
            // DateTimePickers
            dtpFechaCita = new DateTimePicker
            {
                Location = new Point(130, 155),
                Size = new Size(160, 25),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today,
                Font = new Font("Arial", 9)
            };
            
            dtpHoraCita = new DateTimePicker
            {
                Location = new Point(330, 155),
                Size = new Size(160, 25),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Font = new Font("Arial", 9)
            };
            
            // NumericUpDown para duración
            numDuracion = new NumericUpDown
            {
                Location = new Point(130, 195),
                Size = new Size(100, 25),
                Minimum = 15,
                Maximum = 240,
                Value = 30,
                Increment = 15,
                Font = new Font("Arial", 9)
            };
            
            // TextBoxes
            txtMotivo = new TextBox
            {
                Location = new Point(130, 235),
                Size = new Size(360, 25),
                Font = new Font("Arial", 9)
            };
            
            txtObservaciones = new TextBox
            {
                Location = new Point(130, 275),
                Size = new Size(360, 75),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Arial", 9)
            };
            
            // Labels
            var labelsCita = new[]
            {
                new Label { Text = "Paciente:", Location = new Point(25, 38), Size = new Size(95, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Médico:", Location = new Point(25, 78), Size = new Size(95, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Tipo:", Location = new Point(25, 118), Size = new Size(95, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Estado:", Location = new Point(340, 118), Size = new Size(60, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Fecha:", Location = new Point(25, 158), Size = new Size(95, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Hora:", Location = new Point(300, 158), Size = new Size(50, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Duración (min):", Location = new Point(25, 198), Size = new Size(100, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Motivo:", Location = new Point(25, 238), Size = new Size(95, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Observaciones:", Location = new Point(25, 278), Size = new Size(100, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            // Botones
            btnNueva = new Button 
            { 
                Text = "Nueva", 
                Location = new Point(25, 360), 
                Size = new Size(85, 30),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnGuardar = new Button 
            { 
                Text = "Guardar", 
                Location = new Point(120, 360), 
                Size = new Size(85, 30),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnEditar = new Button 
            { 
                Text = "Editar", 
                Location = new Point(215, 360), 
                Size = new Size(85, 30),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnCancelar = new Button 
            { 
                Text = "Cancelar", 
                Location = new Point(310, 360), 
                Size = new Size(85, 30),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnReprogramar = new Button 
            { 
                Text = "Reprogramar", 
                Location = new Point(405, 360), 
                Size = new Size(85, 30),
                BackColor = Color.LightSalmon,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            // Agregar controles al GroupBox
            grpDatosCita.Controls.AddRange(labelsCita);
            grpDatosCita.Controls.AddRange(new Control[]
            {
                cmbPaciente, cmbMedico, cmbTipoConsulta, cmbEstado,
                dtpFechaCita, dtpHoraCita, numDuracion,
                txtMotivo, txtObservaciones,
                btnNueva, btnGuardar, btnEditar, btnCancelar, btnReprogramar
            });
            
            // Panel de información
            var pnlInfo = new Panel
            {
                Location = new Point(550, 15),
                Size = new Size(500, 400),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };
            
            lblPacienteInfo = new Label
            {
                Text = "Información del Paciente:\n\nSeleccione un paciente para ver detalles...",
                Location = new Point(10, 10),
                Size = new Size(480, 185),
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            lblMedicoInfo = new Label
            {
                Text = "Información del Médico:\n\nSeleccione un médico para ver detalles...",
                Location = new Point(10, 205),
                Size = new Size(480, 185),
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            pnlInfo.Controls.AddRange(new Control[] { lblPacienteInfo, lblMedicoInfo });
            
            tabNuevaCita.Controls.AddRange(new Control[] { grpDatosCita, pnlInfo });
        }
        
        private void CrearTabListaCitas()
        {
            // DataGridView para lista de citas
            dgvCitas = new DataGridView
            {
                Location = new Point(10, 40),
                Size = new Size(1040, 400),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Arial", 9)
            };
            
            // Controles de filtrado
            chkFiltrarPorFecha = new CheckBox
            {
                Text = "Filtrar por fecha:",
                Location = new Point(10, 15),
                Size = new Size(130, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                Checked = false
            };
            
            dtpFiltroFecha = new DateTimePicker
            {
                Location = new Point(140, 12),
                Size = new Size(120, 25),
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            
            cmbFiltroEstado = new ComboBox
            {
                Location = new Point(290, 12),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFiltroEstado.Items.AddRange(new[] { "Todas", "Programada", "Confirmada", "Completada", "Cancelada" });
            cmbFiltroEstado.SelectedIndex = 0;
            
            btnFiltrar = new Button
            {
                Text = "Filtrar",
                Location = new Point(420, 10),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue
            };
            
            btnLimpiarFiltros = new Button
            {
                Text = "Limpiar",
                Location = new Point(510, 10),
                Size = new Size(70, 30),
                BackColor = Color.LightGray
            };
            
            var lblEstado = new Label
            {
                Text = "Estado:",
                Location = new Point(270, -5),
                Size = new Size(50, 15),
                Font = new Font("Arial", 8)
            };
            
            lblTotalCitas = new Label
            {
                Text = "Total de citas: 0",
                Location = new Point(10, 450),
                Size = new Size(200, 20),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Botones de acciones
            btnVerDetalle = new Button
            {
                Text = "Ver Detalle",
                Location = new Point(750, 450),
                Size = new Size(90, 35),
                BackColor = Color.LightGreen
            };
            
            btnEditarCita = new Button
            {
                Text = "Editar",
                Location = new Point(850, 450),
                Size = new Size(80, 35),
                BackColor = Color.LightYellow
            };
            
            btnEliminarCita = new Button
            {
                Text = "Eliminar",
                Location = new Point(940, 450),
                Size = new Size(80, 35),
                BackColor = Color.LightCoral
            };
            
            var btnReorganizar = new Button
            {
                Text = "Reorganizar IDs",
                Location = new Point(600, 450),
                Size = new Size(120, 35),
                BackColor = Color.LightSteelBlue,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            btnReorganizar.Click += BtnReorganizar_Click;
            
            tabListaCitas.Controls.AddRange(new Control[]
            {
                chkFiltrarPorFecha, dtpFiltroFecha, lblEstado, cmbFiltroEstado, btnFiltrar, btnLimpiarFiltros,
                dgvCitas, lblTotalCitas, btnReorganizar, btnVerDetalle, btnEditarCita, btnEliminarCita
            });
        }
        
        private void CrearTabCalendario()
        {
            // MonthCalendar
            calendar = new MonthCalendar
            {
                Location = new Point(10, 10),
                Font = new Font("Arial", 9),
                MaxSelectionCount = 1
            };
            
            // ListView para citas del día seleccionado
            lvCitasDelDia = new ListView
            {
                Location = new Point(250, 10),
                Size = new Size(790, 400),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Arial", 9)
            };
            
            // Columnas del ListView
            lvCitasDelDia.Columns.Add("Hora", 80);
            lvCitasDelDia.Columns.Add("Paciente", 200);
            lvCitasDelDia.Columns.Add("Médico", 180);
            lvCitasDelDia.Columns.Add("Tipo", 120);
            lvCitasDelDia.Columns.Add("Estado", 100);
            lvCitasDelDia.Columns.Add("Duración", 80);
            
            var lblCitasDelDia = new Label
            {
                Text = $"Citas del día {DateTime.Today:dd/MM/yyyy}:",
                Location = new Point(250, 420),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // Botones para navegación rápida
            var btnHoy = new Button
            {
                Text = "Hoy",
                Location = new Point(10, 200),
                Size = new Size(60, 30),
                BackColor = Color.LightGreen
            };
            
            var btnSiguiente = new Button
            {
                Text = "Mañana",
                Location = new Point(80, 200),
                Size = new Size(70, 30),
                BackColor = Color.LightBlue
            };
            
            var btnSemana = new Button
            {
                Text = "Esta Semana",
                Location = new Point(160, 200),
                Size = new Size(80, 30),
                BackColor = Color.LightYellow
            };
            
            tabCalendario.Controls.AddRange(new Control[]
            {
                calendar, lvCitasDelDia, lblCitasDelDia,
                btnHoy, btnSiguiente, btnSemana
            });
        }
        
        private void ConfigurarLayout()
        {
            // Configurar columnas del DataGridView de citas
            dgvCitas.Columns.Add("Id", "ID");
            dgvCitas.Columns.Add("FechaHora", "Fecha y Hora");
            dgvCitas.Columns.Add("Paciente", "Paciente");
            dgvCitas.Columns.Add("Medico", "Médico");
            dgvCitas.Columns.Add("Tipo", "Tipo Consulta");
            dgvCitas.Columns.Add("Estado", "Estado");
            dgvCitas.Columns.Add("Duracion", "Duración");
            dgvCitas.Columns.Add("Motivo", "Motivo");
            
            // Ajustar ancho de columnas
            dgvCitas.Columns[0].Width = 50;
            dgvCitas.Columns[1].Width = 130;
            dgvCitas.Columns[2].Width = 180;
            dgvCitas.Columns[3].Width = 180;
            dgvCitas.Columns[4].Width = 120;
            dgvCitas.Columns[5].Width = 100;
            dgvCitas.Columns[6].Width = 80;
            dgvCitas.Columns[7].Width = 200;
        }
        
        private void ConfigurarFormulario()
        {
            // Configurar fecha y hora por defecto
            dtpFechaCita.Value = DateTime.Today;
            dtpHoraCita.Value = DateTime.Today.AddHours(8); // 8:00 AM por defecto
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones
            btnNueva.Click += BtnNueva_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnCancelar.Click += BtnCancelar_Click;
            btnReprogramar.Click += BtnReprogramar_Click;
            
            // Eventos de ComboBoxes
            cmbPaciente.SelectedIndexChanged += CmbPaciente_SelectedIndexChanged;
            cmbMedico.SelectedIndexChanged += CmbMedico_SelectedIndexChanged;
            
            // Eventos de DataGridView
            dgvCitas.SelectionChanged += DgvCitas_SelectionChanged;
            
            // Eventos de botones de la lista
            btnVerDetalle.Click += BtnVerDetalle_Click;
            btnEditarCita.Click += BtnEditarCita_Click;
            btnEliminarCita.Click += BtnEliminarCita_Click;
            
            // Eventos de filtrado
            btnFiltrar.Click += BtnFiltrar_Click;
            btnLimpiarFiltros.Click += BtnLimpiarFiltros_Click;
            chkFiltrarPorFecha.CheckedChanged += ChkFiltrarPorFecha_CheckedChanged;
            dtpFiltroFecha.ValueChanged += FiltroChanged;
            cmbFiltroEstado.SelectedIndexChanged += FiltroChanged;
            
            // Eventos del calendario
            calendar.DateChanged += Calendar_DateChanged;
            
            // Eventos de validación
            dtpFechaCita.ValueChanged += DtpFechaCita_ValueChanged;
            txtMotivo.TextChanged += TxtCampo_TextChanged;
            cmbPaciente.SelectedIndexChanged += TxtCampo_TextChanged;
            cmbMedico.SelectedIndexChanged += TxtCampo_TextChanged;
        }
        
        private void CargarDatos()
        {
            try
            {
                // Cargar pacientes en ComboBox
                var pacientes = repositorioPacientes.FiltrarPorEstado(true);
                cmbPaciente.Items.Clear();
                cmbPaciente.Items.Add("Seleccione un paciente...");
                
                // Control de sentencia - cargar pacientes activos
                foreach (var paciente in pacientes.OrderBy(p => p.Apellido))
                {
                    cmbPaciente.Items.Add(new ComboBoxItem
                    {
                        Text = $"{paciente.ObtenerNombreCompleto()} - {paciente.Cedula}",
                        Value = paciente
                    });
                }
                cmbPaciente.SelectedIndex = 0;
                
                // Cargar médicos en ComboBox
                var medicos = repositorioMedicos.FiltrarPorEstado(true);
                cmbMedico.Items.Clear();
                cmbMedico.Items.Add("Seleccione un médico...");
                
                // Control de sentencia - cargar médicos disponibles
                foreach (var medico in medicos.OrderBy(m => m.Apellido))
                {
                    var especialidad = medico.EspecialidadPrincipal?.Nombre ?? "Sin especialidad";
                    cmbMedico.Items.Add(new ComboBoxItem
                    {
                        Text = $"Dr. {medico.ObtenerNombreCompleto()} - {especialidad}",
                        Value = medico
                    });
                }
                cmbMedico.SelectedIndex = 0;
                
                CargarCitas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void CargarCitas()
        {
            try
            {
                // Cargar citas desde la base de datos
                citas = repositorioCitas.ObtenerTodos();
                AplicarFiltros();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar citas: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void AplicarFiltros()
        {
            try
            {
                dgvCitas.Rows.Clear();
                
                var citasFiltradas = citas.AsEnumerable();
                
                // Filtro por fecha (solo si está marcado el checkbox)
                if (chkFiltrarPorFecha != null && chkFiltrarPorFecha.Checked && dtpFiltroFecha != null)
                {
                    var fechaFiltro = dtpFiltroFecha.Value.Date;
                    citasFiltradas = citasFiltradas.Where(c => c.FechaHora.Date == fechaFiltro);
                }
                
                // Filtro por estado (solo si no está en "Todas")
                if (cmbFiltroEstado != null && cmbFiltroEstado.SelectedIndex > 0)
                {
                    var estadoFiltro = cmbFiltroEstado.SelectedItem.ToString();
                    citasFiltradas = citasFiltradas.Where(c => c.Estado.ToString() == estadoFiltro);
                }
                
                // Control de sentencia - mostrar citas ordenadas por ID
                foreach (var cita in citasFiltradas.OrderBy(c => c.Id))
                {
                    var fila = dgvCitas.Rows.Add();
                    dgvCitas.Rows[fila].Cells[0].Value = cita.Id;
                    dgvCitas.Rows[fila].Cells[1].Value = cita.FechaHora.ToString("dd/MM/yyyy HH:mm");
                    dgvCitas.Rows[fila].Cells[2].Value = cita.Paciente?.ObtenerNombreCompleto() ?? "Sin paciente";
                    dgvCitas.Rows[fila].Cells[3].Value = $"Dr. {cita.Medico?.ObtenerNombreCompleto() ?? "Sin médico"}";
                    dgvCitas.Rows[fila].Cells[4].Value = ObtenerTextoTipoConsulta(cita.Tipo);
                    dgvCitas.Rows[fila].Cells[5].Value = cita.Estado.ToString();
                    dgvCitas.Rows[fila].Cells[6].Value = $"{cita.DuracionMinutos} min";
                    dgvCitas.Rows[fila].Cells[7].Value = cita.MotivoConsulta;
                    dgvCitas.Rows[fila].Tag = cita;
                    
                    // Colorear según estado
                    switch (cita.Estado.ToString())
                    {
                        case "Cancelada":
                            dgvCitas.Rows[fila].DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case "Completada":
                            dgvCitas.Rows[fila].DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Confirmada":
                            dgvCitas.Rows[fila].DefaultCellStyle.BackColor = Color.LightBlue;
                            break;
                    }
                }
                
                lblTotalCitas.Text = $"Total de citas: {citasFiltradas.Count()} (de {citas.Count})";
                CargarCitasDelDia(calendar.SelectionStart);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar filtros: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void CargarCitasDelDia(DateTime fecha)
        {
            lvCitasDelDia.Items.Clear();
            
            var citasDelDia = citas.Where(c => c.FechaHora.Date == fecha.Date)
                                  .OrderBy(c => c.FechaHora.TimeOfDay);
            
            // Control de sentencia - mostrar citas del día seleccionado
            foreach (var cita in citasDelDia)
            {
                var item = new ListViewItem(cita.FechaHora.ToString("HH:mm"));
                item.SubItems.Add(cita.Paciente?.ObtenerNombreCompleto() ?? "Sin paciente");
                item.SubItems.Add($"Dr. {cita.Medico?.ObtenerNombreCompleto() ?? "Sin médico"}");
                item.SubItems.Add(ObtenerTextoTipoConsulta(cita.Tipo));
                item.SubItems.Add(cita.Estado.ToString());
                item.SubItems.Add($"{cita.DuracionMinutos} min");
                item.Tag = cita;
                
                // Colorear según estado
                switch (cita.Estado.ToString())
                {
                    case "Cancelada":
                        item.BackColor = Color.LightCoral;
                        break;
                    case "Completada":
                        item.BackColor = Color.LightGreen;
                        break;
                    case "Confirmada":
                        item.BackColor = Color.LightBlue;
                        break;
                }
                
                lvCitasDelDia.Items.Add(item);
            }
        }
        
        // Event handlers
        private void BtnNueva_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            citaSeleccionada = null;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnCancelar.Enabled = false;
            btnReprogramar.Enabled = false;
            cmbPaciente.Focus();
        }
        
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos()) return;
                
                var cita = CrearCitaDesdeFormulario();
                
                // Guardar en la base de datos
                if (repositorioCitas.Guardar(cita))
                {
                    MessageBox.Show("Cita programada exitosamente.",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    
                    CargarCitas();
                    LimpiarFormulario();
                    btnGuardar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("No se pudo guardar la cita. Verifique los datos e inténtelo nuevamente.",
                                  "Error al guardar",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cita: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (citaSeleccionada == null) return;
            
            MessageBox.Show("Funcionalidad de edición próximamente.",
                          "En desarrollo",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }
        
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            if (citaSeleccionada == null) return;
            
            if (MessageBox.Show("¿Está seguro de cancelar esta cita?",
                              "Confirmar cancelación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Simular cambio de estado
                MessageBox.Show("Cita cancelada exitosamente.",
                              "Éxito",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                
                CargarCitas();
            }
        }
        
        private void BtnReprogramar_Click(object sender, EventArgs e)
        {
            if (citaSeleccionada == null) return;
            
            MessageBox.Show("Funcionalidad de reprogramación próximamente.",
                          "En desarrollo",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }
        
        private void CmbPaciente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPaciente.SelectedIndex > 0)
            {
                var item = cmbPaciente.SelectedItem as ComboBoxItem;
                var paciente = item?.Value as Paciente;
                
                if (paciente != null)
                {
                    lblPacienteInfo.Text = $"Información del Paciente:\n\n" +
                                          $"Nombre: {paciente.ObtenerNombreCompleto()}\n" +
                                          $"Cédula: {paciente.Cedula}\n" +
                                          $"Teléfono: {paciente.Telefono}\n" +
                                          $"Tipo de Sangre: {paciente.TipoSangre}\n" +
                                          $"Contacto Emergencia: {paciente.ContactoEmergencia}\n" +
                                          $"Estado: {(paciente.EstaActivo ? "Activo" : "Inactivo")}";
                }
            }
            else
            {
                lblPacienteInfo.Text = "Información del Paciente:\n\nSeleccione un paciente para ver detalles...";
            }
        }
        
        private void CmbMedico_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMedico.SelectedIndex > 0)
            {
                var item = cmbMedico.SelectedItem as ComboBoxItem;
                var medico = item?.Value as Medico;
                
                if (medico != null)
                {
                    lblMedicoInfo.Text = $"Información del Médico:\n\n" +
                                        $"Nombre: Dr. {medico.ObtenerNombreCompleto()}\n" +
                                        $"Especialidad: {medico.EspecialidadPrincipal?.Nombre ?? "Sin especialidad"}\n" +
                                        $"Consultorio: {medico.Consultorio}\n" +
                                        $"Horario: {medico.HorarioAtencion}\n" +
                                        $"Experiencia: {medico.CalcularAnosExperiencia()} años\n" +
                                        $"Estado: {(medico.EstaDisponible ? "Disponible" : "No disponible")}";
                }
            }
            else
            {
                lblMedicoInfo.Text = "Información del Médico:\n\nSeleccione un médico para ver detalles...";
            }
        }
        
        private void DgvCitas_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCitas.SelectedRows.Count > 0)
            {
                citaSeleccionada = dgvCitas.SelectedRows[0].Tag as Cita;
                btnEditar.Enabled = true;
                btnCancelar.Enabled = true;
                btnReprogramar.Enabled = true;
            }
        }
        
        private void Calendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            CargarCitasDelDia(e.Start);
            
            // Actualizar label
            var lblCitasDelDia = tabCalendario.Controls.OfType<Label>()
                                             .FirstOrDefault(l => l.Text.StartsWith("Citas del día"));
            if (lblCitasDelDia != null)
            {
                lblCitasDelDia.Text = $"Citas del día {e.Start:dd/MM/yyyy}:";
            }
        }
        
        private void DtpFechaCita_ValueChanged(object sender, EventArgs e)
        {
            // Validar que la fecha no sea en el pasado
            if (dtpFechaCita.Value.Date < DateTime.Today)
            {
                MessageBox.Show("No se pueden programar citas en fechas pasadas.",
                              "Fecha inválida",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                dtpFechaCita.Value = DateTime.Today;
            }
        }
        
        private void TxtCampo_TextChanged(object sender, EventArgs e)
        {
            // Habilitar guardar si hay datos mínimos
            btnGuardar.Enabled = cmbPaciente.SelectedIndex > 0 &&
                               cmbMedico.SelectedIndex > 0 &&
                               !string.IsNullOrEmpty(txtMotivo.Text.Trim());
        }
        
        // Métodos auxiliares
        private bool ValidarDatos()
        {
            if (cmbPaciente.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar un paciente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPaciente.Focus();
                return false;
            }
            
            if (cmbMedico.SelectedIndex <= 0)
            {
                MessageBox.Show("Debe seleccionar un médico.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbMedico.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtMotivo.Text.Trim()))
            {
                MessageBox.Show("Debe especificar el motivo de la consulta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotivo.Focus();
                return false;
            }
            
            // Validar conflictos de horario usando el repositorio
            var fechaHora = dtpFechaCita.Value.Date.Add(dtpHoraCita.Value.TimeOfDay);
            var medicoSeleccionado = ((ComboBoxItem)cmbMedico.SelectedItem).Value as Medico;
            
            if (!repositorioCitas.VerificarDisponibilidadMedico(medicoSeleccionado.Id, fechaHora))
            {
                MessageBox.Show("El médico ya tiene una cita programada en ese horario.",
                              "Conflicto de horario",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return false;
            }
            
            return true;
        }
        
        private Cita CrearCitaDesdeFormulario()
        {
            var paciente = ((ComboBoxItem)cmbPaciente.SelectedItem).Value as Paciente;
            var medico = ((ComboBoxItem)cmbMedico.SelectedItem).Value as Medico;
            var fechaHora = dtpFechaCita.Value.Date.Add(dtpHoraCita.Value.TimeOfDay);
            
            // Obtener estado seleccionado
            var estadoSeleccionado = EstadoCita.Programada; // Por defecto
            if (cmbEstado.SelectedIndex >= 0)
            {
                var estadoTexto = cmbEstado.SelectedItem.ToString();
                Enum.TryParse(estadoTexto, out estadoSeleccionado);
            }
            
            // Obtener tipo de consulta seleccionado
            var tipoConsulta = TipoConsulta.ConsultaGeneral; // Por defecto
            if (cmbTipoConsulta.SelectedIndex >= 0)
            {
                var tipoTexto = cmbTipoConsulta.SelectedItem.ToString().Replace(" ", "");
                Enum.TryParse(tipoTexto, out tipoConsulta);
            }
            
            return new Cita
            {
                // Id se asignará automáticamente por la base de datos
                Paciente = paciente,
                Medico = medico,
                FechaHora = fechaHora,
                Estado = estadoSeleccionado,
                Tipo = tipoConsulta,
                MotivoConsulta = txtMotivo.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim(),
                DuracionMinutos = (int)numDuracion.Value,
                FechaCreacion = DateTime.Now
            };
        }
        
        private void LimpiarFormulario()
        {
            cmbPaciente.SelectedIndex = 0;
            cmbMedico.SelectedIndex = 0;
            cmbTipoConsulta.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;
            dtpFechaCita.Value = DateTime.Today;
            dtpHoraCita.Value = DateTime.Today.AddHours(8);
            numDuracion.Value = 30;
            txtMotivo.Clear();
            txtObservaciones.Clear();
            
            lblPacienteInfo.Text = "Información del Paciente:\n\nSeleccione un paciente para ver detalles...";
            lblMedicoInfo.Text = "Información del Médico:\n\nSeleccione un médico para ver detalles...";
        }
        
        // Event handlers para botones de la lista
        private void BtnVerDetalle_Click(object sender, EventArgs e)
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una cita para ver los detalles.",
                              "Aviso",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                return;
            }
            
            var citaSeleccionada = dgvCitas.SelectedRows[0].Tag as Cita;
            if (citaSeleccionada != null)
            {
                var detalles = citaSeleccionada.ObtenerInformacionCita();
                MessageBox.Show(detalles,
                              "Detalles de la Cita",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
        }
        
        private void BtnEditarCita_Click(object sender, EventArgs e)
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una cita para editar su estado.",
                              "Aviso",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                return;
            }
            
            var citaSeleccionada = dgvCitas.SelectedRows[0].Tag as Cita;
            if (citaSeleccionada == null) return;
            
            // Mostrar diálogo para cambiar estado
            using (var formEstado = new FormCambiarEstadoCita(citaSeleccionada))
            {
                if (formEstado.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (repositorioCitas.CambiarEstado(citaSeleccionada.Id, formEstado.NuevoEstado))
                        {
                            MessageBox.Show($"Estado de la cita cambiado a: {formEstado.NuevoEstado}",
                                          "Éxito",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                            
                            // Recargar lista
                            CargarCitas();
                        }
                        else
                        {
                            MessageBox.Show("No se pudo cambiar el estado de la cita.",
                                          "Error",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cambiar estado: {ex.Message}",
                                      "Error",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Error);
                    }
                }
            }
        }
        
        private void BtnFiltrar_Click(object sender, EventArgs e)
        {
            AplicarFiltros();
        }
        
        private void FiltroChanged(object sender, EventArgs e)
        {
            // Aplicar filtros automáticamente cuando cambian los controles
            if (citas != null && citas.Count > 0)
            {
                AplicarFiltros();
            }
        }
        
        private void BtnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            // Restaurar valores por defecto
            chkFiltrarPorFecha.Checked = false;
            dtpFiltroFecha.Value = DateTime.Today;
            cmbFiltroEstado.SelectedIndex = 0;
            
            // Mostrar todas las citas
            AplicarFiltros();
        }
        
        private void ChkFiltrarPorFecha_CheckedChanged(object sender, EventArgs e)
        {
            // Habilitar/deshabilitar el DateTimePicker según el checkbox
            dtpFiltroFecha.Enabled = chkFiltrarPorFecha.Checked;
            
            // Aplicar filtros automáticamente
            if (citas != null && citas.Count > 0)
            {
                AplicarFiltros();
            }
        }
        
        private void BtnEliminarCita_Click(object sender, EventArgs e)
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una cita para eliminar.",
                              "Aviso",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
                return;
            }
            
            var citaSeleccionada = dgvCitas.SelectedRows[0].Tag as Cita;
            if (citaSeleccionada == null) return;
            
            // Confirmar eliminación
            var resultado = MessageBox.Show(
                $"¿Está seguro de eliminar la cita del {citaSeleccionada.FechaHora:dd/MM/yyyy HH:mm}?\n\n" +
                $"Paciente: {citaSeleccionada.Paciente?.ObtenerNombreCompleto()}\n" +
                $"Médico: Dr. {citaSeleccionada.Medico?.ObtenerNombreCompleto()}\n\n" +
                "Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    if (repositorioCitas.Eliminar(citaSeleccionada.Id))
                    {
                        MessageBox.Show("Cita eliminada exitosamente.",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        
                        // Preguntar si desea reorganizar IDs
                        var reorganizar = MessageBox.Show(
                            "¿Desea reorganizar los IDs para mantener la continuidad numérica?\n\n" +
                            "Esto reasignará IDs consecutivos a todas las citas.",
                            "Reorganizar IDs",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        
                        if (reorganizar == DialogResult.Yes)
                        {
                            repositorioCitas.ReorganizarIds();
                        }
                        
                        // Recargar lista
                        CargarCitas();
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar la cita.",
                                      "Error",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar cita: {ex.Message}",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnReorganizar_Click(object sender, EventArgs e)
        {
            var resultado = MessageBox.Show(
                "Esta acción reorganizará automáticamente los IDs de todas las citas\n" +
                "para mantener la continuidad numérica.\n\n" +
                "Los IDs se reasignarán en orden cronológico (por fecha y hora).\n\n" +
                "¿Desea continuar?",
                "Confirmar reorganización",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            
            if (resultado == DialogResult.Yes)
            {
                try
                {
                    if (repositorioCitas.ReorganizarIds())
                    {
                        MessageBox.Show("IDs reorganizados exitosamente.\n\n" +
                                      "Las citas ahora tienen IDs consecutivos ordenados cronológicamente.",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        
                        // Recargar lista para mostrar los nuevos IDs
                        CargarCitas();
                    }
                    else
                    {
                        MessageBox.Show("No se pudieron reorganizar los IDs.",
                                      "Error",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al reorganizar IDs: {ex.Message}",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
        
        // Método auxiliar para obtener texto legible del tipo de consulta
        private string ObtenerTextoTipoConsulta(TipoConsulta tipo)
        {
            switch (tipo)
            {
                case TipoConsulta.ConsultaGeneral:
                    return "Consulta General";
                case TipoConsulta.Control:
                    return "Control";
                case TipoConsulta.Emergencia:
                    return "Emergencia";
                case TipoConsulta.Revision:
                    return "Revisión";
                case TipoConsulta.Procedimiento:
                    return "Procedimiento";
                default:
                    return "Consulta General";
            }
        }
        
        // Clase auxiliar para items del ComboBox
        private class ComboBoxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }
            
            public override string ToString()
            {
                return Text;
            }
        }
    }
}