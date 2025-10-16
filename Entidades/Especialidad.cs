using System;
using System.Collections.Generic;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Clase Especialidad - Especialidades médicas del hospital
    /// Requisito: al menos 8 clases
    /// </summary>
    public class Especialidad
    {
        // Propiedades de la especialidad - Requisito: al menos 3 propiedades por clase
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string AreaMedica { get; set; }
        public int DuracionConsultaMinutos { get; set; }
        public decimal CostoConsulta { get; set; }
        public bool EstaActiva { get; set; }
        public string CodigoEspecialidad { get; set; }
        
        // Propiedades adicionales para estadísticas (no se persisten en BD)
        public int TotalMedicos { get; set; }
        public int MedicosDisponibles { get; set; }
        
        // Array de subespecialidades - Requisito: uso de arreglos
        public string[] Subespecialidades { get; set; }
        
        // Constructor
        public Especialidad()
        {
            EstaActiva = true;
            DuracionConsultaMinutos = 30;
            CostoConsulta = 0;
            Subespecialidades = new string[5]; // Máximo 5 subespecialidades
        }
        
        // Método que retorna string - Código completo de la especialidad
        public string ObtenerCodigoCompleto()
        {
            return $"ESP-{Id:D4}-{CodigoEspecialidad}";
        }
        
        // Método que retorna bool - Verificar si tiene subespecialidades
        public bool TieneSubespecialidades()
        {
            if (Subespecialidades == null) return false;
            
            // Control de sentencia - verificar si hay subespecialidades
            foreach (var sub in Subespecialidades)
            {
                if (!string.IsNullOrEmpty(sub))
                    return true;
            }
            
            return false;
        }
        
        // Método que retorna int - Contar subespecialidades
        public int ContarSubespecialidades()
        {
            int contador = 0;
            
            if (Subespecialidades != null)
            {
                // Control de sentencia - contar subespecialidades válidas
                for (int i = 0; i < Subespecialidades.Length; i++)
                {
                    if (!string.IsNullOrEmpty(Subespecialidades[i]))
                        contador++;
                }
            }
            
            return contador;
        }
        
        // Método sin retorno - Agregar subespecialidad
        public void AgregarSubespecialidad(string subespecialidad)
        {
            if (string.IsNullOrEmpty(subespecialidad))
                throw new ArgumentException("La subespecialidad no puede estar vacía");
                
            if (Subespecialidades == null)
                Subespecialidades = new string[5];
                
            // Buscar primer espacio disponible
            for (int i = 0; i < Subespecialidades.Length; i++)
            {
                if (string.IsNullOrEmpty(Subespecialidades[i]))
                {
                    Subespecialidades[i] = subespecialidad;
                    return;
                }
            }
            
            throw new InvalidOperationException("No hay espacio para más subespecialidades");
        }
        
        // Método que retorna decimal - Calcular costo con recargo por especialización
        public decimal CalcularCostoConRecargo()
        {
            decimal costo = CostoConsulta;
            
            // Control de sentencia - recargo según especialización
            switch (AreaMedica?.ToLower())
            {
                case "cardiología":
                case "neurología":
                case "oncología":
                    costo *= 1.5m; // 50% más para especialidades críticas
                    break;
                case "dermatología":
                case "oftalmología":
                    costo *= 1.2m; // 20% más para especialidades especializadas
                    break;
                default:
                    // Sin recargo para especialidades generales
                    break;
            }
            
            // Recargo adicional por subespecialidades
            if (TieneSubespecialidades())
            {
                costo += costo * 0.1m * ContarSubespecialidades();
            }
            
            return costo;
        }
        
        // Método que retorna bool - Validar datos de la especialidad
        public bool ValidarDatos()
        {
            return !string.IsNullOrEmpty(Nombre) &&
                   !string.IsNullOrEmpty(CodigoEspecialidad) &&
                   DuracionConsultaMinutos > 0 &&
                   CostoConsulta >= 0;
        }
        
        // Método que retorna string - Obtener todas las subespecialidades
        public string ObtenerTodasLasSubespecialidades()
        {
            if (!TieneSubespecialidades()) return "Ninguna";
            
            var resultado = "";
            // Control de sentencia - concatenar subespecialidades válidas
            for (int i = 0; i < Subespecialidades.Length; i++)
            {
                if (!string.IsNullOrEmpty(Subespecialidades[i]))
                {
                    if (!string.IsNullOrEmpty(resultado))
                        resultado += ", ";
                    resultado += Subespecialidades[i];
                }
            }
            
            return resultado;
        }
        
        // Método que retorna string - Información completa de la especialidad
        public string ObtenerInformacionCompleta()
        {
            return $"Especialidad: {ObtenerCodigoCompleto()}\n" +
                   $"Nombre: {Nombre}\n" +
                   $"Área Médica: {AreaMedica}\n" +
                   $"Duración Consulta: {DuracionConsultaMinutos} minutos\n" +
                   $"Costo Base: ${CostoConsulta:F2}\n" +
                   $"Costo con Recargo: ${CalcularCostoConRecargo():F2}\n" +
                   $"Subespecialidades ({ContarSubespecialidades()}): {ObtenerTodasLasSubespecialidades()}\n" +
                   $"Estado: {(EstaActiva ? "Activa" : "Inactiva")}";
        }
    }
}