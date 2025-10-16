using System;
using System.Collections.Generic;
using System.Linq;
using SistemaHospitalario.Entidades;

namespace SistemaHospitalario.Repositorios
{
    public class RepositorioFactura
    {
        private static List<Factura> _facturas = new List<Factura>();
        private static int _siguienteId = 1;

        static RepositorioFactura()
        {
            // Inicializar con algunas facturas de ejemplo
            InicializarFacturasEjemplo();
        }

        private static void InicializarFacturasEjemplo()
        {
            var facturas = new[]
            {
                new Factura 
                { 
                    Id = _siguienteId++,
                    Numero = "FAC-1001", 
                    Fecha = DateTime.Parse("2024-03-20"), 
                    CedulaPaciente = "001234567890A",
                    NombrePaciente = "Juan Pérez García", 
                    MedicoNombre = "Dr. García", 
                    Total = 125.50m, 
                    Estado = "Pagada", 
                    FormaPago = "Efectivo",
                    Subtotal = 109.13m,
                    Impuestos = 16.37m,
                    Detalles = new List<DetalleFactura>
                    {
                        new DetalleFactura { Servicio = "Consulta Médica", Cantidad = 1, PrecioUnitario = 50.00m, Subtotal = 50.00m },
                        new DetalleFactura { Servicio = "Exámenes de Laboratorio", Cantidad = 1, PrecioUnitario = 75.50m, Subtotal = 75.50m }
                    }
                },
                new Factura 
                { 
                    Id = _siguienteId++,
                    Numero = "FAC-1002", 
                    Fecha = DateTime.Parse("2024-03-20"), 
                    CedulaPaciente = "009876543210B",
                    NombrePaciente = "María López Martínez", 
                    MedicoNombre = "Dra. Martínez", 
                    Total = 85.00m, 
                    Estado = "Pendiente", 
                    FormaPago = "Crédito",
                    Subtotal = 73.91m,
                    Impuestos = 11.09m,
                    Detalles = new List<DetalleFactura>
                    {
                        new DetalleFactura { Servicio = "Consulta General", Cantidad = 1, PrecioUnitario = 85.00m, Subtotal = 85.00m }
                    }
                },
                new Factura 
                { 
                    Id = _siguienteId++,
                    Numero = "FAC-1003", 
                    Fecha = DateTime.Parse("2024-03-19"), 
                    CedulaPaciente = "005555666677C",
                    NombrePaciente = "Carlos Rojas Sánchez", 
                    MedicoNombre = "Dr. Pérez", 
                    Total = 200.00m, 
                    Estado = "Pagada", 
                    FormaPago = "Tarjeta",
                    Subtotal = 173.91m,
                    Impuestos = 26.09m,
                    Detalles = new List<DetalleFactura>
                    {
                        new DetalleFactura { Servicio = "Cirugía Menor", Cantidad = 1, PrecioUnitario = 200.00m, Subtotal = 200.00m }
                    }
                }
            };

            _facturas.AddRange(facturas);
        }

        public List<Factura> ObtenerTodas()
        {
            return _facturas.ToList();
        }

        public Factura BuscarPorNumero(string numero)
        {
            return _facturas.FirstOrDefault(f => f.Numero.Equals(numero, StringComparison.OrdinalIgnoreCase));
        }

        public Factura BuscarPorId(int id)
        {
            return _facturas.FirstOrDefault(f => f.Id == id);
        }

        public List<Factura> BuscarPorPaciente(string nombreOCedula)
        {
            return _facturas.Where(f => 
                f.NombrePaciente.ToLower().Contains(nombreOCedula.ToLower()) ||
                f.CedulaPaciente.ToLower().Contains(nombreOCedula.ToLower())
            ).ToList();
        }

        public List<Factura> BuscarPorFechas(DateTime fechaDesde, DateTime fechaHasta)
        {
            return _facturas.Where(f => 
                f.Fecha.Date >= fechaDesde.Date && 
                f.Fecha.Date <= fechaHasta.Date
            ).ToList();
        }

        public List<Factura> BuscarPorEstado(string estado)
        {
            return _facturas.Where(f => f.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public Factura Agregar(Factura factura)
        {
            factura.Id = _siguienteId++;
            factura.FechaCreacion = DateTime.Now;
            
            // Generar número si no existe
            if (string.IsNullOrEmpty(factura.Numero))
            {
                factura.Numero = $"FAC-{factura.Id:D4}";
            }

            _facturas.Add(factura);
            return factura;
        }

        public bool Actualizar(Factura factura)
        {
            var existente = BuscarPorId(factura.Id);
            if (existente != null)
            {
                var indice = _facturas.IndexOf(existente);
                factura.FechaModificacion = DateTime.Now;
                _facturas[indice] = factura;
                return true;
            }
            return false;
        }

        public bool Eliminar(int id)
        {
            var factura = BuscarPorId(id);
            if (factura != null)
            {
                return _facturas.Remove(factura);
            }
            return false;
        }

        public bool AnularFactura(int id)
        {
            var factura = BuscarPorId(id);
            if (factura != null && factura.Estado != "Anulada")
            {
                factura.Estado = "Anulada";
                factura.FechaModificacion = DateTime.Now;
                return true;
            }
            return false;
        }

        public string GenerarSiguienteNumero()
        {
            return $"FAC-{_siguienteId:D4}";
        }

        public int ContarFacturas()
        {
            return _facturas.Count;
        }

        public decimal ObtenerTotalGeneral()
        {
            return _facturas.Where(f => f.Estado != "Anulada").Sum(f => f.Total);
        }
    }
}