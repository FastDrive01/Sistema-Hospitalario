using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Repositorios;

namespace SistemaHospitalario.Formularios
{
    /// <summary>
    /// Formulario de gestión de inventario médico
    /// Requisito: 10+ formularios con controles diversos
    /// </summary>
    public partial class FormInventario : Form
    {
        // Repositorio para acceso a datos
        private RepositorioInventario repositorio;
        
        // Controles del formulario - Requisito: diversos controles
        private SplitContainer splitContainer;
        private TabControl tabInventario;
        private TabPage tabArticulos, tabMovimientos; // tabReportes, tabAlertas eliminadas
        
        // Controles para gestión de artículos
        private DataGridView dgvArticulos;
        private TextBox txtCodigoArticulo, txtNombreArticulo, txtDescripcion;
        private TextBox txtBuscar; // Variable faltante añadida
        private ComboBox cmbCategoria, cmbProveedor, cmbUnidadMedida, cmbCategoriaFiltro;
        private NumericUpDown numCantidadMinima, numCantidadActual, numPrecioCosto, numPrecioVenta;
        private DateTimePicker dtpFechaVencimiento, dtpFechaIngreso;
        private CheckBox chkRequiereReceta, chkControlado, chkActivo;
        private Button btnNuevoArticulo, btnGuardarArticulo, btnEliminarArticulo, btnBuscar;
        
        // Controles para movimientos
        private DataGridView dgvMovimientos;
        private ComboBox cmbTipoMovimiento, cmbArticuloMovimiento;
        private NumericUpDown numCantidadMovimiento;
        private TextBox txtObservacionesMovimiento, txtUsuarioMovimiento;
        private DateTimePicker dtpFechaMovimiento;
        private Button btnRegistrarMovimiento, btnCancelarMovimiento;
        
        // Controles para reportes y alertas eliminados
        
        // Controles adicionales
        private GroupBox grpFiltros, grpInformacion, grpAcciones; // grpConfigAlertas eliminado
        private Panel pnlEstadisticas; // pnlBusqueda eliminado - no utilizado
        private Label lblTotalArticulos, lblValorInventario, lblArticulosVencidos, lblStockBajo;
        private ToolTip tooltipInventario;
        private ContextMenuStrip contextMenuArticulos;
        
        public FormInventario()
        {
            repositorio = new RepositorioInventario();
            InitializeComponent();
            ConfigurarFormulario();
            CargarDatos();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Configuración básica del formulario
            this.Text = "Gestión de Inventario Médico";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(1400, 900);
            
            CrearControles();
            ConfigurarLayout();
            AsignarEventos();
            
            this.ResumeLayout(false);
        }
        
        private void CrearControles()
        {
            // SplitContainer principal
            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 550
            };
            
            // TabControl principal
            tabInventario = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Arial", 9, FontStyle.Regular)
            };
            
            // Pestañas
            tabArticulos = new TabPage("Artículos");
            tabMovimientos = new TabPage("Movimientos");
            
            tabInventario.TabPages.AddRange(new[] { tabArticulos, tabMovimientos });
            
            // Crear contenido de cada pestaña
            CrearTabArticulos();
            CrearTabMovimientos();
            
            // Panel de estadísticas en la parte inferior
            CrearPanelEstadisticas();
            
            splitContainer.Panel1.Controls.Add(tabInventario);
            splitContainer.Panel2.Controls.Add(pnlEstadisticas);
            
            this.Controls.Add(splitContainer);
        }
        
        private void CrearTabArticulos()
        {
            var splitArticulos = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 750
            };
            
            // Panel izquierdo - Lista de artículos
            var pnlListaArticulos = new Panel { Dock = DockStyle.Fill };
            
            // Filtros de búsqueda - Mejor diseño
            grpFiltros = new GroupBox
            {
                Text = "Filtros de Búsqueda",
                Location = new Point(15, 15),
                Size = new Size(710, 90),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            txtBuscar = new TextBox { Location = new Point(80, 25), Size = new Size(180, 25) };
            cmbCategoriaFiltro = new ComboBox 
            { 
                Location = new Point(350, 25), 
                Size = new Size(130, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategoriaFiltro.Items.AddRange(new[] 
            { 
                "Todas", "Medicamentos", "Insumos Médicos", "Equipos", "Material Quirúrgico",
                "Reactivos", "Consumibles", "Otros"
            });
            
            var chkSoloStockBajo = new CheckBox
            {
                Text = "Solo stock bajo",
                Location = new Point(80, 50),
                Size = new Size(130, 25)
            };
            
            btnBuscar = new Button
            {
                Text = "Buscar",
                Location = new Point(500, 25),
                Size = new Size(80, 25),
                BackColor = Color.LightBlue
            };
            
            var btnLimpiar = new Button
            {
                Text = "Limpiar",
                Location = new Point(590, 25),
                Size = new Size(80, 25),
                BackColor = Color.LightGray
            };
            
            var lblBuscar = new Label { Text = "Buscar:", Location = new Point(20, 28), Size = new Size(50, 20) };
            var lblCategoria = new Label { Text = "Categoría:", Location = new Point(280, 28), Size = new Size(60, 20) };
            
            grpFiltros.Controls.AddRange(new Control[]
            {
                lblBuscar, txtBuscar, lblCategoria, cmbCategoriaFiltro, chkSoloStockBajo, btnBuscar, btnLimpiar
            });
            
            // DataGridView de artículos - Mejor tamaño
            dgvArticulos = new DataGridView
            {
                Location = new Point(15, 115),
                Size = new Size(710, 460),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Arial", 9),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.LightGray }
            };
            
            ConfigurarColumnasArticulos();
            
            pnlListaArticulos.Controls.AddRange(new Control[] { grpFiltros, dgvArticulos });
            
            // Panel derecho - Detalles del artículo - Mejorado
            var pnlDetalleArticulo = new Panel { Dock = DockStyle.Fill, BackColor = Color.WhiteSmoke };
            
            grpInformacion = new GroupBox
            {
                Text = "Información del Artículo",
                Location = new Point(15, 15),
                Size = new Size(580, 550),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            // Controles de información del artículo - Mejor distribución
            txtCodigoArticulo = new TextBox { Location = new Point(120, 30), Size = new Size(130, 25) };
            txtNombreArticulo = new TextBox { Location = new Point(120, 65), Size = new Size(420, 25) };
            txtDescripcion = new TextBox 
            { 
                Location = new Point(120, 100), 
                Size = new Size(420, 70),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            
            cmbCategoria = new ComboBox
            {
                Location = new Point(120, 185),
                Size = new Size(170, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbCategoria.Items.AddRange(new[] 
            { 
                "Medicamentos", "Insumos Médicos", "Equipos", "Material Quirúrgico",
                "Reactivos", "Consumibles", "Otros"
            });
            
            cmbProveedor = new ComboBox
            {
                Location = new Point(370, 185),
                Size = new Size(170, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProveedor.Items.AddRange(new[] 
            { 
                "Proveedor 1", "Proveedor 2", "Proveedor 3", "Otros"
            });
            
            cmbUnidadMedida = new ComboBox
            {
                Location = new Point(120, 220),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbUnidadMedida.Items.AddRange(new[] 
            { 
                "Unidad", "Caja", "Frasco", "Ampolla", "Vial", "ml", "mg", "g", "Kg"
            });
            
            // Eliminar duplicación - ya están definidos arriba
            
            // Controles numéricos - mejor distribuidos
            numCantidadMinima = new NumericUpDown
            {
                Location = new Point(120, 260),
                Size = new Size(80, 25),
                Minimum = 0,
                Maximum = 10000
            };
            
            numCantidadActual = new NumericUpDown
            {
                Location = new Point(270, 260),
                Size = new Size(80, 25),
                Minimum = 0,
                Maximum = 100000
            };
            
            numPrecioCosto = new NumericUpDown
            {
                Location = new Point(120, 295),
                Size = new Size(100, 25),
                DecimalPlaces = 2,
                Maximum = 999999.99m
            };
            
            numPrecioVenta = new NumericUpDown
            {
                Location = new Point(270, 295),
                Size = new Size(100, 25),
                DecimalPlaces = 2,
                Maximum = 999999.99m
            };
            
            // DateTimePickers - mejor ubicados
            dtpFechaIngreso = new DateTimePicker
            {
                Location = new Point(120, 330),
                Size = new Size(130, 25)
            };
            
            dtpFechaVencimiento = new DateTimePicker
            {
                Location = new Point(270, 330),
                Size = new Size(130, 25)
            };
            
            // CheckBoxes - mejor organizados
            chkRequiereReceta = new CheckBox
            {
                Text = "Requiere receta",
                Location = new Point(120, 365),
                Size = new Size(130, 25)
            };
            
            chkControlado = new CheckBox
            {
                Text = "Controlado",
                Location = new Point(270, 365),
                Size = new Size(100, 25)
            };
            
            chkActivo = new CheckBox
            {
                Text = "Activo",
                Location = new Point(400, 365),
                Size = new Size(70, 25),
                Checked = true
            };
            
            // Labels - actualizados con nuevas posiciones
            var labelsArticulo = new[]
            {
                new Label { Text = "Código:", Location = new Point(25, 33), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Nombre:", Location = new Point(25, 68), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Descripción:", Location = new Point(25, 103), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Categoría:", Location = new Point(25, 188), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Proveedor:", Location = new Point(310, 188), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Unidad Medida:", Location = new Point(25, 223), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Cant. Mínima:", Location = new Point(25, 263), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Cant. Actual:", Location = new Point(210, 263), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Precio Costo:", Location = new Point(25, 298), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "Precio Venta:", Location = new Point(210, 298), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Ingreso:", Location = new Point(25, 333), Size = new Size(90, 23), Font = new Font("Arial", 9, FontStyle.Bold) },
                new Label { Text = "F. Vencimiento:", Location = new Point(210, 333), Size = new Size(100, 23), Font = new Font("Arial", 9, FontStyle.Bold) }
            };
            
            grpInformacion.Controls.AddRange(labelsArticulo);
            grpInformacion.Controls.AddRange(new Control[]
            {
                txtCodigoArticulo, txtNombreArticulo, txtDescripcion,
                cmbCategoria, cmbProveedor, cmbUnidadMedida,
                numCantidadMinima, numCantidadActual, numPrecioCosto, numPrecioVenta,
                dtpFechaIngreso, dtpFechaVencimiento,
                chkRequiereReceta, chkControlado, chkActivo
            });
            
            // Botones de acción
            grpAcciones = new GroupBox
            {
                Text = "Acciones",
                Location = new Point(10, 470),
                Size = new Size(480, 60),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            btnNuevoArticulo = new Button
            {
                Text = "Nuevo",
                Location = new Point(20, 25),
                Size = new Size(80, 30),
                BackColor = Color.LightGreen
            };
            
            btnGuardarArticulo = new Button
            {
                Text = "Guardar",
                Location = new Point(110, 25),
                Size = new Size(80, 30),
                BackColor = Color.LightBlue
            };
            
            btnEliminarArticulo = new Button
            {
                Text = "Eliminar",
                Location = new Point(200, 25),
                Size = new Size(80, 30),
                BackColor = Color.LightCoral
            };
            
            var btnActualizarStock = new Button
            {
                Text = "Actualizar Stock",
                Location = new Point(290, 25),
                Size = new Size(120, 30),
                BackColor = Color.LightYellow
            };
            
            grpAcciones.Controls.AddRange(new Control[]
            {
                btnNuevoArticulo, btnGuardarArticulo, btnEliminarArticulo, btnActualizarStock
            });
            
            pnlDetalleArticulo.Controls.AddRange(new Control[] { grpInformacion, grpAcciones });
            
            splitArticulos.Panel1.Controls.Add(pnlListaArticulos);
            splitArticulos.Panel2.Controls.Add(pnlDetalleArticulo);
            tabArticulos.Controls.Add(splitArticulos);
        }
        
        private void CrearTabMovimientos()
        {
            var splitMovimientos = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 200
            };
            
            // Panel superior - Registro de movimientos
            var pnlRegistroMovimiento = new Panel { Dock = DockStyle.Fill };
            
            var grpMovimiento = new GroupBox
            {
                Text = "Registrar Movimiento",
                Location = new Point(10, 10),
                Size = new Size(900, 170),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            
            cmbTipoMovimiento = new ComboBox
            {
                Location = new Point(120, 30),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTipoMovimiento.Items.AddRange(new[] { "Entrada", "Salida", "Ajuste", "Transferencia", "Vencimiento" });
            
            cmbArticuloMovimiento = new ComboBox
            {
                Location = new Point(350, 30),
                Size = new Size(300, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            
            numCantidadMovimiento = new NumericUpDown
            {
                Location = new Point(120, 65),
                Size = new Size(100, 25),
                Minimum = 1,
                Maximum = 10000
            };
            
            dtpFechaMovimiento = new DateTimePicker
            {
                Location = new Point(350, 65),
                Size = new Size(150, 25)
            };
            
            txtUsuarioMovimiento = new TextBox
            {
                Location = new Point(120, 100),
                Size = new Size(200, 25),
                Text = "Usuario_Actual"
            };
            
            txtObservacionesMovimiento = new TextBox
            {
                Location = new Point(350, 100),
                Size = new Size(300, 25)
            };
            
            btnRegistrarMovimiento = new Button
            {
                Text = "Registrar",
                Location = new Point(700, 30),
                Size = new Size(100, 30),
                BackColor = Color.LightGreen
            };
            
            btnCancelarMovimiento = new Button
            {
                Text = "Cancelar",
                Location = new Point(700, 70),
                Size = new Size(100, 30),
                BackColor = Color.LightCoral
            };
            
            var labelsMovimiento = new[]
            {
                new Label { Text = "Tipo Movimiento:", Location = new Point(20, 33), Size = new Size(90, 20) },
                new Label { Text = "Artículo:", Location = new Point(280, 33), Size = new Size(60, 20) },
                new Label { Text = "Cantidad:", Location = new Point(20, 68), Size = new Size(90, 20) },
                new Label { Text = "Fecha:", Location = new Point(280, 68), Size = new Size(60, 20) },
                new Label { Text = "Usuario:", Location = new Point(20, 103), Size = new Size(90, 20) },
                new Label { Text = "Observaciones:", Location = new Point(280, 103), Size = new Size(90, 20) }
            };
            
            grpMovimiento.Controls.AddRange(labelsMovimiento);
            grpMovimiento.Controls.AddRange(new Control[]
            {
                cmbTipoMovimiento, cmbArticuloMovimiento, numCantidadMovimiento,
                dtpFechaMovimiento, txtUsuarioMovimiento, txtObservacionesMovimiento,
                btnRegistrarMovimiento, btnCancelarMovimiento
            });
            
            pnlRegistroMovimiento.Controls.Add(grpMovimiento);
            
            // Panel inferior - Lista de movimientos
            var pnlListaMovimientos = new Panel { Dock = DockStyle.Fill };
            
            dgvMovimientos = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(900, 350),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Font = new Font("Arial", 8)
            };
            
            ConfigurarColumnasMovimientos();
            
            pnlListaMovimientos.Controls.Add(dgvMovimientos);
            
            splitMovimientos.Panel1.Controls.Add(pnlRegistroMovimiento);
            splitMovimientos.Panel2.Controls.Add(pnlListaMovimientos);
            tabMovimientos.Controls.Add(splitMovimientos);
        }
        
        // Métodos CrearTabReportes y CrearTabAlertas eliminados
        
        private void CrearPanelEstadisticas()
        {
            pnlEstadisticas = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightGray,
                BorderStyle = BorderStyle.FixedSingle
            };
            
            var lblTituloEstadisticas = new Label
            {
                Text = "Estadísticas del Inventario",
                Location = new Point(10, 10),
                Size = new Size(200, 25),
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            
            // Estadísticas principales
            lblTotalArticulos = new Label
            {
                Text = "Total Artículos: 0",
                Location = new Point(20, 45),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblValorInventario = new Label
            {
                Text = "Valor Inventario: $0.00",
                Location = new Point(180, 45),
                Size = new Size(180, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightGreen,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblArticulosVencidos = new Label
            {
                Text = "Artículos Vencidos: 0",
                Location = new Point(370, 45),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightCoral,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            lblStockBajo = new Label
            {
                Text = "Stock Bajo: 0",
                Location = new Point(530, 45),
                Size = new Size(120, 20),
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.LightYellow,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = ContentAlignment.MiddleCenter
            };
            
            // Barra de progreso de ocupación
            var lblOcupacion = new Label
            {
                Text = "Ocupación del Almacén:",
                Location = new Point(20, 80),
                Size = new Size(150, 20),
                Font = new Font("Arial", 9)
            };
            
            var pbOcupacionAlmacen = new ProgressBar
            {
                Location = new Point(180, 80),
                Size = new Size(300, 20),
                Value = 65
            };
            
            var lblPorcentajeOcupacion = new Label
            {
                Text = "65%",
                Location = new Point(490, 80),
                Size = new Size(40, 20),
                Font = new Font("Arial", 9, FontStyle.Bold)
            };
            
            pnlEstadisticas.Controls.AddRange(new Control[]
            {
                lblTituloEstadisticas, lblTotalArticulos, lblValorInventario,
                lblArticulosVencidos, lblStockBajo, lblOcupacion,
                pbOcupacionAlmacen, lblPorcentajeOcupacion
            });
        }
        
        private void ConfigurarColumnasArticulos()
        {
            dgvArticulos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Codigo", HeaderText = "Código", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Nombre", HeaderText = "Nombre", Width = 200 },
                new DataGridViewTextBoxColumn { Name = "Categoria", HeaderText = "Categoría", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Minimo", HeaderText = "Mínimo", Width = 70 },
                new DataGridViewTextBoxColumn { Name = "Precio", HeaderText = "Precio", Width = 80 },
                new DataGridViewCheckBoxColumn { Name = "Activo", HeaderText = "Activo", Width = 60 }
            });
        }
        
        private void ConfigurarColumnasMovimientos()
        {
            dgvMovimientos.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { Name = "Fecha", HeaderText = "Fecha", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Tipo", HeaderText = "Tipo", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Articulo", HeaderText = "Artículo", Width = 200 },
                new DataGridViewTextBoxColumn { Name = "Cantidad", HeaderText = "Cantidad", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Usuario", HeaderText = "Usuario", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Observaciones", HeaderText = "Observaciones", Width = 200 }
            });
        }
        
        private void ConfigurarLayout()
        {
            // ToolTip
            tooltipInventario = new ToolTip();
            tooltipInventario.SetToolTip(numCantidadMinima, "Cantidad mínima requerida en stock");
            tooltipInventario.SetToolTip(chkRequiereReceta, "Indica si el medicamento requiere receta médica");
            // tooltipInventario para alertas eliminado
            
            // ContextMenu para artículos
            contextMenuArticulos = new ContextMenuStrip();
            contextMenuArticulos.Items.AddRange(new ToolStripItem[]
            {
                new ToolStripMenuItem("Ver Detalles"),
                new ToolStripMenuItem("Editar"),
                new ToolStripSeparator(),
                new ToolStripMenuItem("Eliminar"),
                new ToolStripMenuItem("Duplicar")
            });
            
            dgvArticulos.ContextMenuStrip = contextMenuArticulos;
        }
        
        private void ConfigurarFormulario()
        {
            // Configuración inicial del formulario
        }
        
        private void AsignarEventos()
        {
            // Eventos de botones principales
            btnNuevoArticulo.Click += BtnNuevoArticulo_Click;
            btnGuardarArticulo.Click += BtnGuardarArticulo_Click;
            btnEliminarArticulo.Click += BtnEliminarArticulo_Click;
            btnBuscar.Click += BtnBuscar_Click;
            
            // Eventos de movimientos
            btnRegistrarMovimiento.Click += BtnRegistrarMovimiento_Click;
            btnCancelarMovimiento.Click += BtnCancelarMovimiento_Click;
            
            // Eventos de reportes y alertas eliminados
            
            // Eventos de DataGridView
            dgvArticulos.SelectionChanged += DgvArticulos_SelectionChanged;
            dgvArticulos.CellDoubleClick += DgvArticulos_CellDoubleClick;
            
            // Eventos de cambio en controles
            // Eventos cmbPeriodoReporte y tvReportes eliminados
        }
        
        private void CargarDatos()
        {
            CargarArticulosMuestra();
            CargarMovimientosMuestra();
            ActualizarEstadisticas();
        }
        
        private void CargarArticulosMuestra()
        {
            try
            {
                // Cargar artículos desde la base de datos
                var articulos = repositorio.ObtenerTodos();
                
                dgvArticulos.Rows.Clear();
                
                foreach (var articulo in articulos)
                {
                    dgvArticulos.Rows.Add(
                        articulo.CodigoArticulo, 
                        articulo.Nombre, 
                        articulo.Categoria, 
                        articulo.CantidadActual, 
                        articulo.CantidadMinima, 
                        articulo.PrecioCosto.ToString("C"), 
                        articulo.Activo
                    );
                }
                
                // Configurar artículos para combo de movimientos
                cmbArticuloMovimiento.Items.Clear();
                foreach (var articulo in articulos.Where(a => a.Activo))
                {
                    cmbArticuloMovimiento.Items.Add($"{articulo.CodigoArticulo} - {articulo.Nombre}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar artículos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void CargarMovimientosMuestra()
        {
            // Simular movimientos
            var movimientos = new[]
            {
                new { Fecha = "2024-03-20", Tipo = "Entrada", Articulo = "Paracetamol 500mg", Cantidad = 100, Usuario = "Admin", Observaciones = "Compra programada" },
                new { Fecha = "2024-03-19", Tipo = "Salida", Articulo = "Jeringas 5ml", Cantidad = 25, Usuario = "Enfermera1", Observaciones = "Suministro a sala de urgencias" },
                new { Fecha = "2024-03-18", Tipo = "Ajuste", Articulo = "Gasas Estériles", Cantidad = -5, Usuario = "Supervisor", Observaciones = "Ajuste por conteo físico" }
            };
            
            dgvMovimientos.Rows.Clear();
            foreach (var mov in movimientos)
            {
                dgvMovimientos.Rows.Add(mov.Fecha, mov.Tipo, mov.Articulo, mov.Cantidad, mov.Usuario, mov.Observaciones);
            }
        }
        
        private void ActualizarEstadisticas()
        {
            try
            {
                var estadisticas = repositorio.ObtenerEstadisticas();
                
                lblTotalArticulos.Text = $"Total Artículos: {estadisticas.GetValueOrDefault("Total", 0)}";
                lblValorInventario.Text = $"Valor Inventario: {Convert.ToDecimal(estadisticas.GetValueOrDefault("ValorTotal", 0)):C}";
                lblStockBajo.Text = $"Stock Bajo: {estadisticas.GetValueOrDefault("StockBajo", 0)}";
                
                // Contar artículos vencidos (esto requiere una consulta adicional)
                var articulos = repositorio.ObtenerTodos();
                var articulosVencidos = articulos.Count(a => a.EstaVencido());
                lblArticulosVencidos.Text = $"Artículos Vencidos: {articulosVencidos}";
            }
            catch (Exception)
            {
                // En caso de error, mostrar valores por defecto
                lblTotalArticulos.Text = $"Total Artículos: {dgvArticulos.Rows.Count}";
                lblValorInventario.Text = "Valor Inventario: $0.00";
                lblArticulosVencidos.Text = "Artículos Vencidos: 0";
                lblStockBajo.Text = "Stock Bajo: 0";
            }
        }
        
        // Event Handlers
        private void BtnNuevoArticulo_Click(object sender, EventArgs e)
        {
            LimpiarFormularioArticulo();
            txtCodigoArticulo.Focus();
        }
        
        private void BtnGuardarArticulo_Click(object sender, EventArgs e)
        {
            if (ValidarArticulo())
            {
                try
                {
                    var articulo = CrearArticuloDesdeFormulario();
                    
                    if (repositorio.Guardar(articulo))
                    {
                        MessageBox.Show("Artículo guardado exitosamente.", "Éxito", 
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarArticulosMuestra(); // Recargar datos
                        ActualizarEstadisticas();
                        LimpiarFormularioArticulo();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar artículo: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnEliminarArticulo_Click(object sender, EventArgs e)
        {
            if (dgvArticulos.SelectedRows.Count > 0)
            {
                try
                {
                    var filaSeleccionada = dgvArticulos.SelectedRows[0];
                    var codigoArticulo = filaSeleccionada.Cells[0].Value?.ToString();
                    
                    if (MessageBox.Show($"¿Está seguro de eliminar el artículo '{codigoArticulo}'?", "Confirmar",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // Encontrar el artículo por código
                        var articulos = repositorio.ObtenerTodos();
                        var articulo = articulos.FirstOrDefault(a => a.CodigoArticulo == codigoArticulo);
                        
                        if (articulo != null && repositorio.Eliminar(articulo.Id))
                        {
                            MessageBox.Show("Artículo eliminado exitosamente.", "Éxito",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CargarArticulosMuestra();
                            ActualizarEstadisticas();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar artículo: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        
        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            // Simular búsqueda
            MessageBox.Show($"Buscando: '{txtBuscar.Text}' en categoría: '{cmbCategoriaFiltro.Text}'", 
                          "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private void BtnRegistrarMovimiento_Click(object sender, EventArgs e)
        {
            if (ValidarMovimiento())
            {
                // Simular registro de movimiento
                dgvMovimientos.Rows.Insert(0, dtpFechaMovimiento.Value.ToShortDateString(),
                                         cmbTipoMovimiento.Text, cmbArticuloMovimiento.Text,
                                         numCantidadMovimiento.Value, txtUsuarioMovimiento.Text,
                                         txtObservacionesMovimiento.Text);
                
                MessageBox.Show("Movimiento registrado exitosamente.", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                LimpiarFormularioMovimiento();
                ActualizarEstadisticas();
            }
        }
        
        private void BtnCancelarMovimiento_Click(object sender, EventArgs e)
        {
            LimpiarFormularioMovimiento();
        }
        
        // Métodos de eventos de reportes y alertas eliminados
        
        private void DgvArticulos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticulos.SelectedRows.Count > 0)
            {
                var row = dgvArticulos.SelectedRows[0];
                CargarArticuloSeleccionado(row);
            }
        }
        
        private void DgvArticulos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                MessageBox.Show("Función: Abrir ventana de edición detallada del artículo.", 
                              "Edición Avanzada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        // Métodos CmbPeriodoReporte_SelectedIndexChanged y TvReportes_AfterSelect eliminados
        
        // Métodos auxiliares
        private bool ValidarArticulo()
        {
            if (string.IsNullOrEmpty(txtCodigoArticulo.Text.Trim()))
            {
                MessageBox.Show("El código del artículo es obligatorio.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCodigoArticulo.Focus();
                return false;
            }
            
            if (string.IsNullOrEmpty(txtNombreArticulo.Text.Trim()))
            {
                MessageBox.Show("El nombre del artículo es obligatorio.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreArticulo.Focus();
                return false;
            }
            
            if (cmbCategoria.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar una categoría.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoria.Focus();
                return false;
            }
            
            return true;
        }
        
        private bool ValidarMovimiento()
        {
            if (cmbTipoMovimiento.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar el tipo de movimiento.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            if (cmbArticuloMovimiento.SelectedIndex < 0)
            {
                MessageBox.Show("Debe seleccionar un artículo.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            if (numCantidadMovimiento.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            return true;
        }
        
        private void LimpiarFormularioArticulo()
        {
            txtCodigoArticulo.Clear();
            txtNombreArticulo.Clear();
            txtDescripcion.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbProveedor.SelectedIndex = -1;
            cmbUnidadMedida.SelectedIndex = -1;
            numCantidadMinima.Value = 0;
            numCantidadActual.Value = 0;
            numPrecioCosto.Value = 0;
            numPrecioVenta.Value = 0;
            dtpFechaIngreso.Value = DateTime.Now;
            dtpFechaVencimiento.Value = DateTime.Now.AddMonths(12);
            chkRequiereReceta.Checked = false;
            chkControlado.Checked = false;
            chkActivo.Checked = true;
        }
        
        private void LimpiarFormularioMovimiento()
        {
            cmbTipoMovimiento.SelectedIndex = -1;
            cmbArticuloMovimiento.SelectedIndex = -1;
            numCantidadMovimiento.Value = 1;
            txtObservacionesMovimiento.Clear();
            txtUsuarioMovimiento.Text = "Admin"; // Usuario por defecto
            dtpFechaMovimiento.Value = DateTime.Now;
        }
        
        /// <summary>
        /// Crea un objeto Inventario desde los datos del formulario
        /// </summary>
        private Inventario CrearArticuloDesdeFormulario()
        {
            var articulo = new Inventario
            {
                CodigoArticulo = txtCodigoArticulo.Text.Trim(),
                Nombre = txtNombreArticulo.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Categoria = cmbCategoria.Text,
                UnidadMedida = cmbUnidadMedida.Text,
                CantidadMinima = (int)numCantidadMinima.Value,
                CantidadActual = (int)numCantidadActual.Value,
                PrecioCosto = numPrecioCosto.Value,
                PrecioVenta = numPrecioVenta.Value,
                FechaIngreso = dtpFechaIngreso.Value,
                FechaVencimiento = dtpFechaVencimiento.Value,
                Proveedor = cmbProveedor.Text,
                RequiereReceta = chkRequiereReceta.Checked,
                Controlado = chkControlado.Checked,
                Activo = chkActivo.Checked
            };
            
            return articulo;
        }
        
        private void CargarArticuloSeleccionado(DataGridViewRow row)
        {
            txtCodigoArticulo.Text = row.Cells["Codigo"].Value?.ToString();
            txtNombreArticulo.Text = row.Cells["Nombre"].Value?.ToString();
            cmbCategoria.Text = row.Cells["Categoria"].Value?.ToString();
            numCantidadActual.Value = Convert.ToDecimal(row.Cells["Stock"].Value ?? 0);
            numCantidadMinima.Value = Convert.ToDecimal(row.Cells["Minimo"].Value ?? 0);
            chkActivo.Checked = Convert.ToBoolean(row.Cells["Activo"].Value ?? true);
        }
        
        // Método CargarReporteMuestra eliminado
        
    }
}
