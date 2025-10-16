using System;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Enumeración para estados de cita
    /// </summary>
    public enum EstadoCita
    {
        Programada,
        Confirmada,
        EnProceso,
        Completada,
        Cancelada,
        NoAsistio
    }
    
    /// <summary>
    /// Enumeración para tipos de consulta
    /// </summary>
    public enum TipoConsulta
    {
        ConsultaGeneral,
        Control,
        Emergencia,
        Revision,
        Procedimiento
    }
    
    /// <summary>
    /// Clase Cita - Gestión de consultas médicas
    /// Requisito: al menos 8 clases
    /// </summary>
    public class Cita
    {
        // Propiedades de la cita - Requisito: al menos 3 propiedades por clase
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
        public EstadoCita Estado { get; set; }
        public TipoConsulta Tipo { get; set; }
        public string MotivoConsulta { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaCreacion { get; set; }
        public int DuracionMinutos { get; set; }
        
        // Constructor
        public Cita()
        {
            FechaCreacion = DateTime.Now;
            Estado = EstadoCita.Programada;
            Tipo = TipoConsulta.ConsultaGeneral;
            DuracionMinutos = 30; // Duración estándar
        }
        
        // Método que retorna string - Código único de la cita
        public string ObtenerCodigoCita()
        {
            return $"CIT-{Id:D6}-{FechaHora:yyyyMMdd}";
        }
        
        // Método que retorna bool - Verificar si la cita puede ser cancelada
        public bool PuedeCancelarse()
        {
            var horasHastaLaCita = (FechaHora - DateTime.Now).TotalHours;
            return horasHastaLaCita > 2 && 
                   (Estado == EstadoCita.Programada || Estado == EstadoCita.Confirmada);
        }
        
        // Método que retorna bool - Verificar si la cita está vigente
        public bool EstaVigente()
        {
            return Estado != EstadoCita.Cancelada && 
                   Estado != EstadoCita.Completada && 
                   Estado != EstadoCita.NoAsistio;
        }
        
        // Método sin retorno - Cambiar estado de la cita
        public void CambiarEstado(EstadoCita nuevoEstado)
        {
            // Control de sentencia - validar transiciones de estado válidas
            switch (Estado)
            {
                case EstadoCita.Programada:
                    if (nuevoEstado == EstadoCita.Confirmada || 
                        nuevoEstado == EstadoCita.Cancelada)
                        Estado = nuevoEstado;
                    break;
                    
                case EstadoCita.Confirmada:
                    if (nuevoEstado == EstadoCita.EnProceso || 
                        nuevoEstado == EstadoCita.Cancelada ||
                        nuevoEstado == EstadoCita.NoAsistio)
                        Estado = nuevoEstado;
                    break;
                    
                case EstadoCita.EnProceso:
                    if (nuevoEstado == EstadoCita.Completada)
                        Estado = nuevoEstado;
                    break;
            }
        }
        
        // Método que retorna TimeSpan - Tiempo restante hasta la cita
        public TimeSpan TiempoHastaLaCita()
        {
            var tiempo = FechaHora - DateTime.Now;
            return tiempo.TotalMinutes > 0 ? tiempo : TimeSpan.Zero;
        }
        
        // Método que retorna string - Información de la cita
        public string ObtenerInformacionCita()
        {
            var tiempoRestante = TiempoHastaLaCita();
            var infoTiempo = tiempoRestante.TotalMinutes > 0 
                ? $"En {tiempoRestante.Days} días, {tiempoRestante.Hours} horas"
                : "Ya pasó";
                
            return $"Cita: {ObtenerCodigoCita()}\n" +
                   $"Paciente: {Paciente?.ObtenerNombreCompleto()}\n" +
                   $"Médico: {Medico?.ObtenerNombreCompleto()}\n" +
                   $"Fecha: {FechaHora:dd/MM/yyyy HH:mm}\n" +
                   $"Estado: {Estado}\n" +
                   $"Tiempo: {infoTiempo}";
        }
        
        // Método que retorna bool - Validar datos de la cita
        public bool ValidarDatos()
        {
            return Paciente != null &&
                   Medico != null &&
                   FechaHora > DateTime.Now &&
                   !string.IsNullOrEmpty(MotivoConsulta);
        }
        
        // Método sin retorno - Agregar observaciones
        public void AgregarObservaciones(string nuevasObservaciones)
        {
            if (string.IsNullOrEmpty(nuevasObservaciones)) return;
            
            if (string.IsNullOrEmpty(Observaciones))
            {
                Observaciones = nuevasObservaciones;
            }
            else
            {
                Observaciones += $"\n{DateTime.Now:dd/MM/yyyy HH:mm}: {nuevasObservaciones}";
            }
        }
    }
}