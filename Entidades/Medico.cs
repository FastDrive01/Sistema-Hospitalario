using System;
using System.Collections.Generic;
using SistemaHospitalario.Interfaces;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Clase Medico - Hereda de PersonaBase
    /// Implementa herencia y polimorfismo - Requisito: al menos 8 clases
    /// </summary>
    public class Medico : PersonaBase
    {
        // Propiedades específicas del médico - Requisito: al menos 3 propiedades por clase
        public string NumeroColegiado { get; set; }
        public Especialidad EspecialidadPrincipal { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal SalarioBase { get; set; }
        public string Consultorio { get; set; }
        public string HorarioAtencion { get; set; }
        public bool EstaDisponible { get; set; }
        public string Observaciones { get; set; }
        public int AnosExperiencia { get; set; }
        
        // Array de especialidades secundarias - Requisito: uso de arreglos
        public Especialidad[] EspecialidadesSecundarias { get; set; }
        
        // Lista de citas programadas - Requisito: uso de listas
        public List<Cita> CitasProgramadas { get; set; }
        
        // Constructor
        public Medico()
        {
            FechaIngreso = DateTime.Now;
            EstaDisponible = true;
            EspecialidadesSecundarias = new Especialidad[3]; // Máximo 3 especialidades secundarias
            CitasProgramadas = new List<Cita>();
            SalarioBase = 0;
        }
        
        // Implementación del método abstracto - Requisito: herencia
        public override string ObtenerTipoPersona()
        {
            return "Médico";
        }
        
        // Método que retorna string sobrescrito - Requisito: polimorfismo
        public override string ObtenerNombreCompleto()
        {
            return $"Dr(a). {base.ObtenerNombreCompleto()}";
        }
        
        // Método que retorna string - Código único del médico
        public string ObtenerCodigoMedico()
        {
            return $"MED-{NumeroColegiado}-{Id:D4}";
        }
        
        // Método que retorna bool - Validación especializada
        public override bool ValidarDatos()
        {
            return base.ValidarDatos() && 
                   !string.IsNullOrEmpty(NumeroColegiado);
            // EspecialidadPrincipal es opcional ahora
        }
        
        // Método de debug para validar datos paso a paso
        public string ValidarDatosDebug()
        {
            string resultado = "VALIDACIÓN DETALLADA DEL MÉDICO:\n\n";
            
            // 1. Validar datos base
            bool baseValido = base.ValidarDatos();
            resultado += $"1. base.ValidarDatos(): {baseValido}\n";
            if (!baseValido)
            {
                resultado += $"   - Nombre: '{Nombre}' (válido: {!string.IsNullOrEmpty(Nombre)})\n";
                resultado += $"   - Apellido: '{Apellido}' (válido: {!string.IsNullOrEmpty(Apellido)})\n";
                resultado += $"   - Cédula: '{Cedula}' (válido: {ValidarCedula()})\n";
                resultado += $"   - FechaNacimiento: {FechaNacimiento} (válido: {FechaNacimiento <= DateTime.Today})\n";
                resultado += $"   - Email: '{Email}' (válido: {string.IsNullOrEmpty(Email) || ValidarEmail()})\n";
            }
            
            // 2. Validar número colegiado
            bool colegiadoValido = !string.IsNullOrEmpty(NumeroColegiado);
            resultado += $"\n2. NumeroColegiado: '{NumeroColegiado}' (válido: {colegiadoValido})\n";
            
            // 3. Validar especialidad
            bool especialidadValida = EspecialidadPrincipal != null;
            resultado += $"\n3. EspecialidadPrincipal: {(EspecialidadPrincipal?.Nombre ?? "NULL")} (válido: {especialidadValida})\n";
            
            // Resultado final
            bool resultadoFinal = baseValido && colegiadoValido && especialidadValida;
            resultado += $"\nRESULTADO FINAL: {resultadoFinal}";
            
            return resultado;
        }
        
        // Método que retorna int - Años de experiencia
        public int CalcularAnosExperiencia()
        {
            // Si se ha especificado manualmente los años de experiencia, usar ese valor
            if (AnosExperiencia > 0)
            {
                return AnosExperiencia;
            }
            
            // De lo contrario, calcular basándose en la fecha de ingreso
            var diferencia = DateTime.Now.Year - FechaIngreso.Year;
            
            // Ajustar si la fecha de ingreso no ha pasado en el año actual
            if (FechaIngreso.Date > DateTime.Now.AddYears(-diferencia))
            {
                diferencia--;
            }
            
            return Math.Max(0, diferencia); // No permitir valores negativos
        }
        
        // Método que retorna decimal - Cálculo de salario con bonificaciones
        public decimal CalcularSalarioTotal()
        {
            decimal bonificacion = 0;
            int anosExp = CalcularAnosExperiencia();
            
            // Control de sentencia - Requisito: usar controles de sentencia
            if (anosExp >= 10)
                bonificacion = SalarioBase * 0.3m;
            else if (anosExp >= 5)
                bonificacion = SalarioBase * 0.2m;
            else if (anosExp >= 2)
                bonificacion = SalarioBase * 0.1m;
                
            return SalarioBase + bonificacion;
        }
        
        // Método que retorna int - Contar especialidades
        public int ContarEspecialidades()
        {
            int contador = EspecialidadPrincipal != null ? 1 : 0;
            
            // Control de sentencia - foreach
            foreach (var especialidad in EspecialidadesSecundarias)
            {
                if (especialidad != null)
                    contador++;
            }
            
            return contador;
        }
        
        // Método sin retorno - Programar cita
        public void ProgramarCita(Cita cita)
        {
            if (cita == null)
                throw new ArgumentNullException(nameof(cita));
                
            if (!EstaDisponible)
                throw new InvalidOperationException("El médico no está disponible");
                
            CitasProgramadas.Add(cita);
        }
        
        // Método que retorna bool - Verificar disponibilidad en fecha
        public bool EstaDisponibleEnFecha(DateTime fecha)
        {
            if (!EstaDisponible) return false;
            
            // Control de sentencia - verificar conflictos de horario
            foreach (var cita in CitasProgramadas)
            {
                if (cita.FechaHora.Date == fecha.Date)
                {
                    var diferencia = Math.Abs((cita.FechaHora - fecha).TotalMinutes);
                    if (diferencia < 30) // 30 minutos de diferencia mínima
                        return false;
                }
            }
            
            return true;
        }
        
        // Método que retorna string - Información profesional completa
        public string ObtenerInformacionProfesional()
        {
            return $"{ObtenerNombreCompleto()}\n" +
                   $"Código: {ObtenerCodigoMedico()}\n" +
                   $"Especialidad Principal: {EspecialidadPrincipal?.Nombre ?? "No especificada"}\n" +
                   $"Años de Experiencia: {CalcularAnosExperiencia()}\n" +
                   $"Consultorio: {Consultorio}\n" +
                   $"Especialidades Totales: {ContarEspecialidades()}";
        }
    }
}