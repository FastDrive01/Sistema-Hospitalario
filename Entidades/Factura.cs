using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaHospitalario.Entidades
{
    public class Factura
    {
        public int Id { get; set; }
        public string Numero { get; set; }
        public DateTime Fecha { get; set; }
        public string CedulaPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public string TelefonoPaciente { get; set; }
        public string EmailPaciente { get; set; }
        public string MedicoNombre { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Impuestos { get; set; }
        public decimal Total { get; set; }
        public string FormaPago { get; set; }
        public string Estado { get; set; }
        public string Observaciones { get; set; }
        public List<DetalleFactura> Detalles { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaModificacion { get; set; }

        public Factura()
        {
            Detalles = new List<DetalleFactura>();
            Fecha = DateTime.Now;
            FechaCreacion = DateTime.Now;
            Estado = "Pendiente";
            FormaPago = "Efectivo";
        }
    }

    public class DetalleFactura
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public string Servicio { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal DescuentoLinea { get; set; }
        public decimal Subtotal { get; set; }

        public DetalleFactura()
        {
            Cantidad = 1;
        }

        public void CalcularSubtotal()
        {
            Subtotal = (Cantidad * PrecioUnitario) * (1 - DescuentoLinea / 100);
        }
    }
}