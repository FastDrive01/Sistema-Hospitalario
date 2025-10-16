using System;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Clase Inventario - Artículos del inventario hospitalario
    /// </summary>
    public class Inventario
    {
        // Propiedades básicas
        public int Id { get; set; }
        public string CodigoArticulo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string UnidadMedida { get; set; }
        public int CantidadMinima { get; set; }
        public int CantidadActual { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public DateTime? FechaIngreso { get; set; }
        public DateTime? FechaVencimiento { get; set; }
        public string Proveedor { get; set; }
        public bool RequiereReceta { get; set; }
        public bool Controlado { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }

        // Constructor
        public Inventario()
        {
            Activo = true;
            CantidadMinima = 10;
            CantidadActual = 0;
            RequiereReceta = false;
            Controlado = false;
            FechaCreacion = DateTime.Now;
            FechaActualizacion = DateTime.Now;
        }

        // Métodos auxiliares
        public bool TieneStockBajo()
        {
            return CantidadActual <= CantidadMinima;
        }

        public bool EstaVencido()
        {
            return FechaVencimiento.HasValue && FechaVencimiento.Value < DateTime.Now;
        }

        public decimal CalcularValorTotal()
        {
            return CantidadActual * PrecioCosto;
        }

        public string ObtenerEstado()
        {
            if (!Activo) return "Inactivo";
            if (EstaVencido()) return "Vencido";
            if (TieneStockBajo()) return "Stock Bajo";
            return "Normal";
        }
    }
}