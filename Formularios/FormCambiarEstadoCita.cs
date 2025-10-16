using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario para cambiar el estado de una cita médica
    /// </summary>
    public partial class FormCambiarEstadoCita : Form
    {
        private Cita cita;
        private ComboBox cmbNuevoEstado;
        private Button btnAceptar, btnCancelar;
        private Label lblInfoCita, lblInstrucciones;
        
        public EstadoCita NuevoEstado { get; private set; }
        
        public FormCambiarEstadoCita(Cita citaAEditar)
        {
            cita = citaAEditar ?? throw new ArgumentNullException(nameof(citaAEditar));
            InitializeComponent();
            ConfigurarFormulario();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Cambiar Estado de Cita";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            
            CrearControles();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // Información de la cita
            lblInfoCita = new Label
            {
                Text = $"Cita: {cita.FechaHora:dd/MM/yyyy HH:mm}\n" +
                       $"Paciente: {cita.Paciente?.ObtenerNombreCompleto()}\n" +
                       $"Médico: Dr. {cita.Medico?.ObtenerNombreCompleto()}\n" +
                       $"Estado actual: {cita.Estado}",
                Location = new Point(20, 20),
                Size = new Size(400, 80),
                Font = new Font("Arial", 9),
                BackColor = Color.AliceBlue,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };
            
            // Instrucciones
            lblInstrucciones = new Label
            {
                Text = "Seleccione el nuevo estado para esta cita:",
                Location = new Point(20, 120),
                Size = new Size(300, 20),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // ComboBox para nuevo estado
            cmbNuevoEstado = new ComboBox
            {
                Location = new Point(20, 150),
                Size = new Size(200, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Arial", 9)
            };
            
            // Agregar estados válidos según el estado actual
            CargarEstadosValidos();
            
            // Botones
            btnAceptar = new Button
            {
                Text = "Aceptar",
                Location = new Point(250, 200),
                Size = new Size(80, 35),
                BackColor = Color.LightGreen,
                Font = new Font("Arial", 9, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            btnAceptar.Click += BtnAceptar_Click;
            
            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(340, 200),
                Size = new Size(80, 35),
                BackColor = Color.LightCoral,
                Font = new Font("Arial", 9, FontStyle.Bold),
                DialogResult = DialogResult.Cancel
            };
            
            // Agregar controles al formulario
            this.Controls.AddRange(new Control[] 
            { 
                lblInfoCita, lblInstrucciones, cmbNuevoEstado, 
                btnAceptar, btnCancelar 
            });
        }
        
        private void CargarEstadosValidos()
        {
            cmbNuevoEstado.Items.Clear();
            
            // Agregar estados válidos según transiciones lógicas
            switch (cita.Estado)
            {
                case EstadoCita.Programada:
                    cmbNuevoEstado.Items.Add(EstadoCita.Confirmada);
                    cmbNuevoEstado.Items.Add(EstadoCita.Cancelada);
                    break;
                    
                case EstadoCita.Confirmada:
                    cmbNuevoEstado.Items.Add(EstadoCita.Completada);
                    cmbNuevoEstado.Items.Add(EstadoCita.Cancelada);
                    break;
                    
                case EstadoCita.Completada:
                    // Una cita completada generalmente no debería cambiar
                    cmbNuevoEstado.Items.Add("No se puede cambiar - Cita ya completada");
                    cmbNuevoEstado.Enabled = false;
                    btnAceptar.Enabled = false;
                    break;
                    
                case EstadoCita.Cancelada:
                    // Permitir reprogramar una cita cancelada
                    cmbNuevoEstado.Items.Add(EstadoCita.Programada);
                    break;
            }
            
            if (cmbNuevoEstado.Items.Count > 0 && cmbNuevoEstado.Enabled)
            {
                cmbNuevoEstado.SelectedIndex = 0;
            }
        }
        
        private void ConfigurarFormulario()
        {
            // Configurar validaciones
            cmbNuevoEstado.SelectedIndexChanged += (s, e) =>
            {
                btnAceptar.Enabled = cmbNuevoEstado.SelectedIndex >= 0 && 
                                   cmbNuevoEstado.SelectedItem is EstadoCita;
            };
        }
        
        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            if (cmbNuevoEstado.SelectedItem is EstadoCita estado)
            {
                NuevoEstado = estado;
                
                // Validar que el cambio sea lógico
                if (ValidarCambioEstado(cita.Estado, estado))
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Transición de estado no válida.",
                                  "Error de validación",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Seleccione un estado válido.",
                              "Estado requerido",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }
        
        private bool ValidarCambioEstado(EstadoCita estadoActual, EstadoCita nuevoEstado)
        {
            // Implementar lógica de validación de transiciones
            switch (estadoActual)
            {
                case EstadoCita.Programada:
                    return nuevoEstado == EstadoCita.Confirmada || 
                           nuevoEstado == EstadoCita.Cancelada;
                           
                case EstadoCita.Confirmada:
                    return nuevoEstado == EstadoCita.Completada || 
                           nuevoEstado == EstadoCita.Cancelada;
                    
                case EstadoCita.Cancelada:
                    return nuevoEstado == EstadoCita.Programada;
                    
                case EstadoCita.Completada:
                    return false; // No se puede cambiar una cita completada
                    
                default:
                    return false;
            }
        }
    }
}