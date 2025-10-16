using System;
using System.Linq;

namespace SistemaHospitalario.Entidades
{
    /// <summary>
    /// Clase base abstracta PersonaBase
    /// Requisito: herencia y polimorfismo
    /// </summary>
    public abstract class PersonaBase
    {
        // Propiedades base - Requisito: al menos 3 propiedades por clase
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Cedula { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public string Genero { get; set; }
        public string EstadoCivil { get; set; }
        
        // Constructor base
        public PersonaBase()
        {
            FechaNacimiento = DateTime.Today;
        }
        
        // Método virtual que puede ser sobrescrito - Requisito: polimorfismo
        public virtual string ObtenerNombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }
        
        // Método abstracto que debe ser implementado - Requisito: herencia
        public abstract string ObtenerTipoPersona();
        
        // Método que retorna int - Calcular edad
        public int CalcularEdad()
        {
            var hoy = DateTime.Today;
            var edad = hoy.Year - FechaNacimiento.Year;
            
            // Control de sentencia - ajustar si no ha cumplido años
            if (FechaNacimiento.Date > hoy.AddYears(-edad))
            {
                edad--;
            }
            
            return edad;
        }
        
        // Método que retorna bool - Verificar mayoría de edad
        public bool EsMayorDeEdad()
        {
            return CalcularEdad() >= 18;
        }
        
        // Método que retorna string - Obtener código único base
        public virtual string ObtenerCodigoUnico()
        {
            var prefijo = ObtenerTipoPersona().Substring(0, 3).ToUpper();
            return $"{prefijo}-{Id:D6}-{FechaNacimiento:yyyy}";
        }
        
        // Método que retorna string - Clasificar por edad
        public string ClasificarPorEdad()
        {
            var edad = CalcularEdad();
            
            // Control de sentencia - clasificar según edad
            if (edad < 18)
                return "Menor de edad";
            else if (edad < 30)
                return "Joven";
            else if (edad < 50)
                return "Adulto";
            else if (edad < 65)
                return "Adulto mayor";
            else
                return "Tercera edad";
        }
        
        // Método que retorna bool - Validar cédula básica
        public bool ValidarCedula()
        {
            return !string.IsNullOrEmpty(Cedula) && 
                   Cedula.Length >= 1 && 
                   Cedula.Length <= 8 && 
                   Cedula.All(char.IsDigit);
        }
        
        // Método que retorna bool - Validar email básico
        public bool ValidarEmail()
        {
            return !string.IsNullOrEmpty(Email) && 
                   Email.Contains("@") && 
                   Email.Contains(".");
        }
        
        // Método que retorna bool - Validar datos básicos
        public virtual bool ValidarDatos()
        {
            return !string.IsNullOrEmpty(Nombre) &&
                   !string.IsNullOrEmpty(Apellido) &&
                   ValidarCedula() &&
                   FechaNacimiento <= DateTime.Today &&
                   (string.IsNullOrEmpty(Email) || ValidarEmail());
        }
        
        // Método que retorna string - Información básica de la persona
        public virtual string ObtenerInformacionBasica()
        {
            return $"Código: {ObtenerCodigoUnico()}\n" +
                   $"Tipo: {ObtenerTipoPersona()}\n" +
                   $"Nombre: {ObtenerNombreCompleto()}\n" +
                   $"Cédula: {Cedula}\n" +
                   $"Edad: {CalcularEdad()} años ({ClasificarPorEdad()})\n" +
                   $"Género: {Genero}\n" +
                   $"Estado Civil: {EstadoCivil}\n" +
                   $"Teléfono: {Telefono}\n" +
                   $"Email: {Email}\n" +
                   $"Dirección: {Direccion}";
        }
    }
}