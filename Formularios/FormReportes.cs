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
    /// Formulario de reportes y estadísticas del sistema
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormReportes : Form
    {
        private RepositorioPaciente repositorioPacientes;
        private RepositorioMedico repositorioMedicos;
        private RepositorioCitas repositorioCitas;
        
        // Controles del formulario
        private TabControl tabReportes;
        private TabPage tabPacientes, tabMedicos, tabEstadisticas, tabGraficos;
        private RichTextBox rtbReportePacientes, rtbReporteMedicos;
        private ListView lvEstadisticas;
        private PictureBox pbGrafico;
        private ComboBox cmbTipoReporte, cmbPeriodo, cmbTipoGrafico;
        private DateTimePicker dtpFechaInicio, dtpFechaFin;
        private Button btnGenerar, btnExportar, btnImprimir, btnActualizar;
        private GroupBox grpFiltros; // grpOpciones eliminado - no utilizado
        private Label lblTotalPacientes, lblTotalMedicos, lblResumen;
        private ProgressBar pbProgreso;
        private CheckBox chkIncluirInactivos, chkDetalles;
        private RadioButton rbResumen, rbDetallado, rbCompleto;
        private NumericUpDown numRegistrosPorPagina;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;
        
        public FormReportes()
        {
            // Constructor por defecto para demo
            repositorioPacientes = new RepositorioPaciente();
            repositorioMedicos = new RepositorioMedico();
            repositorioCitas = new RepositorioCitas();
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        public FormReportes(RepositorioPaciente repoPacientes, RepositorioMedico repoMedicos)
        {
            repositorioPacientes = repoPacientes ?? throw new ArgumentNullException(nameof(repoPacientes));
            repositorioMedicos = repoMedicos ?? throw new ArgumentNullException(nameof(repoMedicos));
            repositorioCitas = new RepositorioCitas();
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Reportes y Estadísticas";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(900, 600);
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // TabControl principal
            tabReportes = new TabControl
            {
                Location = new Point(10, 60),
                Size = new Size(970, 580),
                Font = new Font("Arial", 9, FontStyle.Regular)
            };
            
            // Crear las pestañas
            tabPacientes = new TabPage("Reporte de Pacientes");
            tabMedicos = new TabPage("Reporte de Médicos");
            tabEstadisticas = new TabPage("Estadísticas");
            tabGraficos = new TabPage("Gráficos");
            
            tabReportes.TabPages.AddRange(new[] { tabPacientes, tabMedicos, tabEstadisticas, tabGraficos });
            
            // Panel superior con filtros
            CrearPanelFiltros();
            
            // Crear contenido de cada tab
            CrearTabPacientes();
            CrearTabMedicos();
            CrearTabEstadisticas();
            CrearTabGraficos();
            
            // Panel inferior con botones
            CrearPanelBotones();
            
            // StatusStrip para mostrar el estado de filtros
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel("Listo")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            statusStrip.Items.Add(statusLabel);
            
            this.Controls.AddRange(new Control[] { tabReportes, statusStrip });
        }
        
        private void CrearPanelFiltros()
        {
            grpFiltros = new GroupBox
            {
                Text = "Filtros y Opciones",
                Location = new Point(10, 10),
                Size = new Size(970, 45),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Controles de filtrado
            var lblTipo = new Label { Text = "Tipo:", Location = new Point(10, 18), Size = new Size(40, 20), Font = new Font("Arial", 8) };
            cmbTipoReporte = new ComboBox
            {
                Location = new Point(50, 15),
                Size = new Size(120, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 8)
            };
            cmbTipoReporte.Items.AddRange(new[] { "Todos", "Solo Activos", "Solo Inactivos", "Recientes" });
            cmbTipoReporte.SelectedIndex = 0;
            
            var lblPeriodo = new Label { Text = "Período:", Location = new Point(180, 18), Size = new Size(50, 20), Font = new Font("Arial", 8) };
            cmbPeriodo = new ComboBox
            {
                Location = new Point(235, 15),
                Size = new Size(100, 23),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 8)
            };
            cmbPeriodo.Items.AddRange(new[] { "Hoy", "Esta Semana", "Este Mes", "Este Año", "Personalizado" });
            cmbPeriodo.SelectedIndex = 2; // Este Mes
            
            var lblDesde = new Label { Text = "Desde:", Location = new Point(345, 18), Size = new Size(40, 20), Font = new Font("Arial", 8) };
            dtpFechaInicio = new DateTimePicker
            {
                Location = new Point(390, 15),
                Size = new Size(100, 23),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Arial", 8),
                Value = DateTime.Today.AddMonths(-1)
            };
            
            var lblHasta = new Label { Text = "Hasta:", Location = new Point(500, 18), Size = new Size(40, 20), Font = new Font("Arial", 8) };
            dtpFechaFin = new DateTimePicker
            {
                Location = new Point(545, 15),
                Size = new Size(100, 23),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Arial", 8),
                Value = DateTime.Today
            };
            
            chkIncluirInactivos = new CheckBox
            {
                Text = "Incluir Inactivos",
                Location = new Point(655, 15),
                Size = new Size(100, 23),
                Font = new Font("Arial", 8)
            };
            
            btnActualizar = new Button
            {
                Text = "Actualizar",
                Location = new Point(765, 13),
                Size = new Size(80, 27),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 8, FontStyle.Bold)
            };
            
            grpFiltros.Controls.AddRange(new Control[]
            {
                lblTipo, cmbTipoReporte, lblPeriodo, cmbPeriodo,
                lblDesde, dtpFechaInicio, lblHasta, dtpFechaFin,
                chkIncluirInactivos, btnActualizar
            });
            
            this.Controls.Add(grpFiltros);
        }
        
        private void CrearTabPacientes()
        {
            rtbReportePacientes = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(640, 500),
                Font = new Font("Courier New", 9),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            
            // Panel lateral con opciones
            var pnlOpciones = new Panel
            {
                Location = new Point(660, 10),
                Size = new Size(290, 500),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };
            
            var lblOpciones = new Label
            {
                Text = "Opciones del Reporte",
                Location = new Point(10, 10),
                Size = new Size(200, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            rbResumen = new RadioButton
            {
                Text = "Reporte Resumen",
                Location = new Point(10, 40),
                Size = new Size(150, 23),
                Checked = true,
                Font = new Font("Arial", 9)
            };
            
            rbDetallado = new RadioButton
            {
                Text = "Reporte Detallado",
                Location = new Point(10, 70),
                Size = new Size(150, 23),
                Font = new Font("Arial", 9)
            };
            
            rbCompleto = new RadioButton
            {
                Text = "Reporte Completo",
                Location = new Point(10, 100),
                Size = new Size(150, 23),
                Font = new Font("Arial", 9)
            };
            
            chkDetalles = new CheckBox
            {
                Text = "Incluir detalles médicos",
                Location = new Point(10, 135),
                Size = new Size(180, 23),
                Font = new Font("Arial", 9)
            };
            
            var lblRegistros = new Label
            {
                Text = "Registros por página:",
                Location = new Point(10, 170),
                Size = new Size(130, 20),
                Font = new Font("Arial", 9)
            };
            
            numRegistrosPorPagina = new NumericUpDown
            {
                Location = new Point(150, 168),
                Size = new Size(60, 23),
                Minimum = 10,
                Maximum = 1000,
                Value = 50,
                Font = new Font("Arial", 9)
            };
            
            lblTotalPacientes = new Label
            {
                Text = "Total de pacientes: 0",
                Location = new Point(10, 210),
                Size = new Size(250, 40),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightYellow,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            pnlOpciones.Controls.AddRange(new Control[]
            {
                lblOpciones, rbResumen, rbDetallado, rbCompleto,
                chkDetalles, lblRegistros, numRegistrosPorPagina, lblTotalPacientes
            });
            
            tabPacientes.Controls.AddRange(new Control[] { rtbReportePacientes, pnlOpciones });
        }
        
        private void CrearTabMedicos()
        {
            rtbReporteMedicos = new RichTextBox
            {
                Location = new Point(10, 10),
                Size = new Size(640, 500),
                Font = new Font("Courier New", 9),
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            
            // Panel lateral similar al de pacientes
            var pnlOpcionesMedicos = new Panel
            {
                Location = new Point(660, 10),
                Size = new Size(290, 500),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightCyan
            };
            
            var lblOpcionesMedicos = new Label
            {
                Text = "Opciones del Reporte de Médicos",
                Location = new Point(10, 10),
                Size = new Size(250, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            var chkIncluirSalarios = new CheckBox
            {
                Text = "Incluir información salarial",
                Location = new Point(10, 40),
                Size = new Size(200, 23),
                Font = new Font("Arial", 9),
                Name = "chkIncluirSalarios"
            };
            
            var chkIncluirEspecialidades = new CheckBox
            {
                Text = "Incluir especialidades",
                Location = new Point(10, 70),
                Size = new Size(180, 23),
                Checked = true,
                Font = new Font("Arial", 9),
                Name = "chkIncluirEspecialidades"
            };
            
            var chkIncluirHorarios = new CheckBox
            {
                Text = "Incluir horarios",
                Location = new Point(10, 100),
                Size = new Size(150, 23),
                Font = new Font("Arial", 9),
                Name = "chkIncluirHorarios"
            };
            
            lblTotalMedicos = new Label
            {
                Text = "Total de médicos: 0",
                Location = new Point(10, 140),
                Size = new Size(250, 40),
                Font = new Font("Arial", 9, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGreen,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            pnlOpcionesMedicos.Controls.AddRange(new Control[]
            {
                lblOpcionesMedicos, chkIncluirSalarios, chkIncluirEspecialidades,
                chkIncluirHorarios, lblTotalMedicos
            });
            
            tabMedicos.Controls.AddRange(new Control[] { rtbReporteMedicos, pnlOpcionesMedicos });
        }
        
        private void CrearTabEstadisticas()
        {
            lvEstadisticas = new ListView
            {
                Location = new Point(10, 10),
                Size = new Size(700, 450),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Font = new Font("Arial", 9)
            };
            
            // Configurar columnas
            lvEstadisticas.Columns.Add("Categoría", 200);
            lvEstadisticas.Columns.Add("Descripción", 250);
            lvEstadisticas.Columns.Add("Cantidad", 100);
            lvEstadisticas.Columns.Add("Porcentaje", 100);
            
            // Panel de resumen estadístico
            var pnlResumen = new Panel
            {
                Location = new Point(720, 10),
                Size = new Size(230, 450),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.Lavender
            };
            
            var lblTituloResumen = new Label
            {
                Text = "Resumen Estadístico",
                Location = new Point(10, 10),
                Size = new Size(200, 25),
                Font = new Font("Arial", 11, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblResumen = new Label
            {
                Text = "Cargando estadísticas...",
                Location = new Point(10, 45),
                Size = new Size(210, 390),
                Font = new Font("Arial", 9),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.TopLeft
            };
            
            pnlResumen.Controls.AddRange(new Control[] { lblTituloResumen, lblResumen });
            
            // Barra de progreso
            pbProgreso = new ProgressBar
            {
                Location = new Point(10, 470),
                Size = new Size(700, 25),
                Style = ProgressBarStyle.Continuous
            };
            
            var lblProgreso = new Label
            {
                Text = "Progreso de cálculos:",
                Location = new Point(720, 470),
                Size = new Size(230, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Arial", 9)
            };
            
            tabEstadisticas.Controls.AddRange(new Control[] 
            { 
                lvEstadisticas, pnlResumen, pbProgreso, lblProgreso 
            });
        }
        
        private void CrearTabGraficos()
        {
            // PictureBox para mostrar gráficos (simulado)
            pbGrafico = new PictureBox
            {
                Location = new Point(10, 50),
                Size = new Size(700, 400),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            
            // Controles para seleccionar tipo de gráfico
            var lblTipoGrafico = new Label
            {
                Text = "Tipo de Gráfico:",
                Location = new Point(10, 15),
                Size = new Size(100, 20),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            cmbTipoGrafico = new ComboBox
            {
                Location = new Point(120, 12),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            cmbTipoGrafico.Items.AddRange(new[] 
            { 
                "Pacientes por Edad", "Médicos por Especialidad", "Citas por Período",
                "Distribución Tipo de Sangre", "Médicos por Experiencia" 
            });
            cmbTipoGrafico.SelectedIndex = 0;
            
            var btnGenerarGrafico = new Button
            {
                Text = "Generar Gráfico",
                Location = new Point(280, 10),
                Size = new Size(120, 30),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            btnGenerarGrafico.Click += (s, e) => GenerarGrafico();
            
            // Panel lateral con información del gráfico
            var pnlInfoGrafico = new Panel
            {
                Location = new Point(720, 50),
                Size = new Size(230, 400),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.MistyRose
            };
            
            var lblInfoGrafico = new Label
            {
                Text = "Información del Gráfico\n\nSeleccione un tipo de gráfico y haga clic en 'Generar Gráfico' para visualizar los datos.",
                Location = new Point(10, 10),
                Size = new Size(210, 380),
                Font = new Font("Arial", 9),
                TextAlign = ContentAlignment.TopLeft
            };
            
            pnlInfoGrafico.Controls.Add(lblInfoGrafico);
            
            tabGraficos.Controls.AddRange(new Control[]
            {
                lblTipoGrafico, cmbTipoGrafico, btnGenerarGrafico,
                pbGrafico, pnlInfoGrafico
            });
        }
        
        private void CrearPanelBotones()
        {
            // Panel inferior con botones
            var pnlBotones = new Panel
            {
                Location = new Point(10, 645),
                Size = new Size(970, 40),
                BackColor = Color.LightGray
            };
            
            btnGenerar = new Button
            {
                Text = "Generar Reporte",
                Size = new Size(120, 30),
                Location = new Point(10, 5),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnExportar = new Button
            {
                Text = "Exportar",
                Size = new Size(100, 30),
                Location = new Point(140, 5),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnImprimir = new Button
            {
                Text = "Imprimir",
                Size = new Size(100, 30),
                Location = new Point(250, 5),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            var btnCerrar = new Button
            {
                Text = "Cerrar",
                Size = new Size(100, 30),
                Location = new Point(860, 5),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            
            pnlBotones.Controls.AddRange(new Control[] { btnGenerar, btnExportar, btnImprimir, btnCerrar });
            this.Controls.Add(pnlBotones);
            this.CancelButton = btnCerrar;
        }
        
        private void ConfigurarLayout()
        {
            // Configuración adicional si es necesaria
        }
        
        private void ConfigurarFormulario()
        {
            // Configuración inicial
        }
        
        private void AsignarEventos()
        {
            // Eventos principales
            btnGenerar.Click += BtnGenerar_Click;
            btnExportar.Click += BtnExportar_Click;
            btnImprimir.Click += BtnImprimir_Click;
            btnActualizar.Click += BtnActualizar_Click;
            
            // Eventos de cambio
            cmbTipoReporte.SelectedIndexChanged += CmbTipoReporte_SelectedIndexChanged;
            cmbPeriodo.SelectedIndexChanged += CmbPeriodo_SelectedIndexChanged;
            cmbTipoGrafico.SelectedIndexChanged += CmbTipoGrafico_SelectedIndexChanged;
            
            // Eventos de controles específicos
            rbResumen.CheckedChanged += TipoReporte_CheckedChanged;
            rbDetallado.CheckedChanged += TipoReporte_CheckedChanged;
            rbCompleto.CheckedChanged += TipoReporte_CheckedChanged;
            
            // Eventos de filtros
            chkIncluirInactivos.CheckedChanged += (s, e) => AplicarFiltros();
            dtpFechaInicio.ValueChanged += (s, e) => AplicarFiltros();
            dtpFechaFin.ValueChanged += (s, e) => AplicarFiltros();
            
            // Eventos de checkboxes de opciones de reporte
            chkDetalles.CheckedChanged += (s, e) => {
                if (tabReportes.SelectedIndex == 0) GenerarReportePacientes();
            };
            
            // Buscar y asignar eventos a checkboxes de médicos
            var chkIncluirSalarios = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirSalarios") as CheckBox;
            var chkIncluirEspecialidades = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirEspecialidades") as CheckBox;
            var chkIncluirHorarios = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirHorarios") as CheckBox;
            
            if (chkIncluirSalarios != null)
                chkIncluirSalarios.CheckedChanged += (s, e) => {
                    if (tabReportes.SelectedIndex == 1) GenerarReporteMedicos();
                };
            if (chkIncluirEspecialidades != null)
                chkIncluirEspecialidades.CheckedChanged += (s, e) => {
                    if (tabReportes.SelectedIndex == 1) GenerarReporteMedicos();
                };
            if (chkIncluirHorarios != null)
                chkIncluirHorarios.CheckedChanged += (s, e) => {
                    if (tabReportes.SelectedIndex == 1) GenerarReporteMedicos();
                };
            
            // Evento del TabControl
            tabReportes.SelectedIndexChanged += TabReportes_SelectedIndexChanged;
        }
        
        private void CargarDatos()
        {
            try
            {
                ActualizarEstadisticas();
                GenerarReportePacientes();
                GenerarReporteMedicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        // Event handlers
        private void BtnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                // Control de sentencia - generar según tab seleccionado
                switch (tabReportes.SelectedIndex)
                {
                    case 0: // Pacientes
                        GenerarReportePacientes();
                        break;
                    case 1: // Médicos
                        GenerarReporteMedicos();
                        break;
                    case 2: // Estadísticas
                        GenerarEstadisticas();
                        break;
                    case 3: // Gráficos
                        GenerarGrafico();
                        break;
                }
                
                MessageBox.Show("Reporte generado exitosamente.",
                              "Éxito",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnExportar_Click(object sender, EventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "Archivo de texto (*.txt)|*.txt|Archivo CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*",
                DefaultExt = "txt",
                FileName = $"Reporte_{DateTime.Now:yyyyMMdd_HHmm}"
            };
            
            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var contenido = ObtenerContenidoReporteActual();
                    System.IO.File.WriteAllText(saveDialog.FileName, contenido);
                    
                    MessageBox.Show($"Reporte exportado a: {saveDialog.FileName}",
                                  "Exportación exitosa",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al exportar: {ex.Message}",
                                  "Error de exportación",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnImprimir_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Funcionalidad de impresión próximamente.",
                          "En desarrollo",
                          MessageBoxButtons.OK,
                          MessageBoxIcon.Information);
        }
        
        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                // Cambiar cursor y mostrar estado
                this.Cursor = Cursors.WaitCursor;
                if (statusLabel != null)
                {
                    statusLabel.Text = "Actualizando todos los datos...";
                }
                
                // Mostrar mensaje en las áreas de contenido
                rtbReportePacientes.Text = "Actualizando datos de pacientes...";
                rtbReporteMedicos.Text = "Actualizando datos de médicos...";
                if (lblResumen != null)
                {
                    lblResumen.Text = "Recargando estadísticas...";
                }
                
                Application.DoEvents();
                
                // Recargar todos los repositorios (simular refresh desde base de datos)
                repositorioPacientes = new RepositorioPaciente();
                repositorioMedicos = new RepositorioMedico();
                repositorioCitas = new RepositorioCitas();
                
                // Regenerar todos los reportes y estadísticas
                GenerarReportePacientes();
                GenerarReporteMedicos();
                GenerarEstadisticas();
                
                // Si estamos en la pestaña de gráficos, regenerar el gráfico actual
                if (tabReportes.SelectedIndex == 3 && cmbTipoGrafico.SelectedIndex >= 0)
                {
                    GenerarGrafico();
                }
                
                // Restaurar estado
                if (statusLabel != null)
                {
                    statusLabel.Text = $"Datos actualizados exitosamente - {DateTime.Now:HH:mm:ss}";
                }
                
                MessageBox.Show("Todos los datos han sido actualizados exitosamente.\n\n" +
                              $"- Reportes de pacientes y médicos regenerados\n" +
                              $"- Estadísticas recalculadas\n" +
                              $"- Gráficos actualizados con datos recientes",
                              "Actualización Completa",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar datos: {ex.Message}\n\nDetalles: {ex.StackTrace}",
                              "Error de Actualización",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        
        private void CmbTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Actualizar reporte según tipo seleccionado
            AplicarFiltros();
        }
        
        private void CmbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var periodo = cmbPeriodo.Text;
            
            // Control de sentencia - ajustar fechas según período
            switch (periodo)
            {
                case "Hoy":
                    dtpFechaInicio.Value = DateTime.Today;
                    dtpFechaFin.Value = DateTime.Today;
                    break;
                case "Esta Semana":
                    dtpFechaInicio.Value = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
                    dtpFechaFin.Value = DateTime.Today;
                    break;
                case "Este Mes":
                    dtpFechaInicio.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                    dtpFechaFin.Value = DateTime.Today;
                    break;
                case "Este Año":
                    dtpFechaInicio.Value = new DateTime(DateTime.Today.Year, 1, 1);
                    dtpFechaFin.Value = DateTime.Today;
                    break;
            }
            
            // Aplicar filtros después de cambiar las fechas
            AplicarFiltros();
        }
        
        private void CmbTipoGrafico_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Actualizar información del gráfico seleccionado
            ActualizarInfoGrafico();
        }
        
        private void TipoReporte_CheckedChanged(object sender, EventArgs e)
        {
            if (((RadioButton)sender).Checked)
            {
                AplicarFiltros(); // Aplicar filtros en lugar de solo generar pacientes
            }
        }
        
        private void TabReportes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Actualizar contenido según tab seleccionado
            switch (tabReportes.SelectedIndex)
            {
                case 2: // Estadísticas
                    GenerarEstadisticas();
                    break;
            }
        }
        
        // Métodos de filtros
        private void AplicarFiltros()
        {
            try
            {
                // Mostrar indicador de que se están aplicando filtros
                this.Cursor = Cursors.WaitCursor;
                
                // Actualizar el texto de estado para mostrar que los filtros se están aplicando
                if (statusLabel != null)
                {
                    statusLabel.Text = "Aplicando filtros...";
                }
                
                Application.DoEvents();
                
                switch (tabReportes.SelectedIndex)
                {
                    case 0: // Pacientes
                        GenerarReportePacientes();
                        break;
                    case 1: // Médicos
                        GenerarReporteMedicos();
                        break;
                    case 2: // Estadísticas
                        GenerarEstadisticas();
                        break;
                }
                
                // Restaurar estado
                if (statusLabel != null)
                {
                    statusLabel.Text = $"Filtros aplicados - {DateTime.Now:HH:mm:ss}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al aplicar filtros: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        
        private List<Paciente> ObtenerPacientesFiltrados()
        {
            var pacientes = repositorioPacientes.ObtenerTodos();
            
            // Aplicar filtro de tipo
            switch (cmbTipoReporte.SelectedIndex)
            {
                case 1: // Solo Activos
                    pacientes = pacientes.Where(p => p.EstaActivo).ToList();
                    break;
                case 2: // Solo Inactivos
                    pacientes = pacientes.Where(p => !p.EstaActivo).ToList();
                    break;
                case 3: // Recientes (últimos 30 días)
                    var fechaLimite = DateTime.Now.AddDays(-30);
                    pacientes = pacientes.Where(p => p.FechaRegistro >= fechaLimite).ToList();
                    break;
            }
            
            // Aplicar filtro de fecha
            if (cmbPeriodo.SelectedIndex != 4) // No "Personalizado"
            {
                pacientes = pacientes.Where(p => p.FechaRegistro >= dtpFechaInicio.Value.Date && 
                                                p.FechaRegistro <= dtpFechaFin.Value.Date.AddDays(1)).ToList();
            }
            
            // Aplicar filtro de incluir inactivos
            if (!chkIncluirInactivos.Checked)
            {
                pacientes = pacientes.Where(p => p.EstaActivo).ToList();
            }
            
            return pacientes;
        }
        
        private List<Medico> ObtenerMedicosFiltrados()
        {
            var medicos = repositorioMedicos.ObtenerTodos();
            
            // Aplicar filtro de tipo
            switch (cmbTipoReporte.SelectedIndex)
            {
                case 1: // Solo Activos
                    medicos = medicos.Where(m => m.EstaDisponible).ToList();
                    break;
                case 2: // Solo Inactivos
                    medicos = medicos.Where(m => !m.EstaDisponible).ToList();
                    break;
                case 3: // Recientes
                    var fechaLimite = DateTime.Now.AddDays(-30);
                    medicos = medicos.Where(m => m.FechaIngreso >= fechaLimite).ToList();
                    break;
            }
            
            // Aplicar filtro de fecha
            if (cmbPeriodo.SelectedIndex != 4)
            {
                medicos = medicos.Where(m => m.FechaIngreso >= dtpFechaInicio.Value.Date && 
                                            m.FechaIngreso <= dtpFechaFin.Value.Date.AddDays(1)).ToList();
            }
            
            // Aplicar filtro de incluir inactivos
            if (!chkIncluirInactivos.Checked)
            {
                medicos = medicos.Where(m => m.EstaDisponible).ToList();
            }
            
            return medicos;
        }
        
        // Métodos de generación de reportes
        private void GenerarReportePacientes()
        {
            var pacientes = ObtenerPacientesFiltrados();
            var fechaHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            var tipoReporte = rbResumen.Checked ? "RESUMEN" : 
                             rbDetallado.Checked ? "DETALLADO" : "COMPLETO";
            
            var contenido = $"=== REPORTE DE PACIENTES - {tipoReporte} ===\n";
            contenido += $"Generado: {fechaHora}\n";
            contenido += $"Período: {dtpFechaInicio.Value:dd/MM/yyyy} - {dtpFechaFin.Value:dd/MM/yyyy}\n";
            contenido += $"Filtro: {cmbTipoReporte.Text}\n";
            contenido += new string('=', 60) + "\n\n";
            
            if (rbResumen.Checked)
            {
                contenido += GenerarResumenPacientes(pacientes);
            }
            else if (rbDetallado.Checked)
            {
                contenido += GenerarDetallePacientes(pacientes);
            }
            else
            {
                contenido += GenerarReporteCompletoPacientes(pacientes);
            }
            
            rtbReportePacientes.Text = contenido;
            lblTotalPacientes.Text = $"Total de pacientes: {pacientes.Count}";
        }
        
        private string GenerarResumenPacientes(List<Paciente> pacientes)
        {
            var resumen = "RESUMEN DE PACIENTES:\n\n";
            resumen += $"Total de pacientes: {pacientes.Count}\n";
            resumen += $"Pacientes activos: {pacientes.Count(p => p.EstaActivo)}\n";
            resumen += $"Pacientes inactivos: {pacientes.Count(p => !p.EstaActivo)}\n\n";
            
            // Distribución por tipo de sangre
            var tiposSangre = pacientes.GroupBy(p => p.TipoSangre)
                                     .Select(g => new { Tipo = g.Key, Cantidad = g.Count() })
                                     .OrderByDescending(x => x.Cantidad);
            
            resumen += "Distribución por Tipo de Sangre:\n";
            foreach (var tipo in tiposSangre)
            {
                resumen += $"  {tipo.Tipo}: {tipo.Cantidad} pacientes\n";
            }
            
            return resumen;
        }
        
        private string GenerarDetallePacientes(List<Paciente> pacientes)
        {
            var detalle = "DETALLE DE PACIENTES:\n\n";
            
            foreach (var paciente in pacientes.Take((int)numRegistrosPorPagina.Value))
            {
                detalle += $"ID: {paciente.Id} - {paciente.ObtenerNombreCompleto()}\n";
                detalle += $"  Cédula: {paciente.Cedula}\n";
                detalle += $"  Teléfono: {paciente.Telefono}\n";
                detalle += $"  Tipo Sangre: {paciente.TipoSangre}\n";
                detalle += $"  Estado: {(paciente.EstaActivo ? "Activo" : "Inactivo")}\n";
                detalle += $"  Fecha Registro: {paciente.FechaRegistro:dd/MM/yyyy}\n";
                detalle += new string('-', 50) + "\n\n";
            }
            
            return detalle;
        }
        
        private string GenerarReporteCompletoPacientes(List<Paciente> pacientes)
        {
            var completo = GenerarResumenPacientes(pacientes) + "\n\n";
            completo += GenerarDetallePacientes(pacientes);
            
            if (chkDetalles.Checked)
            {
                completo += "\n\nINFORMACIÓN MÉDICA ADICIONAL:\n";
                foreach (var paciente in pacientes.Take((int)numRegistrosPorPagina.Value))
                {
                    completo += $"{paciente.ObtenerNombreCompleto()}:\n";
                    completo += $"  Contacto Emergencia: {paciente.ContactoEmergencia}\n";
                    completo += $"  Teléfono Emergencia: {paciente.TelefonoEmergencia}\n";
                    if (paciente.Alergias?.Any() == true)
                    {
                        completo += $"  Alergias: {string.Join(", ", paciente.Alergias)}\n";
                    }
                    completo += "\n";
                }
            }
            
            return completo;
        }
        
        private void GenerarReporteMedicos()
        {
            var medicos = ObtenerMedicosFiltrados();
            var fechaHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            
            // Obtener estado de los checkboxes
            var chkIncluirSalarios = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirSalarios") as CheckBox;
            var chkIncluirEspecialidades = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirEspecialidades") as CheckBox;
            var chkIncluirHorarios = tabMedicos.Controls.OfType<Panel>().FirstOrDefault()
                ?.Controls.Cast<Control>().FirstOrDefault(c => c.Name == "chkIncluirHorarios") as CheckBox;
            
            var incluirSalarios = chkIncluirSalarios?.Checked ?? false;
            var incluirEspecialidades = chkIncluirEspecialidades?.Checked ?? true;
            var incluirHorarios = chkIncluirHorarios?.Checked ?? false;
            
            var contenido = $"=== REPORTE DE MÉDICOS ===\n";
            contenido += $"Generado: {fechaHora}\n";
            contenido += $"Período: {dtpFechaInicio.Value:dd/MM/yyyy} - {dtpFechaFin.Value:dd/MM/yyyy}\n";
            contenido += $"Filtro: {cmbTipoReporte.Text}\n";
            contenido += $"Opciones: ";
            if (incluirSalarios) contenido += "[Salarios] ";
            if (incluirEspecialidades) contenido += "[Especialidades] ";
            if (incluirHorarios) contenido += "[Horarios] ";
            contenido += "\n";
            contenido += new string('=', 60) + "\n\n";
            
            contenido += $"Total de médicos: {medicos.Count}\n";
            contenido += $"Médicos disponibles: {medicos.Count(m => m.EstaDisponible)}\n";
            contenido += $"Médicos no disponibles: {medicos.Count(m => !m.EstaDisponible)}\n\n";
            
            // Distribución por especialidad (solo si está marcado)
            if (incluirEspecialidades)
            {
                var especialidades = medicos.GroupBy(m => m.EspecialidadPrincipal?.Nombre ?? "Sin especialidad")
                                           .Select(g => new { Especialidad = g.Key, Cantidad = g.Count() })
                                           .OrderByDescending(x => x.Cantidad);
                
                contenido += "Distribución por Especialidad:\n";
                foreach (var esp in especialidades)
                {
                    contenido += $"  {esp.Especialidad}: {esp.Cantidad} médicos\n";
                }
                contenido += "\n";
            }
            
            // Información salarial (solo si está marcado)
            if (incluirSalarios)
            {
                var medicosConSalario = medicos.Where(m => m.SalarioBase > 0).ToList();
                if (medicosConSalario.Any())
                {
                    var salarioPromedio = medicosConSalario.Average(m => m.SalarioBase);
                    var salarioMax = medicosConSalario.Max(m => m.SalarioBase);
                    var salarioMin = medicosConSalario.Min(m => m.SalarioBase);
                    
                    contenido += "Información Salarial:\n";
                    contenido += $"  Salario promedio: ${salarioPromedio:N2}\n";
                    contenido += $"  Salario máximo: ${salarioMax:N2}\n";
                    contenido += $"  Salario mínimo: ${salarioMin:N2}\n";
                    contenido += $"  Médicos con salario definido: {medicosConSalario.Count} de {medicos.Count}\n\n";
                }
                else
                {
                    contenido += "Información Salarial: No hay datos salariales disponibles\n\n";
                }
            }
            
            contenido += "\nDETALLE DE MÉDICOS:\n\n";
            
            foreach (var medico in medicos.Take((int)numRegistrosPorPagina.Value))
            {
                contenido += $"ID: {medico.Id} - Dr. {medico.ObtenerNombreCompleto()}\n";
                
                if (incluirEspecialidades)
                {
                    contenido += $"  Especialidad: {medico.EspecialidadPrincipal?.Nombre ?? "Sin especialidad"}\n";
                }
                
                contenido += $"  Consultorio: {medico.Consultorio}\n";
                contenido += $"  Experiencia: {medico.CalcularAnosExperiencia()} años\n";
                contenido += $"  Estado: {(medico.EstaDisponible ? "Disponible" : "No disponible")}\n";
                contenido += $"  Fecha Ingreso: {medico.FechaIngreso:dd/MM/yyyy}\n";
                
                if (incluirSalarios)
                {
                    contenido += $"  Salario Base: ${medico.SalarioBase:N2}\n";
                    contenido += $"  Salario Total: ${medico.CalcularSalarioTotal():N2}\n";
                }
                
                if (incluirHorarios)
                {
                    contenido += $"  Horario de Atención: {medico.HorarioAtencion ?? "No definido"}\n";
                    contenido += $"  Consultorio: {medico.Consultorio ?? "No asignado"}\n";
                }
                
                contenido += new string('-', 50) + "\n\n";
            }
            
            rtbReporteMedicos.Text = contenido;
            lblTotalMedicos.Text = $"Total de médicos: {medicos.Count}";
        }
        
        private void GenerarEstadisticas()
        {
            lvEstadisticas.Items.Clear();
            pbProgreso.Value = 0;
            
            var pacientes = ObtenerPacientesFiltrados();
            var medicos = ObtenerMedicosFiltrados();
            var citas = repositorioCitas.ObtenerPorRangoFechas(dtpFechaInicio.Value, dtpFechaFin.Value);
            
            var estadisticas = new[]
            {
                new { Categoria = "Pacientes", Descripcion = "Total de pacientes", Cantidad = pacientes.Count },
                new { Categoria = "Pacientes", Descripcion = "Pacientes activos", Cantidad = pacientes.Count(p => p.EstaActivo) },
                new { Categoria = "Pacientes", Descripcion = "Pacientes inactivos", Cantidad = pacientes.Count(p => !p.EstaActivo) },
                new { Categoria = "Médicos", Descripcion = "Total de médicos", Cantidad = medicos.Count },
                new { Categoria = "Médicos", Descripcion = "Médicos disponibles", Cantidad = medicos.Count(m => m.EstaDisponible) },
                new { Categoria = "Médicos", Descripcion = "Médicos no disponibles", Cantidad = medicos.Count(m => !m.EstaDisponible) },
                new { Categoria = "Citas", Descripcion = "Total de citas", Cantidad = citas.Count },
                new { Categoria = "Citas", Descripcion = "Citas programadas", Cantidad = citas.Count(c => c.Estado.ToString() == "Programada") },
                new { Categoria = "Citas", Descripcion = "Citas confirmadas", Cantidad = citas.Count(c => c.Estado.ToString() == "Confirmada") },
                new { Categoria = "Citas", Descripcion = "Citas completadas", Cantidad = citas.Count(c => c.Estado.ToString() == "Completada") },
                new { Categoria = "Citas", Descripcion = "Citas canceladas", Cantidad = citas.Count(c => c.Estado.ToString() == "Cancelada") }
            };
            
            var totalEstadisticas = estadisticas.Length;
            var totalRegistros = estadisticas.Sum(e => e.Cantidad);
            
            // Control de sentencia - procesar cada estadística
            for (int i = 0; i < estadisticas.Length; i++)
            {
                var stat = estadisticas[i];
                var porcentaje = totalRegistros > 0 ? (double)stat.Cantidad / totalRegistros * 100 : 0;
                
                var item = new ListViewItem(stat.Categoria);
                item.SubItems.Add(stat.Descripcion);
                item.SubItems.Add(stat.Cantidad.ToString());
                item.SubItems.Add($"{porcentaje:F1}%");
                
                lvEstadisticas.Items.Add(item);
                
                pbProgreso.Value = (int)((double)(i + 1) / totalEstadisticas * 100);
                Application.DoEvents();
                System.Threading.Thread.Sleep(50); // Reducir tiempo de simulación
            }
            
            ActualizarResumenEstadistico();
        }
        
        private void ActualizarResumenEstadistico()
        {
            var totalPacientes = repositorioPacientes.Contar();
            var pacientesActivos = repositorioPacientes.ContarPacientesActivos();
            var totalMedicos = repositorioMedicos.Contar();
            var medicosDisponibles = repositorioMedicos.ContarMedicosDisponibles();
            
            var resumen = $"RESUMEN GENERAL\n";
            resumen += new string('-', 20) + "\n\n";
            resumen += $"Pacientes:\n";
            resumen += $"• Total: {totalPacientes}\n";
            resumen += $"• Activos: {pacientesActivos}\n";
            resumen += $"• Inactivos: {totalPacientes - pacientesActivos}\n\n";
            resumen += $"Médicos:\n";
            resumen += $"• Total: {totalMedicos}\n";
            resumen += $"• Disponibles: {medicosDisponibles}\n";
            resumen += $"• No disponibles: {totalMedicos - medicosDisponibles}\n\n";
            
            if (totalPacientes > 0 && totalMedicos > 0)
            {
                var ratio = (double)totalPacientes / totalMedicos;
                resumen += $"Ratio Pacientes/Médicos: {ratio:F1}:1\n";
            }
            
            lblResumen.Text = resumen;
        }
        
        private void GenerarGrafico()
        {
            try
            {
                var tipoGrafico = cmbTipoGrafico.SelectedIndex;
                var bitmap = new Bitmap(700, 400);
                
                using (var g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.White);
                    g.DrawRectangle(Pens.Black, 0, 0, 699, 399);
                    
                    var font = new Font("Arial", 12, FontStyle.Bold);
                    var titleBrush = new SolidBrush(Color.DarkBlue);
                    
                    g.DrawString($"Gráfico: {cmbTipoGrafico.Text}", font, titleBrush, 200, 20);
                    g.DrawString($"Período: {dtpFechaInicio.Value:dd/MM/yyyy} - {dtpFechaFin.Value:dd/MM/yyyy}", 
                               new Font("Arial", 8), Brushes.Gray, 200, 40);
                    g.DrawString($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}", 
                               new Font("Arial", 8), Brushes.Gray, 10, 380);
                    
                    // Generar gráfico según tipo seleccionado
                    switch (tipoGrafico)
                    {
                        case 0: // Pacientes por Edad
                            GenerarGraficoPacientesPorEdad(g);
                            break;
                        case 1: // Médicos por Especialidad
                            GenerarGraficoMedicosPorEspecialidad(g);
                            break;
                    case 2: // Citas por Período  
                        GenerarGraficoCitasPorMes(g);
                            break;
                        case 3: // Distribución Tipo Sangre
                            GenerarGraficoTipoSangre(g);
                            break;
                        case 4: // Médicos por Experiencia
                            GenerarGraficoMedicosPorExperiencia(g);
                            break;
                        default:
                            g.DrawString("Seleccione un tipo de gráfico válido", 
                                       new Font("Arial", 14), Brushes.Red, 200, 180);
                            break;
                    }
                }
                
                pbGrafico.Image?.Dispose(); // Liberar imagen anterior
                pbGrafico.Image = bitmap;
                
                ActualizarInfoGrafico();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfico: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void ActualizarInfoGrafico()
        {
            var infoPanel = tabGraficos.Controls.OfType<Panel>().FirstOrDefault(p => p.BackColor == Color.MistyRose);
            var lblInfo = infoPanel?.Controls.OfType<Label>().FirstOrDefault();
            
            if (lblInfo != null)
            {
                var tipoGrafico = cmbTipoGrafico.SelectedIndex;
                var info = "Información del Gráfico\n\n";
                
                switch (tipoGrafico)
                {
                    case 0:
                        info += "Pacientes por Edad:\nMuestra la distribución de pacientes agrupados por rangos de edad.";
                        break;
                    case 1:
                        info += "Médicos por Especialidad:\nDistribuye los médicos según su especialidad principal.";
                        break;
                    case 2:
                        info += "Citas por Período:\nMuestra la cantidad de citas programadas por mes o semana según el período seleccionado.";
                        break;
                    case 3:
                        info += "Distribución Tipo de Sangre:\nPorcentaje de pacientes por tipo de sangre.";
                        break;
                    case 4:
                        info += "Médicos por Experiencia:\nAgrupa médicos según años de experiencia.";
                        break;
                    default:
                        info += "Seleccione un tipo de gráfico para ver información detallada.";
                        break;
                }
                
                lblInfo.Text = info;
            }
        }
        
        private void GenerarGraficoPacientesPorEdad(Graphics g)
        {
            try
            {
                var pacientes = ObtenerPacientesFiltrados();
                
                if (!pacientes.Any())
                {
                    g.DrawString("No hay pacientes para mostrar en el período seleccionado", 
                               new Font("Arial", 12), Brushes.Red, 200, 200);
                    return;
                }
                
                var gruposEdad = pacientes.GroupBy(p => 
                {
                    var edad = p.CalcularEdad();
                    
                    if (edad < 18) return "0-17 años";
                    if (edad < 30) return "18-29 años";
                    if (edad < 45) return "30-44 años";
                    if (edad < 60) return "45-59 años";
                    return "60+ años";
                })
                .Where(g => g.Any()) // Solo grupos con pacientes
                .Select(g => new { Grupo = g.Key, Cantidad = g.Count() })
                .OrderBy(x => x.Grupo)
                .ToList();
                
                if (gruposEdad.Any())
                {
                    DibujarGraficoBarras(g, gruposEdad.Select(x => x.Grupo).ToArray(), 
                                       gruposEdad.Select(x => x.Cantidad).ToArray(), "Pacientes por Edad");
                    
                    // Añadir información adicional
                    g.DrawString($"Total de pacientes: {pacientes.Count}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                }
                else
                {
                    g.DrawString("No hay suficientes datos para agrupar por edad", 
                               new Font("Arial", 12), Brushes.Orange, 200, 200);
                }
            }
            catch (Exception ex)
            {
                g.DrawString($"Error al generar gráfico: {ex.Message}", 
                           new Font("Arial", 10), Brushes.Red, 50, 200);
            }
        }
        
        private void GenerarGraficoMedicosPorEspecialidad(Graphics g)
        {
            try
            {
                var medicos = ObtenerMedicosFiltrados();
                
                if (!medicos.Any())
                {
                    g.DrawString("No hay médicos para mostrar en el período seleccionado", 
                               new Font("Arial", 12), Brushes.Red, 150, 200);
                    return;
                }
                
                var especialidades = medicos.GroupBy(m => 
                    {
                        var esp = m.EspecialidadPrincipal?.Nombre;
                        return string.IsNullOrEmpty(esp) ? "Sin Especialidad" : esp;
                    })
                    .Select(gr => new { Especialidad = gr.Key, Cantidad = gr.Count() })
                    .OrderByDescending(x => x.Cantidad)
                    .Take(10) // Mostrar las 10 especialidades más comunes
                    .ToList();
                
                if (especialidades.Any())
                {
                    DibujarGraficoBarras(g, especialidades.Select(x => x.Especialidad).ToArray(), 
                                       especialidades.Select(x => x.Cantidad).ToArray(), "Médicos por Especialidad");
                    
                    // Añadir información adicional
                    g.DrawString($"Total de médicos: {medicos.Count}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                    g.DrawString($"Especialidades distintas: {especialidades.Count}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 75);
                }
                else
                {
                    g.DrawString("No hay datos de especialidades disponibles", 
                               new Font("Arial", 12), Brushes.Orange, 200, 200);
                }
            }
            catch (Exception ex)
            {
                g.DrawString($"Error al generar gráfico: {ex.Message}", 
                           new Font("Arial", 10), Brushes.Red, 50, 200);
            }
        }
        
        private void GenerarGraficoCitasPorMes(Graphics g)
        {
            try
            {
                var citas = repositorioCitas.ObtenerPorRangoFechas(dtpFechaInicio.Value, dtpFechaFin.Value);
                
                if (!citas.Any())
                {
                    g.DrawString($"No hay citas en el período: {dtpFechaInicio.Value:dd/MM/yyyy} - {dtpFechaFin.Value:dd/MM/yyyy}", 
                               new Font("Arial", 12), Brushes.Red, 150, 180);
                    g.DrawString("Intente ampliar el rango de fechas o verificar que existan citas registradas", 
                               new Font("Arial", 10), Brushes.Orange, 100, 210);
                    return;
                }
                
                // Si el rango es muy amplio, agrupar por mes, si no, por día
                var diasDiferencia = (dtpFechaFin.Value - dtpFechaInicio.Value).TotalDays;
                
                if (diasDiferencia > 60) // Más de 2 meses, agrupar por mes
                {
                    var citasPorMes = citas.GroupBy(c => new { c.FechaHora.Year, c.FechaHora.Month })
                                          .Select(gr => new 
                                          { 
                                              Periodo = $"{gr.Key.Month:00}/{gr.Key.Year}", 
                                              Cantidad = gr.Count(),
                                              Fecha = new DateTime(gr.Key.Year, gr.Key.Month, 1)
                                          })
                                          .OrderBy(x => x.Fecha)
                                          .ToList();
                    
                    if (citasPorMes.Any())
                    {
                        DibujarGraficoLineas(g, citasPorMes.Select(x => x.Periodo).ToArray(), 
                                           citasPorMes.Select(x => x.Cantidad).ToArray(), "Citas por Mes");
                        
                        g.DrawString($"Total de citas: {citas.Count}", 
                                   new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                        g.DrawString($"Promedio por mes: {citas.Count / Math.Max(citasPorMes.Count, 1):F1}", 
                                   new Font("Arial", 9), Brushes.DarkBlue, 10, 75);
                    }
                }
                else // Menos de 2 meses, agrupar por semana
                {
                    var citasPorSemana = citas.GroupBy(c => 
                    {
                        var startOfWeek = c.FechaHora.Date.AddDays(-(int)c.FechaHora.DayOfWeek);
                        return startOfWeek;
                    })
                    .Select(gr => new 
                    { 
                        Periodo = $"{gr.Key:dd/MM}", 
                        Cantidad = gr.Count(),
                        Fecha = gr.Key
                    })
                    .OrderBy(x => x.Fecha)
                    .ToList();
                    
                    if (citasPorSemana.Any())
                    {
                        DibujarGraficoLineas(g, citasPorSemana.Select(x => x.Periodo).ToArray(), 
                                           citasPorSemana.Select(x => x.Cantidad).ToArray(), "Citas por Semana");
                        
                        g.DrawString($"Total de citas: {citas.Count}", 
                                   new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                        g.DrawString($"Promedio por semana: {citas.Count / Math.Max(citasPorSemana.Count, 1):F1}", 
                                   new Font("Arial", 9), Brushes.DarkBlue, 10, 75);
                    }
                }
            }
            catch (Exception ex)
            {
                g.DrawString($"Error al generar gráfico de citas: {ex.Message}", 
                           new Font("Arial", 10), Brushes.Red, 50, 200);
            }
        }
        
        private void GenerarGraficoTipoSangre(Graphics g)
        {
            try
            {
                var pacientes = ObtenerPacientesFiltrados();
                
                if (!pacientes.Any())
                {
                    g.DrawString("No hay pacientes para mostrar en el período seleccionado", 
                               new Font("Arial", 12), Brushes.Red, 150, 200);
                    return;
                }
                
                var tiposSangre = pacientes
                    .Where(p => !string.IsNullOrEmpty(p.TipoSangre))
                    .GroupBy(p => p.TipoSangre)
                    .Select(gr => new { Tipo = gr.Key, Cantidad = gr.Count() })
                    .OrderByDescending(x => x.Cantidad)
                    .ToList();
                
                if (tiposSangre.Any())
                {
                    DibujarGraficoCircular(g, tiposSangre.Select(x => x.Tipo).ToArray(), 
                                         tiposSangre.Select(x => x.Cantidad).ToArray(), "Distribución de Tipos de Sangre");
                    
                    // Añadir información adicional
                    g.DrawString($"Total de pacientes: {pacientes.Count}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                    g.DrawString($"Con tipo de sangre definido: {tiposSangre.Sum(t => t.Cantidad)}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 75);
                    
                    var sinTipo = pacientes.Count - tiposSangre.Sum(t => t.Cantidad);
                    if (sinTipo > 0)
                    {
                        g.DrawString($"Sin tipo de sangre definido: {sinTipo}", 
                                   new Font("Arial", 9), Brushes.Orange, 10, 90);
                    }
                }
                else
                {
                    g.DrawString("No hay datos de tipos de sangre disponibles", 
                               new Font("Arial", 12), Brushes.Orange, 200, 200);
                }
            }
            catch (Exception ex)
            {
                g.DrawString($"Error al generar gráfico: {ex.Message}", 
                           new Font("Arial", 10), Brushes.Red, 50, 200);
            }
        }
        
        private void GenerarGraficoMedicosPorExperiencia(Graphics g)
        {
            try
            {
                var medicos = ObtenerMedicosFiltrados();
                
                if (!medicos.Any())
                {
                    g.DrawString("No hay médicos para mostrar en el período seleccionado", 
                               new Font("Arial", 12), Brushes.Red, 150, 200);
                    return;
                }
                
                var experiencias = medicos
                    .Select(m => new { Medico = m, Anos = m.CalcularAnosExperiencia() })
                    .GroupBy(x => 
                    {
                        var exp = x.Anos;
                        if (exp < 1) return "Menos de 1 año";
                        if (exp < 3) return "1-2 años";
                        if (exp < 6) return "3-5 años";
                        if (exp < 10) return "6-9 años";
                        if (exp < 15) return "10-14 años";
                        if (exp < 20) return "15-19 años";
                        return "20+ años";
                    })
                    .Select(gr => new { Experiencia = gr.Key, Cantidad = gr.Count() })
                    .OrderBy(x => 
                    {
                        // Ordenar correctamente los rangos
                        switch (x.Experiencia)
                        {
                            case "Menos de 1 año": return 1;
                            case "1-2 años": return 2;
                            case "3-5 años": return 3;
                            case "6-9 años": return 4;
                            case "10-14 años": return 5;
                            case "15-19 años": return 6;
                            case "20+ años": return 7;
                            default: return 0;
                        }
                    })
                    .ToList();
                
                if (experiencias.Any())
                {
                    DibujarGraficoBarras(g, experiencias.Select(x => x.Experiencia).ToArray(), 
                                       experiencias.Select(x => x.Cantidad).ToArray(), "Médicos por Experiencia");
                    
                    // Añadir información adicional
                    var promedioExperiencia = medicos.Average(m => m.CalcularAnosExperiencia());
                    var maxExperiencia = medicos.Max(m => m.CalcularAnosExperiencia());
                    var minExperiencia = medicos.Min(m => m.CalcularAnosExperiencia());
                    
                    g.DrawString($"Total de médicos: {medicos.Count}", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 60);
                    g.DrawString($"Experiencia promedio: {promedioExperiencia:F1} años", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 75);
                    g.DrawString($"Rango: {minExperiencia} - {maxExperiencia} años", 
                               new Font("Arial", 9), Brushes.DarkBlue, 10, 90);
                }
                else
                {
                    g.DrawString("No hay datos de experiencia disponibles", 
                               new Font("Arial", 12), Brushes.Orange, 200, 200);
                }
            }
            catch (Exception ex)
            {
                g.DrawString($"Error al generar gráfico de experiencia: {ex.Message}", 
                           new Font("Arial", 10), Brushes.Red, 50, 200);
            }
        }
        
        private void DibujarGraficoBarras(Graphics g, string[] etiquetas, int[] valores, string titulo)
        {
            if (etiquetas.Length == 0 || valores.Length == 0)
            {
                g.DrawString("No hay datos para mostrar", new Font("Arial", 12), Brushes.Red, 250, 200);
                return;
            }
            
            var maxValor = valores.Max();
            var anchoTotal = 600;
            var altoTotal = 250;
            var margenX = 50;
            var margenY = 80;
            var anchoBarra = anchoTotal / etiquetas.Length - 10;
            
            var colores = new Brush[] 
            { 
                Brushes.LightBlue, Brushes.LightGreen, Brushes.LightCoral, 
                Brushes.LightYellow, Brushes.LightPink, Brushes.LightGray,
                Brushes.LightSalmon, Brushes.LightSeaGreen 
            };
            
            for (int i = 0; i < etiquetas.Length && i < valores.Length; i++)
            {
                var x = margenX + i * (anchoTotal / etiquetas.Length);
                var altura = maxValor > 0 ? (int)((double)valores[i] / maxValor * altoTotal) : 0;
                var y = margenY + altoTotal - altura;
                
                // Dibujar barra
                g.FillRectangle(colores[i % colores.Length], x, y, anchoBarra, altura);
                g.DrawRectangle(Pens.Black, x, y, anchoBarra, altura);
                
                // Dibujar valor sobre la barra
                g.DrawString(valores[i].ToString(), new Font("Arial", 8), Brushes.Black, x + 5, y - 15);
                
                // Dibujar etiqueta (rotada si es muy larga)
                var etiqueta = etiquetas[i].Length > 8 ? etiquetas[i].Substring(0, 8) + "..." : etiquetas[i];
                g.DrawString(etiqueta, new Font("Arial", 7), Brushes.Black, x, margenY + altoTotal + 5);
            }
            
            // Dibujar ejes
            g.DrawLine(Pens.Black, margenX, margenY, margenX, margenY + altoTotal);
            g.DrawLine(Pens.Black, margenX, margenY + altoTotal, margenX + anchoTotal, margenY + altoTotal);
        }
        
        private void DibujarGraficoLineas(Graphics g, string[] etiquetas, int[] valores, string titulo)
        {
            if (etiquetas.Length == 0 || valores.Length == 0)
            {
                g.DrawString("No hay datos para mostrar", new Font("Arial", 12), Brushes.Red, 250, 200);
                return;
            }
            
            var maxValor = valores.Max();
            var anchoTotal = 600;
            var altoTotal = 250;
            var margenX = 50;
            var margenY = 80;
            
            var puntos = new Point[valores.Length];
            
            for (int i = 0; i < valores.Length; i++)
            {
                var x = margenX + (int)((double)i / (valores.Length - 1) * anchoTotal);
                var y = margenY + altoTotal - (maxValor > 0 ? (int)((double)valores[i] / maxValor * altoTotal) : 0);
                puntos[i] = new Point(x, y);
                
                // Dibujar punto
                g.FillEllipse(Brushes.Red, x - 3, y - 3, 6, 6);
                
                // Dibujar valor
                g.DrawString(valores[i].ToString(), new Font("Arial", 8), Brushes.Black, x - 10, y - 20);
            }
            
            // Dibujar líneas
            if (puntos.Length > 1)
            {
                g.DrawLines(new Pen(Color.Blue, 2), puntos);
            }
            
            // Dibujar ejes
            g.DrawLine(Pens.Black, margenX, margenY, margenX, margenY + altoTotal);
            g.DrawLine(Pens.Black, margenX, margenY + altoTotal, margenX + anchoTotal, margenY + altoTotal);
            
            // Dibujar etiquetas del eje X
            for (int i = 0; i < etiquetas.Length; i++)
            {
                var x = margenX + (int)((double)i / (etiquetas.Length - 1) * anchoTotal);
                g.DrawString(etiquetas[i], new Font("Arial", 7), Brushes.Black, x - 15, margenY + altoTotal + 5);
            }
        }
        
        private void DibujarGraficoCircular(Graphics g, string[] etiquetas, int[] valores, string titulo)
        {
            if (etiquetas.Length == 0 || valores.Length == 0)
            {
                g.DrawString("No hay datos para mostrar", new Font("Arial", 12), Brushes.Red, 250, 200);
                return;
            }
            
            var totalValor = valores.Sum();
            var centroX = 300;
            var centroY = 200;
            var radio = 80;
            var rect = new Rectangle(centroX - radio, centroY - radio, radio * 2, radio * 2);
            
            var colores = new Brush[] 
            { 
                Brushes.Red, Brushes.Blue, Brushes.Green, Brushes.Orange, 
                Brushes.Purple, Brushes.Brown, Brushes.Pink, Brushes.Gray 
            };
            
            float startAngle = 0;
            
            for (int i = 0; i < valores.Length; i++)
            {
                var sweepAngle = totalValor > 0 ? (float)(valores[i] * 360.0 / totalValor) : 0;
                
                // Dibujar sector
                g.FillPie(colores[i % colores.Length], rect, startAngle, sweepAngle);
                g.DrawPie(Pens.Black, rect, startAngle, sweepAngle);
                
                // Dibujar etiqueta
                var porcentaje = totalValor > 0 ? (double)valores[i] / totalValor * 100 : 0;
                var etiqueta = $"{etiquetas[i]}: {porcentaje:F1}%";
                g.DrawString(etiqueta, new Font("Arial", 8), Brushes.Black, 
                           450, 120 + i * 20);
                
                // Dibujar cuadro de color
                g.FillRectangle(colores[i % colores.Length], 430, 122 + i * 20, 15, 15);
                g.DrawRectangle(Pens.Black, 430, 122 + i * 20, 15, 15);
                
                startAngle += sweepAngle;
            }
        }
        
        private void ActualizarEstadisticas()
        {
            // Actualizar contadores en tiempo real
        }
        
        private string ObtenerContenidoReporteActual()
        {
            // Control de sentencia - obtener contenido según tab activo
            switch (tabReportes.SelectedIndex)
            {
                case 0:
                    return rtbReportePacientes.Text;
                case 1:
                    return rtbReporteMedicos.Text;
                case 2:
                    return GenerarTextoEstadisticas();
                case 3:
                    return "Gráfico exportado - contenido visual no disponible en formato texto";
                default:
                    return "Sin contenido disponible";
            }
        }
        
        private string GenerarTextoEstadisticas()
        {
            var texto = "=== ESTADÍSTICAS DEL SISTEMA ===\n\n";
            
            // Control de sentencia - convertir ListView a texto
            foreach (ListViewItem item in lvEstadisticas.Items)
            {
                texto += $"{item.Text}\t{item.SubItems[1].Text}\t{item.SubItems[2].Text}\t{item.SubItems[3].Text}\n";
            }
            
            texto += "\n" + lblResumen.Text;
            return texto;
        }
    }
}