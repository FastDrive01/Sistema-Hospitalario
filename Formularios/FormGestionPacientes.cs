using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario para gestión completa de pacientes
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormGestionPacientes : Form
    {
        private RepositorioPaciente repositorio;
        private Paciente pacienteSeleccionado;
        
        // Controles del formulario - Requisito: diversos controles de interfaz
        private TextBox txtId, txtNombre, txtApellido, txtCedula, txtTelefono, txtEmail, txtDireccion;
        private TextBox txtSeguroSocial, txtContactoEmergencia, txtTelefonoEmergencia, txtAlergias;
        private DateTimePicker dtpFechaNacimiento, dtpFechaRegistro;
        private ComboBox cmbGenero, cmbEstadoCivil, cmbTipoSangre;
        private CheckBox chkEstaActivo;
        private DataGridView dgvPacientes;
        private Button btnNuevo, btnGuardar, btnEditar, btnEliminar, btnBuscar, btnLimpiar;
        private GroupBox grpDatos, grpLista; // grpBusqueda eliminado - no utilizado
        private Label lblTotal, lblActivos;
        
        public FormGestionPacientes(RepositorioPaciente repositorioPacientes)
        {
            repositorio = repositorioPacientes ?? throw new ArgumentNullException(nameof(repositorioPacientes));
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Gestión de Pacientes";
            this.Size = new Size(1300, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1300, 650);
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // GroupBox para datos del paciente - Mejor distribuido
            grpDatos = new GroupBox
            {
                Text = "Datos del Paciente",
                Size = new Size(700, 520),
                Location = new Point(15, 15)
            };
            
            // Controles de texto - Primera columna
            txtId = new TextBox { Location = new Point(150, 30), Size = new Size(120, 25), ReadOnly = true };
            txtNombre = new TextBox { Location = new Point(150, 65), Size = new Size(180, 25) };
            txtApellido = new TextBox { Location = new Point(150, 100), Size = new Size(180, 25) };
            txtCedula = new TextBox { Location = new Point(150, 135), Size = new Size(130, 25) };
            txtTelefono = new TextBox { Location = new Point(150, 170), Size = new Size(130, 25) };
            txtEmail = new TextBox { Location = new Point(150, 205), Size = new Size(200, 25) };
            txtDireccion = new TextBox { Location = new Point(150, 240), Size = new Size(520, 25) };
            
            // Controles de texto - Segunda fila
            txtSeguroSocial = new TextBox { Location = new Point(150, 275), Size = new Size(130, 25) };
            txtContactoEmergencia = new TextBox { Location = new Point(150, 310), Size = new Size(180, 25) };
            txtTelefonoEmergencia = new TextBox { Location = new Point(150, 345), Size = new Size(130, 25) };
            txtAlergias = new TextBox { Location = new Point(150, 380), Size = new Size(520, 25) };
            
            // DateTimePickers - Segunda columna (más anchos)
            dtpFechaNacimiento = new DateTimePicker { Location = new Point(490, 65), Size = new Size(180, 25) };
            dtpFechaRegistro = new DateTimePicker { Location = new Point(490, 100), Size = new Size(180, 25) };
            
            // ComboBoxes - Género y Estado debajo de las fechas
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
            
            cmbTipoSangre = new ComboBox 
            { 
                Location = new Point(490, 275), 
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoSangre.Items.AddRange(new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" });
            
            // CheckBox - Debajo del tipo de sangre
            chkEstaActivo = new CheckBox 
            { 
                Text = "Paciente Activo",
                Location = new Point(490, 310), 
                Size = new Size(180, 25),
                Checked = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            // Labels mejor organizados
            var labels = new[]
            {
                new Label { Text = "ID:", Location = new Point(25, 33), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Nombre:", Location = new Point(25, 68), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Apellido:", Location = new Point(25, 103), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Cédula:", Location = new Point(25, 138), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Teléfono:", Location = new Point(25, 173), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Email:", Location = new Point(25, 208), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Dirección:", Location = new Point(25, 243), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Seguro S.:", Location = new Point(25, 278), Size = new Size(180, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Contac. Emer.:", Location = new Point(25, 313), Size = new Size(190, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Tel. Emer.:", Location = new Point(25, 348), Size = new Size(180, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Alergias:", Location = new Point(25, 383), Size = new Size(120, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Nacimiento:", Location = new Point(350, 68), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Registro:", Location = new Point(350, 103), Size = new Size(110, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Género:", Location = new Point(350, 138), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Estado Civil:", Location = new Point(350, 173), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Tipo Sangre:", Location = new Point(350, 278), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            // Agregar controles al GroupBox
            grpDatos.Controls.AddRange(labels);
            grpDatos.Controls.AddRange(new Control[] 
            {
                txtId, txtNombre, txtApellido, txtCedula, txtTelefono, txtEmail, txtDireccion,
                txtSeguroSocial, txtContactoEmergencia, txtTelefonoEmergencia, txtAlergias,
                dtpFechaNacimiento, dtpFechaRegistro, cmbGenero, cmbEstadoCivil, cmbTipoSangre, chkEstaActivo
            });
            
            // Botones mejor distribuidos
            btnNuevo = new Button { Text = "Nuevo", Size = new Size(95, 35), Location = new Point(15, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightGreen };
            btnGuardar = new Button { Text = "Guardar", Size = new Size(95, 35), Location = new Point(120, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightBlue };
            btnEditar = new Button { Text = "Editar", Size = new Size(95, 35), Location = new Point(225, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightYellow };
            btnEliminar = new Button { Text = "Eliminar", Size = new Size(95, 35), Location = new Point(330, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightCoral };
            btnBuscar = new Button { Text = "Buscar", Size = new Size(95, 35), Location = new Point(435, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightCyan };
            btnLimpiar = new Button { Text = "Limpiar", Size = new Size(95, 35), Location = new Point(540, 545), Font = new Font("Arial", 9, FontStyle.Bold), BackColor = Color.LightGray };
            
            // GroupBox para lista - Ajustado
            grpLista = new GroupBox
            {
                Text = "Lista de Pacientes",
                Size = new Size(540, 565),
                Location = new Point(730, 15)
            };
            
            // DataGridView - Mejor tamaño
            dgvPacientes = new DataGridView
            {
                Location = new Point(15, 30),
                Size = new Size(510, 480),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Arial", 9),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGray }
            };
            
            // Labels de estadísticas
            lblTotal = new Label { Text = "Total: 0", Location = new Point(15, 520), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkBlue };
            lblActivos = new Label { Text = "Activos: 0", Location = new Point(175, 520), Size = new Size(150, 23), Font = new Font("Arial", 9, FontStyle.Bold), ForeColor = Color.DarkGreen };
            
            grpLista.Controls.AddRange(new Control[] { dgvPacientes, lblTotal, lblActivos });
            
            // Agregar controles principales al formulario
            this.Controls.AddRange(new Control[] 
            {
                grpDatos, grpLista, btnNuevo, btnGuardar, btnEditar, btnEliminar, btnBuscar, btnLimpiar
            });
        }
        
        private void ConfigurarLayout()
        {
            // Configurar columnas del DataGridView
            dgvPacientes.Columns.Add("Id", "ID");
            dgvPacientes.Columns.Add("NombreCompleto", "Nombre Completo");
            dgvPacientes.Columns.Add("Cedula", "Cédula");
            dgvPacientes.Columns.Add("TipoSangre", "Tipo Sangre");
            dgvPacientes.Columns.Add("FechaRegistro", "Fecha Registro");
            dgvPacientes.Columns.Add("EstaActivo", "Activo");
            
            // Ajustar ancho de columnas
            dgvPacientes.Columns[0].Width = 50;   // ID
            dgvPacientes.Columns[1].Width = 200;  // Nombre Completo
            dgvPacientes.Columns[2].Width = 120;  // Cédula
            dgvPacientes.Columns[3].Width = 90;   // Tipo Sangre
            dgvPacientes.Columns[4].Width = 100;  // Fecha Registro
            dgvPacientes.Columns[5].Width = 70;   // Activo
        }
        
        private void ConfigurarFormulario()
        {
            // Estado inicial de botones
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones
            btnNuevo.Click += BtnNuevo_Click;
            btnGuardar.Click += BtnGuardar_Click;
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            btnBuscar.Click += BtnBuscar_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            
            // Eventos de DataGridView
            dgvPacientes.SelectionChanged += DgvPacientes_SelectionChanged;
            
            // Eventos de validación
            txtCedula.KeyPress += TxtNumerico_KeyPress;
            txtTelefono.KeyPress += TxtNumerico_KeyPress;
            txtTelefonoEmergencia.KeyPress += TxtNumerico_KeyPress;
            
            // Evento de cambio de texto para habilitar guardar
            txtNombre.TextChanged += TxtCampo_TextChanged;
            txtApellido.TextChanged += TxtCampo_TextChanged;
            txtCedula.TextChanged += TxtCampo_TextChanged;
            cmbTipoSangre.SelectedIndexChanged += TxtCampo_TextChanged;
            cmbTipoSangre.SelectedIndexChanged += CmbTipoSangre_SelectedIndexChanged;
        }
        
        private void CargarDatos()
        {
            try
            {
                dgvPacientes.Rows.Clear();
                var pacientes = repositorio.ObtenerTodos();
                
                // Control de sentencia - cargar pacientes en el grid
                foreach (var paciente in pacientes)
                {
                    var fila = dgvPacientes.Rows.Add();
                    dgvPacientes.Rows[fila].Cells[0].Value = paciente.Id;
                    dgvPacientes.Rows[fila].Cells[1].Value = paciente.ObtenerNombreCompleto();
                    dgvPacientes.Rows[fila].Cells[2].Value = paciente.Cedula;
                    dgvPacientes.Rows[fila].Cells[3].Value = paciente.TipoSangre;
                    dgvPacientes.Rows[fila].Cells[4].Value = paciente.FechaRegistro.ToString("dd/MM/yyyy");
                    dgvPacientes.Rows[fila].Cells[5].Value = paciente.EstaActivo ? "Sí" : "No";
                    dgvPacientes.Rows[fila].Tag = paciente;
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
            try
            {
                var estadisticas = repositorio.ObtenerEstadisticas();
                lblTotal.Text = $"Total: {estadisticas.GetValueOrDefault("Total", 0)}";
                lblActivos.Text = $"Activos: {estadisticas.GetValueOrDefault("Activos", 0)}";
            }
            catch (Exception ex)
            {
                lblTotal.Text = "Total: Error";
                lblActivos.Text = "Activos: Error";
                System.Diagnostics.Debug.WriteLine($"Error en estadísticas: {ex.Message}");
            }
        }
        
        // Event handlers
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            pacienteSeleccionado = null;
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
                
                var paciente = CrearPacienteDesdeFormulario();
                if (repositorio.Guardar(paciente))
                {
                    MessageBox.Show("Paciente guardado exitosamente.", 
                                  "Éxito", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Information);
                    
                    CargarDatos();
                    LimpiarFormulario();
                    btnGuardar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("No se pudo guardar el paciente.", 
                                  "Error", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Error);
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
                if (pacienteSeleccionado == null) return;
                
                if (!ValidarDatos()) return;
                
                ActualizarPacienteDesdeFormulario(pacienteSeleccionado);
                if (repositorio.Guardar(pacienteSeleccionado))
                {
                    MessageBox.Show("Paciente actualizado exitosamente.", 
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
                    MessageBox.Show("No se pudo actualizar el paciente.", 
                                  "Error", 
                                  MessageBoxButtons.OK, 
                                  MessageBoxIcon.Error);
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
                if (pacienteSeleccionado == null) return;
                
                if (MessageBox.Show($"¿Ésta seguro de eliminar al paciente {pacienteSeleccionado.Nombre} {pacienteSeleccionado.Apellido}?", 
                                  "Confirmar eliminación", 
                                  MessageBoxButtons.YesNo, 
                                  MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (repositorio.Eliminar(pacienteSeleccionado.Id))
                    {
                        MessageBox.Show("Paciente eliminado exitosamente.", 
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
                        MessageBox.Show("No se pudo eliminar el paciente.", 
                                      "Error", 
                                      MessageBoxButtons.OK, 
                                      MessageBoxIcon.Error);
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
        
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            var formBusqueda = new FormBusquedaPacientes(repositorio);
            if (formBusqueda.ShowDialog() == DialogResult.OK && formBusqueda.PacienteSeleccionado != null)
            {
                CargarPacienteEnFormulario(formBusqueda.PacienteSeleccionado);
                pacienteSeleccionado = formBusqueda.PacienteSeleccionado;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
        
        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            pacienteSeleccionado = null;
            btnGuardar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }
        
        private void DgvPacientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPacientes.SelectedRows.Count > 0)
            {
                var paciente = dgvPacientes.SelectedRows[0].Tag as Paciente;
                if (paciente != null)
                {
                    CargarPacienteEnFormulario(paciente);
                    pacienteSeleccionado = paciente;
                    btnEditar.Enabled = true;
                    btnEliminar.Enabled = true;
                }
            }
        }
        
        private void TxtNumerico_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, backspace y delete
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        
        private void TxtCampo_TextChanged(object sender, EventArgs e)
        {
            // Habilitar botón guardar si hay datos básicos
            btnGuardar.Enabled = !string.IsNullOrEmpty(txtNombre.Text) && 
                               !string.IsNullOrEmpty(txtApellido.Text) && 
                               !string.IsNullOrEmpty(txtCedula.Text) &&
                               cmbTipoSangre.SelectedIndex != -1;
        }
        
        private void CmbTipoSangre_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Restaurar color normal cuando se selecciona un tipo de sangre
            if (cmbTipoSangre.SelectedIndex != -1)
            {
                cmbTipoSangre.BackColor = SystemColors.Window;
            }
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
            
            if (cmbTipoSangre.SelectedIndex == -1 || string.IsNullOrEmpty(cmbTipoSangre.Text))
            {
                MessageBox.Show("Debe seleccionar un tipo de sangre.\n\nEste campo es obligatorio para identificar correctamente al paciente.", 
                              "Validación - Tipo de Sangre Requerido", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Warning);
                cmbTipoSangre.Focus();
                // Destacar visualmente el campo requerido
                cmbTipoSangre.BackColor = Color.LightYellow;
                return false;
            }
            
            return true;
        }
        
        private Paciente CrearPacienteDesdeFormulario()
        {
            return new Paciente
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                FechaNacimiento = dtpFechaNacimiento.Value,
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Genero = cmbGenero.Text,
                EstadoCivil = cmbEstadoCivil.Text,
                NumeroSeguroSocial = txtSeguroSocial.Text.Trim(),
                TipoSangre = cmbTipoSangre.Text,
                ContactoEmergencia = txtContactoEmergencia.Text.Trim(),
                TelefonoEmergencia = txtTelefonoEmergencia.Text.Trim(),
                Alergias = txtAlergias.Text.Trim(),
                FechaRegistro = dtpFechaRegistro.Value,
                EstaActivo = chkEstaActivo.Checked
            };
        }
        
        private void ActualizarPacienteDesdeFormulario(Paciente paciente)
        {
            paciente.Nombre = txtNombre.Text.Trim();
            paciente.Apellido = txtApellido.Text.Trim();
            paciente.Cedula = txtCedula.Text.Trim();
            paciente.FechaNacimiento = dtpFechaNacimiento.Value;
            paciente.Telefono = txtTelefono.Text.Trim();
            paciente.Email = txtEmail.Text.Trim();
            paciente.Direccion = txtDireccion.Text.Trim();
            paciente.Genero = cmbGenero.Text;
            paciente.EstadoCivil = cmbEstadoCivil.Text;
            paciente.NumeroSeguroSocial = txtSeguroSocial.Text.Trim();
            paciente.TipoSangre = cmbTipoSangre.Text;
            paciente.ContactoEmergencia = txtContactoEmergencia.Text.Trim();
            paciente.TelefonoEmergencia = txtTelefonoEmergencia.Text.Trim();
            paciente.Alergias = txtAlergias.Text.Trim();
            paciente.FechaRegistro = dtpFechaRegistro.Value;
            paciente.EstaActivo = chkEstaActivo.Checked;
        }
        
        private void CargarPacienteEnFormulario(Paciente paciente)
        {
            txtId.Text = paciente.Id.ToString();
            txtNombre.Text = paciente.Nombre;
            txtApellido.Text = paciente.Apellido;
            txtCedula.Text = paciente.Cedula;
            dtpFechaNacimiento.Value = paciente.FechaNacimiento;
            txtTelefono.Text = paciente.Telefono;
            txtEmail.Text = paciente.Email;
            txtDireccion.Text = paciente.Direccion;
            cmbGenero.Text = paciente.Genero;
            cmbEstadoCivil.Text = paciente.EstadoCivil;
            txtSeguroSocial.Text = paciente.NumeroSeguroSocial;
            cmbTipoSangre.Text = paciente.TipoSangre;
            txtContactoEmergencia.Text = paciente.ContactoEmergencia;
            txtTelefonoEmergencia.Text = paciente.TelefonoEmergencia;
            txtAlergias.Text = paciente.Alergias;
            dtpFechaRegistro.Value = paciente.FechaRegistro;
            chkEstaActivo.Checked = paciente.EstaActivo;
        }
        
        private void LimpiarFormulario()
        {
            // Control de sentencia - limpiar todos los campos
            foreach (Control control in grpDatos.Controls)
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
            chkEstaActivo.Checked = true;
            dtpFechaRegistro.Value = DateTime.Today;
        }
    }
}