using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario para gestión completa de médicos
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormGestionMedicos : Form
    {
        private RepositorioMedico repositorio;
        private Medico medicoSeleccionado;
        
        // Controles del formulario
        private TextBox txtId, txtNombre, txtApellido, txtCedula, txtTelefono, txtEmail;
        private TextBox txtNumeroColegiado, txtConsultorio, txtHorario, txtSalarioBase;
        private DateTimePicker dtpFechaNacimiento, dtpFechaIngreso;
        private ComboBox cmbGenero, cmbEstadoCivil, cmbEspecialidad;
        private CheckBox chkEstaDisponible;
        private NumericUpDown numAnosExperiencia;
        private RichTextBox rtbObservaciones;
        private DataGridView dgvMedicos;
        private Button btnNuevo, btnGuardar, btnEditar, btnEliminar, btnLimpiar;
        private GroupBox grpDatos, grpLista, grpEspecialidad;
        private Label lblTotal, lblDisponibles, lblSalarioPromedio;
        private ProgressBar pgbExperiencia;
        
        public FormGestionMedicos(RepositorioMedico repositorioMedicos)
        {
            repositorio = repositorioMedicos ?? throw new ArgumentNullException(nameof(repositorioMedicos));
            
            // Verificar y agregar columna de años de experiencia si no existe
            repositorio.VerificarYAgregarColumnaExperiencia();
            
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Gestión de Médicos";
            this.Size = new Size(1450, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1450, 750);
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // GroupBox para datos básicos del médico - Mejor diseño
            grpDatos = new GroupBox
            {
                Text = "Información Personal",
                Size = new Size(700, 280),
                Location = new Point(15, 15)
            };
            
            // Controles de texto básicos - Primera columna
            txtId = new TextBox { Location = new Point(150, 30), Size = new Size(120, 25), ReadOnly = true };
            txtNombre = new TextBox { Location = new Point(150, 65), Size = new Size(180, 25) };
            txtApellido = new TextBox { Location = new Point(150, 100), Size = new Size(180, 25) };
            txtCedula = new TextBox { Location = new Point(150, 135), Size = new Size(130, 25) };
            txtTelefono = new TextBox { Location = new Point(150, 170), Size = new Size(130, 25) };
            txtEmail = new TextBox { Location = new Point(150, 205), Size = new Size(200, 25) };
            
            // DateTimePickers - Segunda columna
            dtpFechaNacimiento = new DateTimePicker { Location = new Point(490, 65), Size = new Size(180, 25) };
            
            // ComboBoxes - Alineados como en FormGestionPacientes
            cmbGenero = new ComboBox 
            { 
                Location = new Point(490, 135), 
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGenero.Items.AddRange(new[] { "Masculino", "Femenino" });
            
            cmbEstadoCivil = new ComboBox 
            { 
                Location = new Point(490, 170), 
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbEstadoCivil.Items.AddRange(new[] { "Soltero", "Casado", "Divorciado", "Viudo" });
            
            // Labels para datos básicos - Mejor organizados
            var labelsBasicos = new[]
            {
                new Label { Text = "ID:", Location = new Point(25, 33), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Nombre:", Location = new Point(25, 68), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Apellido:", Location = new Point(25, 103), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Cédula:", Location = new Point(25, 138), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Teléfono:", Location = new Point(25, 173), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Email:", Location = new Point(25, 208), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Nacimiento:", Location = new Point(350, 68), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Género:", Location = new Point(350, 138), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Estado Civil:", Location = new Point(350, 173), Size = new Size(130, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            // Agregar controles básicos al GroupBox
            grpDatos.Controls.AddRange(labelsBasicos);
            grpDatos.Controls.AddRange(new Control[] 
            {
                txtId, txtNombre, txtApellido, txtCedula, txtTelefono, txtEmail,
                dtpFechaNacimiento, cmbGenero, cmbEstadoCivil
            });
            
            // GroupBox para datos profesionales - Mejor ubicación
            grpEspecialidad = new GroupBox
            {
                Text = "Información Profesional",
                Size = new Size(700, 260),
                Location = new Point(15, 310)
            };
            
            // Controles profesionales - Primera columna
            txtNumeroColegiado = new TextBox { Location = new Point(150, 30), Size = new Size(180, 25) };
            txtConsultorio = new TextBox { Location = new Point(150, 65), Size = new Size(180, 25) };
            txtHorario = new TextBox { Location = new Point(150, 100), Size = new Size(250, 25) };
            txtSalarioBase = new TextBox { Location = new Point(150, 135), Size = new Size(180, 25) };
            dtpFechaIngreso = new DateTimePicker { Location = new Point(150, 170), Size = new Size(180, 25) };
            cmbEspecialidad = new ComboBox
            {
                Location = new Point(150, 205),
                Size = new Size(180, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            // Cargar especialidades reales de la base de datos
            CargarEspecialidadesDesdeBaseDatos();
            
            // Controles de la segunda columna con más espacio
            numAnosExperiencia = new NumericUpDown
            {
                Location = new Point(490, 85),
                Size = new Size(100, 25),
                Minimum = 0,
                Maximum = 50,
                Value = 0
            };
            
            // ProgressBar para visualizar experiencia
            pgbExperiencia = new ProgressBar
            {
                Location = new Point(490, 135),
                Size = new Size(150, 25),
                Minimum = 0,
                Maximum = 50,
                Style = ProgressBarStyle.Continuous
            };
            
            // CheckBox - Movido más abajo
            chkEstaDisponible = new CheckBox 
            { 
                Text = "Disponible",
                Location = new Point(490, 180), 
                Size = new Size(150, 25),
                Checked = true,
                Font = new Font("Arial", 9, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            // Labels profesionales
            var labelsProfesionales = new[]
            {
                new Label { Text = "Núm. Colegiado:", Location = new Point(25, 33), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Consultorio:", Location = new Point(25, 68), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Horario:", Location = new Point(25, 103), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Salario Base:", Location = new Point(25, 138), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Ingreso:", Location = new Point(25, 173), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Especialidad:", Location = new Point(25, 208), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Años Exp.:", Location = new Point(490, 60), Size = new Size(100, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Progreso:", Location = new Point(490, 110), Size = new Size(100, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            grpEspecialidad.Controls.AddRange(labelsProfesionales);
            grpEspecialidad.Controls.AddRange(new Control[]
            {
                txtNumeroColegiado, txtConsultorio, txtHorario, txtSalarioBase, dtpFechaIngreso,
                cmbEspecialidad, numAnosExperiencia, pgbExperiencia, chkEstaDisponible
            });
            
            // RichTextBox para observaciones - mejor ubicado
            rtbObservaciones = new RichTextBox
            {
                Location = new Point(15, 600),
                Size = new Size(700, 70),
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var lblObservaciones = new Label
            {
                Text = "Observaciones:",
                Location = new Point(15, 580),
                Size = new Size(120, 22),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Botones - mejor distribuidos (sin botón Buscar)
            btnNuevo = new Button { Text = "Nuevo", Size = new Size(95, 35), Location = new Point(15, 685), Font = new Font("Arial", 9, FontStyle.Bold) };
            btnGuardar = new Button { Text = "Guardar", Size = new Size(95, 35), Location = new Point(120, 685), Font = new Font("Arial", 9, FontStyle.Bold) };
            btnEditar = new Button { Text = "Editar", Size = new Size(95, 35), Location = new Point(225, 685), Font = new Font("Arial", 9, FontStyle.Bold) };
            btnEliminar = new Button { Text = "Eliminar", Size = new Size(95, 35), Location = new Point(330, 685), Font = new Font("Arial", 9, FontStyle.Bold) };
            btnLimpiar = new Button { Text = "Limpiar", Size = new Size(95, 35), Location = new Point(435, 685), Font = new Font("Arial", 9, FontStyle.Bold) };
            
            // Estilos de botones
            btnNuevo.BackColor = Color.LightGreen;
            btnGuardar.BackColor = Color.LightBlue;
            btnEditar.BackColor = Color.LightYellow;
            btnEliminar.BackColor = Color.LightCoral;
            btnLimpiar.BackColor = Color.LightGray;
            
            // GroupBox para lista - Ajustado
            grpLista = new GroupBox
            {
                Text = "Lista de Médicos",
                Size = new Size(700, 420),
                Location = new Point(730, 15)
            };
            
            // DataGridView - Mejor tamaño
            dgvMedicos = new DataGridView
            {
                Location = new Point(15, 30),
                Size = new Size(670, 330),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGray },
                Font = new Font("Arial", 9)
            };
            
            // Labels de estadísticas - Mejor ubicados
            lblTotal = new Label { Text = "Total: 0", Location = new Point(15, 370), Size = new Size(120, 22), Font = new Font("Arial", 9, FontStyle.Bold) };
            lblDisponibles = new Label { Text = "Disponibles: 0", Location = new Point(145, 370), Size = new Size(140, 22), Font = new Font("Arial", 9, FontStyle.Bold) };
            lblSalarioPromedio = new Label { Text = "Salario Prom: $0", Location = new Point(295, 370), Size = new Size(180, 22), Font = new Font("Arial", 9, FontStyle.Bold) };
            
            grpLista.Controls.AddRange(new Control[] { dgvMedicos, lblTotal, lblDisponibles, lblSalarioPromedio });
            
            // Panel de información adicional - Ajustado
            var pnlInfo = new Panel
            {
                Location = new Point(730, 450),
                Size = new Size(700, 250),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.AliceBlue
            };
            
            var lblInfoTitle = new Label
            {
                Text = "Información del Médico Seleccionado",
                Location = new Point(15, 15),
                Size = new Size(320, 25),
                Font = new Font("Arial", 11, FontStyle.Bold)
            };
            
            var lblInfoDetalle = new Label
            {
                Text = "Seleccione un médico para ver detalles...",
                Location = new Point(15, 45),
                Size = new Size(650, 140),
                Font = new Font("Arial", 10),
                Name = "lblInfoDetalle"
            };
            
            pnlInfo.Controls.AddRange(new Control[] { lblInfoTitle, lblInfoDetalle });
            
            // Agregar controles principales al formulario (sin btnBuscar)
            this.Controls.AddRange(new Control[] 
            {
                grpDatos, grpEspecialidad, lblObservaciones, rtbObservaciones, grpLista, pnlInfo,
                btnNuevo, btnGuardar, btnEditar, btnEliminar, btnLimpiar
            });
        }
        
        private void ConfigurarLayout()
        {
            // Configurar columnas del DataGridView
            dgvMedicos.Columns.Add("Id", "ID");
            dgvMedicos.Columns.Add("NombreCompleto", "Nombre Completo");
            dgvMedicos.Columns.Add("NumeroColegiado", "Núm. Colegiado");
            dgvMedicos.Columns.Add("Especialidad", "Especialidad");
            dgvMedicos.Columns.Add("Consultorio", "Consultorio");
            dgvMedicos.Columns.Add("SalarioTotal", "Salario Total");
            dgvMedicos.Columns.Add("Disponible", "Disponible");
            
            // Ajustar ancho de columnas
            dgvMedicos.Columns[0].Width = 60;
            dgvMedicos.Columns[1].Width = 180;
            dgvMedicos.Columns[2].Width = 120;
            dgvMedicos.Columns[3].Width = 130;
            dgvMedicos.Columns[4].Width = 100;
            dgvMedicos.Columns[5].Width = 100;
            dgvMedicos.Columns[6].Width = 80;
        }
        
        private void ConfigurarFormulario()
        {
            // Estado inicial de botones
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            
            // Configuración inicial de fechas
            dtpFechaIngreso.Value = DateTime.Today;
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones
            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            
            // Eventos de DataGridView
            dgvMedicos.SelectionChanged += DgvMedicos_SelectionChanged;
            
            // Eventos de validación
            txtSalarioBase.KeyPress += TxtNumericoDecimal_KeyPress;
            txtNumeroColegiado.KeyPress += TxtAlfanumerico_KeyPress;
            
            // Eventos de cambio de valores
            numAnosExperiencia.ValueChanged += NumAnosExperiencia_ValueChanged;
            txtNombre.TextChanged += TxtCampo_TextChanged;
            txtApellido.TextChanged += TxtCampo_TextChanged;
            txtNumeroColegiado.TextChanged += TxtCampo_TextChanged;
        }
        
        private void CargarDatos()
        {
            try
            {
                dgvMedicos.Rows.Clear();
                var medicos = repositorio.ObtenerTodos();
                
                // Control de sentencia - cargar médicos en el grid
                foreach (var medico in medicos)
                {
                    var fila = dgvMedicos.Rows.Add();
                    dgvMedicos.Rows[fila].Cells[0].Value = medico.Id;
                    dgvMedicos.Rows[fila].Cells[1].Value = medico.ObtenerNombreCompleto();
                    dgvMedicos.Rows[fila].Cells[2].Value = medico.NumeroColegiado;
                    dgvMedicos.Rows[fila].Cells[3].Value = medico.EspecialidadPrincipal?.Nombre ?? "Sin especialidad";
                    dgvMedicos.Rows[fila].Cells[4].Value = medico.Consultorio;
                    dgvMedicos.Rows[fila].Cells[5].Value = medico.CalcularSalarioTotal().ToString("C");
                    dgvMedicos.Rows[fila].Cells[6].Value = medico.EstaDisponible ? "Sí" : "No";
                    dgvMedicos.Rows[fila].Tag = medico;
                    
                    // Colorear filas según disponibilidad
                    if (!medico.EstaDisponible)
                    {
                        dgvMedicos.Rows[fila].DefaultCellStyle.BackColor = Color.MistyRose;
                    }
                }
                
                ActualizarEstadisticas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", 
                              "Error", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
            }
        }
        
        private void ActualizarEstadisticas()
        {
            var estadisticas = repositorio.ObtenerEstadisticas();
            var total = estadisticas.GetValueOrDefault("Total", 0);
            var disponibles = estadisticas.GetValueOrDefault("Disponibles", 0);
            
            lblTotal.Text = $"Total: {total}";
            lblDisponibles.Text = $"Disponibles: {disponibles}";
            
            // Calcular salario promedio de los médicos disponibles
            var medicos = repositorio.ObtenerDisponibles();
            var salarioPromedio = medicos.Any() ? medicos.Average(m => m.CalcularSalarioTotal()) : 0;
            lblSalarioPromedio.Text = $"Salario Prom: {salarioPromedio:C}";
        }
        
        // Event handlers
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            medicoSeleccionado = null;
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
                
                var medico = CrearMedicoDesdeFormulario();
                bool exito = repositorio.Guardar(medico);
                
                if (exito)
                {
                    MessageBox.Show("Médico guardado exitosamente.", 
                                  "Éxito", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Information);
                    
                    CargarDatos();
                    LimpiarFormulario();
                    btnGuardar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el médico. Verifique los datos.", 
                                  "Error", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Warning);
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
            try
            {
                if (medicoSeleccionado == null) return;
                if (!ValidarDatos()) return;
                
                ActualizarMedicoDesdeFormulario(medicoSeleccionado);
                bool exito = repositorio.Guardar(medicoSeleccionado);
                
                if (exito)
                {
                    MessageBox.Show("Médico actualizado exitosamente.", 
                                  "Éxito", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Information);
                    
                    CargarDatos();
                    LimpiarFormulario();
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("No se pudo actualizar el médico. Verifique los datos.", 
                                  "Error", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Warning);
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
            try
            {
                if (medicoSeleccionado == null) return;
                
                if (MessageBox.Show($"¿Está seguro de eliminar al Dr. {medicoSeleccionado.ObtenerNombreCompleto()}?", 
                                  "Confirmar eliminación", 
                                  MessageBoxButtons.YesNo, 
                                  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    bool exito = repositorio.Eliminar(medicoSeleccionado.Id);
                    
                    if (exito)
                    {
                        MessageBox.Show("Médico eliminado exitosamente.", 
                                      "Éxito", 
                                      MessageBoxButtons.OK, 
                                      MessageBoxIcon.Information);
                        
                        CargarDatos();
                        LimpiarFormulario();
                        btnEditar.Enabled = false;
                        btnEliminar.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("No se pudo eliminar el médico.", 
                                      "Error", 
                                      MessageBoxButtons.OK, 
                                      MessageBoxIcon.Warning);
                    }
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
        
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            medicoSeleccionado = null;
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            
            var lblInfo = this.Controls.Find("lblInfoDetalle", true).FirstOrDefault() as Label;
            if (lblInfo != null)
                lblInfo.Text = "Seleccione un médico para ver detalles...";
        }
        
        private void DgvMedicos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMedicos.SelectedRows.Count > 0)
            {
                var medico = dgvMedicos.SelectedRows[0].Tag as Medico;
                if (medico != null)
                {
                    CargarMedicoEnFormulario(medico);
                    medicoSeleccionado = medico;
                    btnEditar.Enabled = true;
                    btnEliminar.Enabled = true;
                    
                    // Actualizar panel de información
                    ActualizarInformacionDetallada(medico);
                }
            }
        }
        
        private void NumAnosExperiencia_ValueChanged(object sender, EventArgs e)
        {
            pgbExperiencia.Value = (int)numAnosExperiencia.Value;
        }
        
        private void TxtNumericoDecimal_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir números, punto decimal y backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            
            // Solo permitir un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
        
        private void TxtAlfanumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir letras, números, guiones y backspace
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }
        
        private void TxtCampo_TextChanged(object sender, EventArgs e)
        {
            // Habilitar botón guardar si hay datos básicos
            btnGuardar.Enabled = !string.IsNullOrEmpty(txtNombre.Text) && 
                               !string.IsNullOrEmpty(txtApellido.Text) && 
                               !string.IsNullOrEmpty(txtNumeroColegiado.Text);
        }
        
        // Métodos auxiliares
        private bool ValidarDatos()
        {
            if (string.IsNullOrEmpty(txtNombre.Text.Trim()))
            {
                MessageBox.Show("El nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtApellido.Text.Trim()))
            {
                MessageBox.Show("El apellido es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtApellido.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtCedula.Text.Trim()))
            {
                MessageBox.Show("La cédula es obligatoria.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCedula.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtNumeroColegiado.Text.Trim()))
            {
                MessageBox.Show("El número colegiado es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroColegiado.Focus();
                return false;
            }
            
            if (cmbEspecialidad.SelectedIndex == -1 || string.IsNullOrEmpty(cmbEspecialidad.Text))
            {
                MessageBox.Show("Debe seleccionar una especialidad.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbEspecialidad.Focus();
                return false;
            }
            
            // Validaciones más flexibles para género y estado civil
            if (string.IsNullOrEmpty(cmbGenero.Text))
            {
                cmbGenero.SelectedIndex = 0; // Seleccionar el primero por defecto
            }
            
            if (string.IsNullOrEmpty(cmbEstadoCivil.Text))
            {
                cmbEstadoCivil.SelectedIndex = 0; // Seleccionar el primero por defecto
            }
            
            return true;
        }
        
        private Medico CrearMedicoDesdeFormulario()
        {
            // Obtener ID de especialidad basado en el nombre seleccionado
            var especialidadId = ObtenerIdEspecialidad(cmbEspecialidad.Text);
            
            // Solo crear la especialidad si existe en la base de datos (ID > 0)
            Especialidad especialidad = null;
            if (especialidadId > 0 && !string.IsNullOrEmpty(cmbEspecialidad.Text))
            {
                especialidad = new Especialidad
                {
                    Id = especialidadId,
                    Nombre = cmbEspecialidad.Text,
                    Descripcion = $"Especialidad en {cmbEspecialidad.Text}"
                };
            }
            
            var medico = new Medico
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value,
                Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                Genero = string.IsNullOrEmpty(cmbGenero.Text) ? "Masculino" : cmbGenero.Text,
                EstadoCivil = string.IsNullOrEmpty(cmbEstadoCivil.Text) ? "Soltero" : cmbEstadoCivil.Text,
                NumeroColegiado = txtNumeroColegiado.Text.Trim(),
                EspecialidadPrincipal = especialidad,
                FechaIngreso = dtpFechaIngreso.Value,
                SalarioBase = decimal.TryParse(txtSalarioBase.Text, out var salario) ? salario : 0,
                Consultorio = string.IsNullOrWhiteSpace(txtConsultorio.Text) ? "Sin asignar" : txtConsultorio.Text.Trim(),
                HorarioAtencion = string.IsNullOrWhiteSpace(txtHorario.Text) ? "Por definir" : txtHorario.Text.Trim(),
                EstaDisponible = chkEstaDisponible.Checked,
                Observaciones = string.IsNullOrWhiteSpace(rtbObservaciones.Text) ? null : rtbObservaciones.Text.Trim(),
                AnosExperiencia = (int)numAnosExperiencia.Value
            };
            
            return medico;
        }
        
        private void ActualizarMedicoDesdeFormulario(Medico medico)
        {
            medico.Nombre = txtNombre.Text.Trim();
            medico.Apellido = txtApellido.Text.Trim();
            medico.Cedula = txtCedula.Text.Trim();
            medico.FechaNacimiento = dtpFechaNacimiento.Value;
            medico.Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim();
            medico.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            medico.Genero = string.IsNullOrEmpty(cmbGenero.Text) ? "Masculino" : cmbGenero.Text;
            medico.EstadoCivil = string.IsNullOrEmpty(cmbEstadoCivil.Text) ? "Soltero" : cmbEstadoCivil.Text;
            medico.NumeroColegiado = txtNumeroColegiado.Text.Trim();
            medico.FechaIngreso = dtpFechaIngreso.Value;
            medico.SalarioBase = decimal.TryParse(txtSalarioBase.Text, out var salario) ? salario : 0;
            medico.Consultorio = string.IsNullOrWhiteSpace(txtConsultorio.Text) ? "Sin asignar" : txtConsultorio.Text.Trim();
            medico.HorarioAtencion = string.IsNullOrWhiteSpace(txtHorario.Text) ? "Por definir" : txtHorario.Text.Trim();
            medico.EstaDisponible = chkEstaDisponible.Checked;
            medico.Observaciones = string.IsNullOrWhiteSpace(rtbObservaciones.Text) ? null : rtbObservaciones.Text.Trim();
            medico.AnosExperiencia = (int)numAnosExperiencia.Value;
            
            // Actualizar especialidad
            var especialidadId = ObtenerIdEspecialidad(cmbEspecialidad.Text);
            if (especialidadId > 0 && !string.IsNullOrEmpty(cmbEspecialidad.Text) && cmbEspecialidad.Text != "Sin especialidad")
            {
                medico.EspecialidadPrincipal = new Especialidad
                {
                    Id = especialidadId,
                    Nombre = cmbEspecialidad.Text,
                    Descripcion = $"Especialidad en {cmbEspecialidad.Text}"
                };
            }
            else
            {
                medico.EspecialidadPrincipal = null; // Sin especialidad
            }
        }
        
        private void CargarMedicoEnFormulario(Medico medico)
        {
            txtId.Text = medico.Id.ToString();
            txtNombre.Text = medico.Nombre;
            txtApellido.Text = medico.Apellido;
            txtCedula.Text = medico.Cedula;
            dtpFechaNacimiento.Value = medico.FechaNacimiento;
            txtTelefono.Text = medico.Telefono;
            txtEmail.Text = medico.Email;
            cmbGenero.Text = medico.Genero;
            cmbEstadoCivil.Text = medico.EstadoCivil;
            txtNumeroColegiado.Text = medico.NumeroColegiado;
            // Cargar especialidad en el combo
            if (medico.EspecialidadPrincipal != null)
            {
                cmbEspecialidad.Text = medico.EspecialidadPrincipal.Nombre;
            }
            else
            {
                cmbEspecialidad.Text = "Sin especialidad";
            }
            dtpFechaIngreso.Value = medico.FechaIngreso;
            txtSalarioBase.Text = medico.SalarioBase.ToString();
            txtConsultorio.Text = medico.Consultorio;
            txtHorario.Text = medico.HorarioAtencion;
            chkEstaDisponible.Checked = medico.EstaDisponible;
            // Mostrar los años de experiencia almacenados o calculados
            numAnosExperiencia.Value = medico.AnosExperiencia > 0 ? medico.AnosExperiencia : medico.CalcularAnosExperiencia();
            rtbObservaciones.Text = medico.Observaciones ?? "";
        }
        
        private void LimpiarFormulario()
        {
            // Control de sentencia - limpiar todos los campos
            foreach (Control control in grpDatos.Controls.Cast<Control>().Concat(grpEspecialidad.Controls.Cast<Control>()))
            {
                if (control is TextBox textBox && textBox != txtId)
                {
                    textBox.Clear();
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (control is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Today;
                }
            }
            
            txtId.Text = "Nuevo";
            chkEstaDisponible.Checked = true;
            numAnosExperiencia.Value = 0;
            pgbExperiencia.Value = 0;
            rtbObservaciones.Clear();
        }
        
        private void ActualizarInformacionDetallada(Medico medico)
        {
            var lblInfo = this.Controls.Find("lblInfoDetalle", true).FirstOrDefault() as Label;
            if (lblInfo != null)
            {
                var info = $"Dr(a). {medico.ObtenerNombreCompleto()}\n";
                info += $"Especialidad: {medico.EspecialidadPrincipal?.Nombre ?? "Sin especialidad"}\n";
                info += $"Consultorio: {medico.Consultorio}\n";
                info += $"Experiencia: {medico.CalcularAnosExperiencia()} años\n";
                info += $"Salario Total: {medico.CalcularSalarioTotal():C}\n";
                info += $"Estado: {(medico.EstaDisponible ? "Disponible" : "No disponible")}\n";
                info += $"Horario: {medico.HorarioAtencion}";
                
                lblInfo.Text = info;
            }
        }
        
        /// <summary>
        /// Carga las especialidades disponibles desde la base de datos
        /// </summary>
        private void CargarEspecialidadesDesdeBaseDatos()
        {
            try
            {
                cmbEspecialidad.Items.Clear();
                cmbEspecialidad.Items.Add("Sin especialidad"); // Opción para no asignar especialidad
                
                using (var reader = SistemaHospitalario.Datos.ConexionBD.EjecutarConsulta(
                    "SELECT nombre FROM especialidades ORDER BY nombre"))
                {
                    while (reader?.Read() == true)
                    {
                        string nombreEspecialidad = reader.GetString("nombre");
                        cmbEspecialidad.Items.Add(nombreEspecialidad);
                    }
                }
                
                // Seleccionar "Sin especialidad" por defecto
                if (cmbEspecialidad.Items.Count > 0)
                {
                    cmbEspecialidad.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar especialidades: {ex.Message}", 
                              "Error", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                
                // Si hay error, al menos agregar "Sin especialidad"
                cmbEspecialidad.Items.Clear();
                cmbEspecialidad.Items.Add("Sin especialidad");
                cmbEspecialidad.SelectedIndex = 0;
            }
        }
        
        /// <summary>
        /// Obtiene el ID de especialidad basado en el nombre
        /// Ahora consulta directamente a la base de datos para obtener el ID real
        /// </summary>
        private int ObtenerIdEspecialidad(string nombreEspecialidad)
        {
            if (string.IsNullOrEmpty(nombreEspecialidad) || nombreEspecialidad == "Sin especialidad")
                return 0; // 0 significa sin especialidad
                
            try
            {
                // Obtener el ID real de la base de datos
                using (var reader = SistemaHospitalario.Datos.ConexionBD.EjecutarConsulta(
                    "SELECT id FROM especialidades WHERE nombre = @nombre", 
                    new MySql.Data.MySqlClient.MySqlParameter("@nombre", nombreEspecialidad)))
                {
                    if (reader?.Read() == true)
                    {
                        return reader.GetInt32("id");
                    }
                }
                
                return 0; // No se encontró, pero no mostrar error ya que es una opción válida
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar especialidad: {ex.Message}", 
                              "Error", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return 0;
            }
        }
    }
}
