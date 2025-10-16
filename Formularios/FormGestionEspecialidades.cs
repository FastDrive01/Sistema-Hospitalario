using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario para gestión de especialidades médicas
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormGestionEspecialidades : Form
    {
        private Especialidad especialidadSeleccionada;
        private RepositorioEspecialidad repositorio;
        
        // Controles del formulario - Requisito: diversos controles
        private TextBox txtId, txtNombre, txtAreaMedica, txtCodigoEspecialidad; // txtDescripcion eliminado - no utilizado
        private NumericUpDown numDuracionConsulta, numCostoConsulta;
        private CheckBox chkEstaActiva, chkMostrarInactivas;
        private ListBox lstSubespecialidades;
        private ComboBox cmbAreaMedica;
        private DataGridView dgvEspecialidades;
        private Button btnNueva, btnGuardar, btnEditar, btnEliminar;
        private Button btnAgregarSub, btnEliminarSub, btnEditarSub;
        private GroupBox grpDatos, grpSubespecialidades, grpLista;
        private Label lblTotal, lblActivas;
        private RichTextBox rtbDescripcion;
        private TrackBar tbCosto;
        private Panel pnlPreview;
        private TextBox txtBuscar;
        
        public FormGestionEspecialidades()
        {
            InitializeComponent();
            repositorio = new RepositorioEspecialidad();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Gestión de Especialidades Médicas";
            this.Size = new Size(1300, 970);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1200, 920);
            this.WindowState = FormWindowState.Maximized;
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // GroupBox para datos principales
            grpDatos = new GroupBox
            {
                Text = "Información de la Especialidad",
                Location = new Point(15, 15),
                Size = new Size(600, 380),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // Controles básicos
            txtId = new TextBox { Location = new Point(165, 35), Size = new Size(120, 25), ReadOnly = true, BackColor = Color.LightGray };
            txtNombre = new TextBox { Location = new Point(165, 75), Size = new Size(325, 25) };
            txtAreaMedica = new TextBox { Location = new Point(165, 115), Size = new Size(185, 25) };
            txtCodigoEspecialidad = new TextBox { Location = new Point(450, 115), Size = new Size(130, 25) };
            
            // ComboBox para área médica predefinida
            cmbAreaMedica = new ComboBox
            {
                Location = new Point(165, 155),
                Size = new Size(235, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAreaMedica.Items.AddRange(new[] 
            { 
                "Medicina Interna", "Cirugía", "Pediatría", "Ginecología", 
                "Cardiología", "Neurología", "Dermatología", "Psiquiatría",
                "Radiología", "Anestesiología", "Medicina de Emergencia" 
            });
            
            // NumericUpDown para duración y costo
            numDuracionConsulta = new NumericUpDown
            {
                Location = new Point(165, 195),
                Size = new Size(100, 25),
                Minimum = 15,
                Maximum = 180,
                Value = 30,
                Increment = 15
            };
            
            numCostoConsulta = new NumericUpDown
            {
                Location = new Point(165, 235),
                Size = new Size(150, 25),
                Minimum = 10000,
                Maximum = 500000,
                Value = 50000,
                Increment = 5000,
                ThousandsSeparator = true
            };
            
            // TrackBar para costo visual
            tbCosto = new TrackBar
            {
                Location = new Point(310, 230),
                Size = new Size(180, 45),
                Minimum = 1,
                Maximum = 50,
                Value = 10,
                TickFrequency = 10,
                LargeChange = 5
            };
            
            // CheckBox para estado activo
            chkEstaActiva = new CheckBox
            {
                Text = "Especialidad Activa",
                Location = new Point(25, 275),
                Size = new Size(220, 25),
                Checked = true,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // RichTextBox para descripción
            rtbDescripcion = new RichTextBox
            {
                Location = new Point(165, 310),
                Size = new Size(325, 50),
                Font = new Font("Arial", 9),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            // Labels
            var labels = new[]
            {
                new Label { Text = "ID:", Location = new Point(25, 38), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Nombre:", Location = new Point(25, 78), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Área Médica:", Location = new Point(25, 118), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Código:", Location = new Point(370, 118), Size = new Size(80, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Área Predefinida:", Location = new Point(25, 158), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Duración (min):", Location = new Point(25, 198), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Costo Base:", Location = new Point(25, 238), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Descripción:", Location = new Point(25, 313), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            grpDatos.Controls.AddRange(labels);
            grpDatos.Controls.AddRange(new Control[]
            {
                txtId, txtNombre, txtAreaMedica, txtCodigoEspecialidad,
                cmbAreaMedica, numDuracionConsulta, numCostoConsulta, tbCosto,
                chkEstaActiva, rtbDescripcion
            });
            
            // GroupBox para subespecialidades
            grpSubespecialidades = new GroupBox
            {
                Text = "Subespecialidades",
                Location = new Point(640, 15),
                Size = new Size(460, 380),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // ListBox para subespecialidades
            lstSubespecialidades = new ListBox
            {
                Location = new Point(20, 35),
                Size = new Size(320, 280),
                Font = new Font("Arial", 9),
                SelectionMode = SelectionMode.One
            };
            
            // Botones para subespecialidades
            btnAgregarSub = new Button
            {
                Text = "Agregar",
                Location = new Point(355, 35),
                Size = new Size(90, 35),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnEditarSub = new Button
            {
                Text = "Editar",
                Location = new Point(355, 80),
                Size = new Size(90, 35),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnEliminarSub = new Button
            {
                Text = "Eliminar",
                Location = new Point(355, 125),
                Size = new Size(100, 35),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            var lblConteoSub = new Label
            {
                Text = "Subespecialidades: 0/10",
                Location = new Point(20, 325),
                Size = new Size(250, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Name = "lblConteoSub"
            };
            
            grpSubespecialidades.Controls.AddRange(new Control[]
            {
                lstSubespecialidades, btnAgregarSub, btnEditarSub, btnEliminarSub, lblConteoSub
            });
            
            // Panel de vista previa
            pnlPreview = new Panel
            {
                Location = new Point(640, 410),
                Size = new Size(460, 200),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightCyan
            };
            
            var lblPreviewTitle = new Label
            {
                Text = "Vista Previa de la Especialidad",
                Location = new Point(10, 5),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            var lblPreviewContent = new Label
            {
                Text = "Seleccione o ingrese una especialidad para ver la vista previa...",
                Location = new Point(10, 30),
                Size = new Size(440, 160),
                Font = new Font("Arial", 9),
                Name = "lblPreviewContent",
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            pnlPreview.Controls.AddRange(new Control[] { lblPreviewTitle, lblPreviewContent });
            
            // Botones principales
            btnNueva = new Button 
            { 
                Text = "Nueva", 
                Size = new Size(90, 35), 
                Location = new Point(15, 410),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnGuardar = new Button 
            { 
                Text = "Guardar", 
                Size = new Size(90, 35), 
                Location = new Point(115, 410),
                BackColor = Color.LightBlue,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnEditar = new Button 
            { 
                Text = "Editar", 
                Size = new Size(90, 35), 
                Location = new Point(215, 410),
                BackColor = Color.LightYellow,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            btnEliminar = new Button 
            { 
                Text = "Eliminar", 
                Size = new Size(100, 35), 
                Location = new Point(315, 410),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9, FontStyle.Bold),
                Enabled = false
            };
            
            // GroupBox para lista de especialidades
            grpLista = new GroupBox
            {
                Text = "Lista de Especialidades",
                Location = new Point(15, 630),
                Size = new Size(1085, 280),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            // Controles de filtrado y búsqueda
            var lblBuscar = new Label
            {
                Text = "Buscar:",
                Location = new Point(15, 25),
                Size = new Size(75, 23),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            txtBuscar = new TextBox
            {
                Location = new Point(95, 22),
                Size = new Size(180, 25),
                Font = new Font("Arial", 9),
                PlaceholderText = "Buscar por ID o nombre..."
            };
            
            chkMostrarInactivas = new CheckBox
            {
                Text = "Mostrar inactivas",
                Location = new Point(310, 25),
                Size = new Size(200, 23),
                Font = new Font("Arial", 9, FontStyle.Bold),
                Checked = true
            };
            
            // DataGridView
            dgvEspecialidades = new DataGridView
            {
                Location = new Point(15, 55),
                Size = new Size(1055, 185),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Arial", 9),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGray }
            };
            
            // Labels de estadísticas
            lblTotal = new Label 
            { 
                Text = "Total: 5", 
                Location = new Point(15, 250), 
                Size = new Size(100, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            
            lblActivas = new Label 
            { 
                Text = "Activas: 4", 
                Location = new Point(120, 250), 
                Size = new Size(100, 20),
                Font = new Font("Arial", 9, FontStyle.Bold),
                ForeColor = Color.DarkGreen
            };
            
            grpLista.Controls.AddRange(new Control[] { lblBuscar, txtBuscar, chkMostrarInactivas, dgvEspecialidades, lblTotal, lblActivas });
            
            // Agregar controles principales al formulario
            this.Controls.AddRange(new Control[] 
            {
                grpDatos, grpSubespecialidades, pnlPreview, grpLista,
                btnNueva, btnGuardar, btnEditar, btnEliminar
            });
        }
        
        private void ConfigurarLayout()
        {
            // Configurar columnas del DataGridView
            dgvEspecialidades.Columns.Add("Id", "ID");
            dgvEspecialidades.Columns.Add("Nombre", "Nombre");
            dgvEspecialidades.Columns.Add("AreaMedica", "Área Médica");
            dgvEspecialidades.Columns.Add("Codigo", "Código");
            dgvEspecialidades.Columns.Add("DuracionConsulta", "Duración (min)");
            dgvEspecialidades.Columns.Add("CostoConsulta", "Costo");
            dgvEspecialidades.Columns.Add("Subespecialidades", "Subesp.");
            dgvEspecialidades.Columns.Add("Estado", "Estado");
            
            // Ajustar ancho de columnas
            dgvEspecialidades.Columns[0].Width = 50;   // ID
            dgvEspecialidades.Columns[1].Width = 250;  // Nombre
            dgvEspecialidades.Columns[2].Width = 200;  // Área Médica
            dgvEspecialidades.Columns[3].Width = 180;  // Código
            dgvEspecialidades.Columns[4].Width = 180;  // Duración
            dgvEspecialidades.Columns[5].Width = 120;  // Costo
            dgvEspecialidades.Columns[6].Width = 80;   // Subesp.
            dgvEspecialidades.Columns[7].Width = 90;   // Estado
        }
        
        private void ConfigurarFormulario()
        {
            // Sincronizar TrackBar con NumericUpDown
            tbCosto.Value = (int)(numCostoConsulta.Value / 10000);
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones principales
            btnNueva.Click += BtnNueva_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            
            // Eventos de subespecialidades
            btnAgregarSub.Click += BtnAgregarSub_Click;
            btnEditarSub.Click += BtnEditarSub_Click;
            btnEliminarSub.Click += BtnEliminarSub_Click;
            lstSubespecialidades.SelectedIndexChanged += LstSubespecialidades_SelectedIndexChanged;
            
            // Eventos de DataGridView
            dgvEspecialidades.SelectionChanged += DgvEspecialidades_SelectionChanged;
            
            // Eventos de cambio de valores
            txtNombre.TextChanged += TxtCampo_TextChanged;
            cmbAreaMedica.SelectedIndexChanged += CmbAreaMedica_SelectedIndexChanged;
            tbCosto.ValueChanged += TbCosto_ValueChanged;
            numCostoConsulta.ValueChanged += NumCostoConsulta_ValueChanged;
            rtbDescripcion.TextChanged += RtbDescripcion_TextChanged;
            
            // Eventos de filtrado y búsqueda
            txtBuscar.TextChanged += TxtBuscar_TextChanged;
            chkMostrarInactivas.CheckedChanged += ChkMostrarInactivas_CheckedChanged;
        }
        
        private void CargarDatos()
        {
            CargarDatosFiltrados("", true);
        }
        
        private void CargarDatosFiltrados(string termino, bool mostrarInactivas)
        {
            try
            {
                List<Especialidad> especialidades;
                
                // Obtener especialidades según filtros
                if (!string.IsNullOrEmpty(termino))
                {
                    // Buscar por ID o nombre
                    if (int.TryParse(termino, out int id))
                    {
                        var especialidadPorId = repositorio.ObtenerPorId(id);
                        especialidades = especialidadPorId != null ? new List<Especialidad> { especialidadPorId } : new List<Especialidad>();
                    }
                    else
                    {
                        especialidades = repositorio.BuscarPorNombre(termino);
                    }
                }
                else
                {
                    especialidades = repositorio.ObtenerTodos();
                }
                
                // Filtrar por estado si es necesario
                if (!mostrarInactivas)
                {
                    especialidades = especialidades.Where(e => e.EstaActiva).ToList();
                }
                
                dgvEspecialidades.Rows.Clear();
                
                // Control de sentencia - cargar especialidades filtradas
                foreach (var especialidad in especialidades)
                {
                    
                    var fila = dgvEspecialidades.Rows.Add();
                    dgvEspecialidades.Rows[fila].Cells[0].Value = especialidad.Id;
                    dgvEspecialidades.Rows[fila].Cells[1].Value = especialidad.Nombre;
                    dgvEspecialidades.Rows[fila].Cells[2].Value = especialidad.AreaMedica;
                    dgvEspecialidades.Rows[fila].Cells[3].Value = especialidad.CodigoEspecialidad;
                    dgvEspecialidades.Rows[fila].Cells[4].Value = especialidad.DuracionConsultaMinutos;
                    dgvEspecialidades.Rows[fila].Cells[5].Value = especialidad.CostoConsulta.ToString("C");
                    dgvEspecialidades.Rows[fila].Cells[6].Value = repositorio.ContarSubespecialidades(especialidad.Id);
                    dgvEspecialidades.Rows[fila].Cells[7].Value = especialidad.EstaActiva ? "Activa" : "Inactiva";
                    dgvEspecialidades.Rows[fila].Tag = especialidad;
                    
                    // Colorear según estado
                    if (!especialidad.EstaActiva)
                    {
                        dgvEspecialidades.Rows[fila].DefaultCellStyle.BackColor = Color.LightGray;
                    }
                }
                
                ActualizarEstadisticas(repositorio.ObtenerTodos().ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void ActualizarEstadisticas(Especialidad[] especialidades)
        {
            var total = especialidades.Length;
            var activas = especialidades.Count(e => e.EstaActiva);
            
            lblTotal.Text = $"Total: {total}";
            lblActivas.Text = $"Activas: {activas}";
        }
        
        // Event handlers
        private void BtnNueva_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            especialidadSeleccionada = null;
            btnGuardar.Enabled = true;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            txtNombre.Focus();
        }
        
        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarDatos()) return;
                
                var especialidad = CrearEspecialidadDesdeFormulario();
                
                // Guardar en la base de datos
                if (repositorio.Guardar(especialidad))
                {
                    MessageBox.Show("Especialidad guardada exitosamente.",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    
                    CargarDatos();
                    LimpiarFormulario();
                    btnGuardar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnEditar_Click(object sender, EventArgs e)
        {
            if (especialidadSeleccionada == null) return;
            
            try
            {
                if (!ValidarDatos()) return;
                
                ActualizarEspecialidadDesdeFormulario(especialidadSeleccionada);
                
                // Actualizar en la base de datos
                if (repositorio.Guardar(especialidadSeleccionada))
                {
                    MessageBox.Show("Especialidad actualizada exitosamente.",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                    
                    CargarDatos();
                    LimpiarFormulario();
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
        
        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (especialidadSeleccionada == null) return;
            
            if (MessageBox.Show($"¿Está seguro de eliminar la especialidad '{especialidadSeleccionada.Nombre}'?",
                              "Confirmar eliminación",
                              MessageBoxButtons.YesNo,
                              MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Eliminar de la base de datos
                    if (repositorio.Eliminar(especialidadSeleccionada.Id))
                    {
                        MessageBox.Show("Especialidad eliminada exitosamente.",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                        
                        CargarDatos();
                        LimpiarFormulario();
                        btnEditar.Enabled = false;
                        btnEliminar.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar: {ex.Message}",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnAgregarSub_Click(object sender, EventArgs e)
        {
            if (especialidadSeleccionada == null)
            {
                MessageBox.Show("Debe seleccionar una especialidad primero.",
                              "Aviso",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }
            
            var input = CustomInputBox.InputBox(
                "Ingrese el nombre de la subespecialidad:",
                "Nueva Subespecialidad",
                "");
            
            if (!string.IsNullOrEmpty(input.Trim()))
            {
                // Agregar a la base de datos
                if (repositorio.AgregarSubespecialidad(especialidadSeleccionada.Id, input.Trim()))
                {
                    // Recargar las subespecialidades desde la BD
                    CargarSubespecialidadesDesdeDB(especialidadSeleccionada.Id);
                    
                    // Actualizar el conteo en la lista principal
                    CargarDatosFiltrados(txtBuscar.Text, chkMostrarInactivas.Checked);
                    
                    MessageBox.Show("Subespecialidad agregada exitosamente.",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
            }
        }
        
        private void BtnEditarSub_Click(object sender, EventArgs e)
        {
            if (lstSubespecialidades.SelectedIndex >= 0 && especialidadSeleccionada != null)
            {
                var valorActual = lstSubespecialidades.SelectedItem.ToString();
                var input = CustomInputBox.InputBox(
                    "Edite el nombre de la subespecialidad:",
                    "Editar Subespecialidad",
                    valorActual);
                
                if (!string.IsNullOrEmpty(input.Trim()) && input.Trim() != valorActual)
                {
                    // Actualizar en la base de datos
                    if (repositorio.ActualizarSubespecialidad(especialidadSeleccionada.Id, valorActual, input.Trim()))
                    {
                        // Recargar las subespecialidades desde la BD
                        CargarSubespecialidadesDesdeDB(especialidadSeleccionada.Id);
                        
                        MessageBox.Show("Subespecialidad actualizada exitosamente.",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
        }
        
        private void BtnEliminarSub_Click(object sender, EventArgs e)
        {
            if (lstSubespecialidades.SelectedIndex >= 0 && especialidadSeleccionada != null)
            {
                var nombreSubespecialidad = lstSubespecialidades.SelectedItem.ToString();
                
                if (MessageBox.Show($"¿Está seguro de eliminar la subespecialidad '{nombreSubespecialidad}'?",
                                  "Confirmar eliminación",
                                  MessageBoxButtons.YesNo,
                                  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Eliminar de la base de datos
                    if (repositorio.EliminarSubespecialidad(especialidadSeleccionada.Id, nombreSubespecialidad))
                    {
                        // Recargar las subespecialidades desde la BD
                        CargarSubespecialidadesDesdeDB(especialidadSeleccionada.Id);
                        
                        // Actualizar el conteo en la lista principal
                        CargarDatosFiltrados(txtBuscar.Text, chkMostrarInactivas.Checked);
                        
                        MessageBox.Show("Subespecialidad eliminada exitosamente.",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
            }
        }
        
        private void LstSubespecialidades_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnEditarSub.Enabled = lstSubespecialidades.SelectedIndex >= 0;
            btnEliminarSub.Enabled = lstSubespecialidades.SelectedIndex >= 0;
        }
        
        private void DgvEspecialidades_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEspecialidades.SelectedRows.Count > 0)
            {
                especialidadSeleccionada = dgvEspecialidades.SelectedRows[0].Tag as Especialidad;
                if (especialidadSeleccionada != null)
                {
                    CargarEspecialidadEnFormulario(especialidadSeleccionada);
                    btnEditar.Enabled = true;
                    btnEliminar.Enabled = true;
                    ActualizarVistaPrevia();
                }
            }
        }
        
        private void TxtCampo_TextChanged(object sender, EventArgs e)
        {
            btnGuardar.Enabled = !string.IsNullOrEmpty(txtNombre.Text.Trim());
            ActualizarVistaPrevia();
        }
        
        private void CmbAreaMedica_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAreaMedica.SelectedIndex >= 0)
            {
                txtAreaMedica.Text = cmbAreaMedica.Text;
                
                // Generar código automático
                if (!string.IsNullOrEmpty(txtNombre.Text))
                {
                    GenerarCodigoEspecialidad();
                }
            }
            ActualizarVistaPrevia();
        }
        
        private void TbCosto_ValueChanged(object sender, EventArgs e)
        {
            numCostoConsulta.Value = tbCosto.Value * 10000;
            ActualizarVistaPrevia();
        }
        
        private void NumCostoConsulta_ValueChanged(object sender, EventArgs e)
        {
            tbCosto.Value = (int)(numCostoConsulta.Value / 10000);
            ActualizarVistaPrevia();
        }
        
        private void RtbDescripcion_TextChanged(object sender, EventArgs e)
        {
            ActualizarVistaPrevia();
        }
        
        // Métodos auxiliares
        private bool ValidarDatos()
        {
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                MessageBox.Show("El nombre de la especialidad es obligatorio.",
                              "Validación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtAreaMedica.Text.Trim()))
            {
                MessageBox.Show("El área médica es obligatoria.",
                              "Validación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                txtAreaMedica.Focus();
                return false;
            }
            
            return true;
        }
        
        private Especialidad CrearEspecialidadDesdeFormulario()
        {
            var especialidad = new Especialidad
            {
                Id = int.TryParse(txtId.Text, out var id) ? id : 0,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = rtbDescripcion.Text.Trim(),
                AreaMedica = txtAreaMedica.Text.Trim(),
                CodigoEspecialidad = txtCodigoEspecialidad.Text.Trim(),
                DuracionConsultaMinutos = (int)numDuracionConsulta.Value,
                CostoConsulta = numCostoConsulta.Value,
                EstaActiva = chkEstaActiva.Checked
            };
            
            // Agregar subespecialidades
            foreach (string sub in lstSubespecialidades.Items)
            {
                especialidad.AgregarSubespecialidad(sub);
            }
            
            return especialidad;
        }
        
        private void ActualizarEspecialidadDesdeFormulario(Especialidad especialidad)
        {
            especialidad.Nombre = txtNombre.Text.Trim();
            especialidad.Descripcion = rtbDescripcion.Text.Trim();
            especialidad.AreaMedica = txtAreaMedica.Text.Trim();
            especialidad.CodigoEspecialidad = txtCodigoEspecialidad.Text.Trim();
            especialidad.DuracionConsultaMinutos = (int)numDuracionConsulta.Value;
            especialidad.CostoConsulta = numCostoConsulta.Value;
            especialidad.EstaActiva = chkEstaActiva.Checked;
        }
        
        private void CargarEspecialidadEnFormulario(Especialidad especialidad)
        {
            txtId.Text = especialidad.Id.ToString();
            txtNombre.Text = especialidad.Nombre;
            rtbDescripcion.Text = especialidad.Descripcion;
            txtAreaMedica.Text = especialidad.AreaMedica;
            txtCodigoEspecialidad.Text = especialidad.CodigoEspecialidad;
            numDuracionConsulta.Value = especialidad.DuracionConsultaMinutos;
            numCostoConsulta.Value = especialidad.CostoConsulta;
            chkEstaActiva.Checked = especialidad.EstaActiva;
            
            // Seleccionar área médica en combo si existe
            var index = cmbAreaMedica.Items.IndexOf(especialidad.AreaMedica);
            if (index >= 0)
            {
                cmbAreaMedica.SelectedIndex = index;
            }
            
            // Cargar subespecialidades desde la base de datos
            lstSubespecialidades.Items.Clear();
            var subespecialidadesBD = repositorio.ObtenerSubespecialidades(especialidad.Id);
            
            // Control de sentencia - cargar subespecialidades desde BD
            foreach (var sub in subespecialidadesBD)
            {
                lstSubespecialidades.Items.Add(sub);
            }
            
            ActualizarConteoSubespecialidades();
        }
        
        private void LimpiarFormulario()
        {
            txtId.Text = "Nuevo";
            txtNombre.Clear();
            rtbDescripcion.Clear();
            txtAreaMedica.Clear();
            txtCodigoEspecialidad.Clear();
            cmbAreaMedica.SelectedIndex = -1;
            numDuracionConsulta.Value = 30;
            numCostoConsulta.Value = 50000;
            chkEstaActiva.Checked = true;
            lstSubespecialidades.Items.Clear();
            ActualizarConteoSubespecialidades();
            
            var lblPreview = this.Controls.Find("lblPreviewContent", true).FirstOrDefault() as Label;
            if (lblPreview != null)
                lblPreview.Text = "Ingrese los datos de la especialidad para ver la vista previa...";
        }
        
        private void GenerarCodigoEspecialidad()
        {
            if (!string.IsNullOrEmpty(txtNombre.Text) && !string.IsNullOrEmpty(txtAreaMedica.Text))
            {
                var prefijo = txtAreaMedica.Text.Length >= 3 ? txtAreaMedica.Text.Substring(0, 3).ToUpper() : txtAreaMedica.Text.ToUpper();
                var sufijo = txtNombre.Text.Length >= 3 ? txtNombre.Text.Substring(0, 3).ToUpper() : txtNombre.Text.ToUpper();
                txtCodigoEspecialidad.Text = $"{prefijo}-{sufijo}";
            }
        }
        
        private void ActualizarConteoSubespecialidades()
        {
            var lblConteo = grpSubespecialidades.Controls.Find("lblConteoSub", false).FirstOrDefault() as Label;
            if (lblConteo != null)
            {
                lblConteo.Text = $"Subespecialidades: {lstSubespecialidades.Items.Count}/10";
            }
        }
        
        private void ActualizarVistaPrevia()
        {
            var lblPreview = this.Controls.Find("lblPreviewContent", true).FirstOrDefault() as Label;
            if (lblPreview != null)
            {
                if (string.IsNullOrEmpty(txtNombre.Text.Trim()))
                {
                    lblPreview.Text = "Ingrese los datos de la especialidad para ver la vista previa...";
                    return;
                }
                
                var preview = $"Especialidad: {txtNombre.Text}\n";
                preview += $"Área: {txtAreaMedica.Text}\n";
                preview += $"Código: {txtCodigoEspecialidad.Text}\n";
                preview += $"Duración consulta: {numDuracionConsulta.Value} minutos\n";
                preview += $"Costo: {numCostoConsulta.Value:C}\n";
                preview += $"Estado: {(chkEstaActiva.Checked ? "Activa" : "Inactiva")}\n";
                preview += $"Subespecialidades: {lstSubespecialidades.Items.Count}";
                
                lblPreview.Text = preview;
            }
        }
        
        /// <summary>
        /// Carga las subespecialidades de una especialidad desde la base de datos
        /// </summary>
        private void CargarSubespecialidadesDesdeDB(int especialidadId)
        {
            lstSubespecialidades.Items.Clear();
            var subespecialidadesBD = repositorio.ObtenerSubespecialidades(especialidadId);
            
            foreach (var sub in subespecialidadesBD)
            {
                lstSubespecialidades.Items.Add(sub);
            }
            
            ActualizarConteoSubespecialidades();
        }
        
        // Eventos de filtrado
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarDatosFiltrados(txtBuscar.Text, chkMostrarInactivas.Checked);
        }
        
        private void ChkMostrarInactivas_CheckedChanged(object sender, EventArgs e)
        {
            CargarDatosFiltrados(txtBuscar.Text, chkMostrarInactivas.Checked);
        }
        
        private Especialidad[] CrearEspecialidadesPrueba()
        {
            // Crear especialidades de ejemplo
            return new[]
            {
                new Especialidad { Id = 1, Nombre = "Cardiología", AreaMedica = "Medicina Interna", CodigoEspecialidad = "MED-CAR", DuracionConsultaMinutos = 45, CostoConsulta = 80000, EstaActiva = true, Descripcion = "Especialidad médica que se ocupa de las afecciones del corazón y del aparato circulatorio." },
                new Especialidad { Id = 2, Nombre = "Neurología", AreaMedica = "Medicina Interna", CodigoEspecialidad = "MED-NEU", DuracionConsultaMinutos = 60, CostoConsulta = 90000, EstaActiva = true, Descripcion = "Especialidad médica que trata los trastornos del sistema nervioso." },
                new Especialidad { Id = 3, Nombre = "Pediatría", AreaMedica = "Pediatría", CodigoEspecialidad = "PED-GEN", DuracionConsultaMinutos = 30, CostoConsulta = 60000, EstaActiva = true, Descripcion = "Especialidad médica que se centra en la salud y las enfermedades de los niños." },
                new Especialidad { Id = 4, Nombre = "Ginecología", AreaMedica = "Ginecología", CodigoEspecialidad = "GIN-GEN", DuracionConsultaMinutos = 40, CostoConsulta = 70000, EstaActiva = true, Descripcion = "Especialidad médica y quirúrgica que trata las enfermedades del sistema reproductor femenino." },
                new Especialidad { Id = 5, Nombre = "Dermatología", AreaMedica = "Dermatología", CodigoEspecialidad = "DER-GEN", DuracionConsultaMinutos = 30, CostoConsulta = 65000, EstaActiva = false, Descripcion = "Especialidad médica que se ocupa del estudio de la piel y sus enfermedades." }
            };
        }
    }
}

// Implementación personalizada de InputBox
namespace SistemaHospitalario.Formularios
{
    public static class CustomInputBox
    {
        public static string InputBox(string prompt, string title = "", string defaultResponse = "")
        {
            var form = new Form()
            {
                Width = 400,
                Height = 150,
                Text = title,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };
            
            var textLabel = new Label() { Left = 10, Top = 10, Width = 360, Text = prompt };
            var textBox = new TextBox() { Left = 10, Top = 35, Width = 360, Text = defaultResponse };
            var okButton = new Button() { Text = "OK", Left = 290, Width = 80, Top = 65, DialogResult = DialogResult.OK };
            var cancelButton = new Button() { Text = "Cancelar", Left = 200, Width = 80, Top = 65, DialogResult = DialogResult.Cancel };
            
            form.Controls.Add(textLabel);
            form.Controls.Add(textBox);
            form.Controls.Add(okButton);
            form.Controls.Add(cancelButton);
            form.AcceptButton = okButton;
            form.CancelButton = cancelButton;
            
            return form.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }
    }
}