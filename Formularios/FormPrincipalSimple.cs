using System;
using System.Drawing;
using System.Windows.Forms;
using SistemaHospitalario.Formularios;
using SistemaHospitalario.Servicios;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario
{
    /// <summary>
    /// Formulario principal simplificado para demostración
    /// </summary>
    public partial class FormPrincipalSimple : Form
    {
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        // private ToolStrip toolStrip; // eliminado - no utilizado
        
        // Repositorios para los formularios
        private RepositorioPaciente repositorioPacientes;
        private RepositorioMedico repositorioMedicos;
        private RepositorioEspecialidad repositorioEspecialidades;
        
        public FormPrincipalSimple()
        {
            // Inicializar repositorios
            repositorioPacientes = new RepositorioPaciente();
            repositorioMedicos = new RepositorioMedico();
            repositorioEspecialidades = new RepositorioEspecialidad();
            
            InitializeComponent();
            ConfigurarFormulario();
            
            // Aplicar configuración del sistema al cargar
            this.Load += FormPrincipalSimple_Load;
        }
        
        private void FormPrincipalSimple_Load(object sender, EventArgs e)
        {
            // Aplicar configuración guardada al formulario principal
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(this);
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración del formulario
            this.Text = "Sistema Hospitalario - UNIDEP POO";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;
            
            CrearMenu();
            CrearStatusStrip();
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        
        private void CrearMenu()
        {
            menuStrip = new MenuStrip();
            
            // Menú Archivo
            var menuArchivo = new ToolStripMenuItem("Archivo");
            menuArchivo.DropDownItems.Add(new ToolStripMenuItem("Salir", null, (s, e) => Application.Exit()));
            
            // Menú Gestión
            var menuGestion = new ToolStripMenuItem("Gestión");
            menuGestion.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Pacientes", null, AbrirGestionPacientes),
                new ToolStripMenuItem("Médicos", null, AbrirGestionMedicos),
                new ToolStripMenuItem("Especialidades", null, AbrirGestionEspecialidades),
                new ToolStripMenuItem("Inventario", null, AbrirInventario)
            });
            
            // Menú Citas
            var menuCitas = new ToolStripMenuItem("Citas");
            menuCitas.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Nueva Cita", null, AbrirNuevaCita),
                new ToolStripMenuItem("Buscar Pacientes", null, AbrirBusquedaPacientes)
            });
            
            // Menú Reportes
            var menuReportes = new ToolStripMenuItem("Reportes");
            menuReportes.DropDownItems.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Generar Reportes", null, AbrirReportes),
                new ToolStripMenuItem("Facturación", null, AbrirFacturacion)
            });
            
            // Menú Configuración
            var menuConfiguracion = new ToolStripMenuItem("Configuración");
            menuConfiguracion.DropDownItems.Add(new ToolStripMenuItem("Sistema", null, AbrirConfiguracion));
            
            menuStrip.Items.AddRange(new[] { menuArchivo, menuGestion, menuCitas, menuReportes, menuConfiguracion });
            
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }
        
        private void CrearStatusStrip()
        {
            statusStrip = new StatusStrip();
            
            var lblEstado = new ToolStripStatusLabel("Sistema listo")
            {
                Spring = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            
            var lblUsuario = new ToolStripStatusLabel("Usuario: Administrador");
            var lblFecha = new ToolStripStatusLabel($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}");
            
            statusStrip.Items.AddRange(new ToolStripItem[] { lblEstado, lblUsuario, lblFecha });
            
            this.Controls.Add(statusStrip);
        }
        
        private void ConfigurarFormulario()
        {
            // Configurar fondo del MDI
            this.BackColor = Color.LightGray;
        }
        
        // Event handlers para abrir formularios
        private void AbrirGestionPacientes(object sender, EventArgs e)
        {
            var form = new FormGestionPacientes(repositorioPacientes);
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirGestionMedicos(object sender, EventArgs e)
        {
            var form = new FormGestionMedicos(repositorioMedicos);
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirGestionEspecialidades(object sender, EventArgs e)
        {
            var form = new FormGestionEspecialidades();
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirInventario(object sender, EventArgs e)
        {
            var form = new FormInventario();
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirNuevaCita(object sender, EventArgs e)
        {
            var form = new FormCitas(repositorioPacientes, repositorioMedicos);
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirBusquedaPacientes(object sender, EventArgs e)
        {
            var form = new FormBusquedaPacientes(repositorioPacientes);
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirReportes(object sender, EventArgs e)
        {
            var form = new FormReportes();
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirFacturacion(object sender, EventArgs e)
        {
            var form = new FormFacturacion(repositorioPacientes, repositorioMedicos);
            form.MdiParent = this;
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            form.Show();
        }
        
        private void AbrirConfiguracion(object sender, EventArgs e)
        {
            var form = new FormConfiguracion();
            AplicadorConfiguracion.AplicarConfiguracionAFormulario(form);
            
            // Si se acepta la configuración, actualizar todos los formularios
            if (form.ShowDialog() == DialogResult.OK)
            {
                // La configuración ya se aplica automáticamente en el FormConfiguracion
                // No es necesario hacer nada más aquí
            }
        }
    }
}