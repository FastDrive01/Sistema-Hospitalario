using System;
using System.Collections.Generic;
using SistemaHospitalario.Interfaces;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Clase Paciente - Hereda de PersonaBase
    /// Implementa herencia y encapsulación - Requisito: al menos 8 clases
    /// </summary>
    public class Paciente : PersonaBase
    {
        // Propiedades específicas del paciente - Requisito: al menos 3 propiedades por clase
        public string NumeroSeguroSocial { get; set; }
        public string TipoSangre { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string Alergias { get; set; }
        public string ContactoEmergencia { get; set; }
        public string TelefonoEmergencia { get; set; }
        public bool EstaActivo { get; set; }
        
        // Constructor
        public Paciente()
        {
            FechaRegistro = DateTime.Now;
            EstaActivo = true;
        }
        
        // Implementación del método abstracto - Requisito: herencia
        public override string ObtenerTipoPersona()
        {
            return "Paciente";
        }
        
        // Método que retorna string - Requisito: método con retorno
        public string ObtenerNumeroExpediente()
        {
            return $"PAC-{Id:D6}-{FechaRegistro:yyyyMM}";
        }
        
        // Método que retorna bool - Validación especializada
        public override bool ValidarDatos()
        {
            return base.ValidarDatos() && !string.IsNullOrEmpty(NumeroSeguroSocial);
        }
        
        
        // Método que retorna bool - Verificar si tiene alergias
        public bool TieneAlergias()
        {
            return !string.IsNullOrEmpty(Alergias) && !Alergias.Equals("ninguna", StringComparison.OrdinalIgnoreCase);
        }
        
        // Método que retorna string - Información completa del paciente
        public string ObtenerInformacionCompleta()
        {
            return $"{ObtenerInformacionBasica()}\nExpediente: {ObtenerNumeroExpediente()}\n" +
                   $"Tipo de Sangre: {TipoSangre}\nAlergias: {(TieneAlergias() ? Alergias : "Ninguna")}";
        }
    }
}