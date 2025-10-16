using System;
using System.Collections.Generic;
using System.Linq;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Interfaces;
using SistemaHospitalario.Datos;
using MySql.Data.MySqlClient;

namespace SistemaHospitalario.Repositorios
{
    /// <summary>
    /// Repositorio de Pacientes - Conectado a MySQL
    /// Requisito: repositorios con al menos 15 métodos distribuidos
    /// </summary>
    public class RepositorioPaciente
    {
        /// <summary>
        /// Obtiene todos los pacientes de la base de datos
        /// </summary>
        public List<Paciente> ObtenerTodos()
        {
            var pacientes = new List<Paciente>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta("SELECT * FROM pacientes ORDER BY id"))
                {
                    while (reader?.Read() == true)
                    {
                        pacientes.Add(CrearPacienteDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener pacientes: {ex.Message}");
            }
            return pacientes;
        }
        
        /// <summary>
        /// Obtiene un paciente por su ID
        /// </summary>
        public Paciente ObtenerPorId(int id)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta("SELECT * FROM pacientes WHERE id = @id", 
                    new MySqlParameter("@id", id)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearPacienteDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener paciente: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Crea un objeto Paciente desde un MySqlDataReader
        /// </summary>
        private Paciente CrearPacienteDesdeReader(MySqlDataReader reader)
        {
            return new Paciente
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Apellido = reader.GetString(reader.GetOrdinal("apellido")),
                Cedula = reader.GetString(reader.GetOrdinal("cedula")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString(reader.GetOrdinal("telefono")),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
                Direccion = reader.IsDBNull(reader.GetOrdinal("direccion")) ? null : reader.GetString(reader.GetOrdinal("direccion")),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("fecha_nacimiento")) ? DateTime.Today : reader.GetDateTime(reader.GetOrdinal("fecha_nacimiento")),
                Genero = reader.IsDBNull(reader.GetOrdinal("genero")) ? "Masculino" : reader.GetString(reader.GetOrdinal("genero")),
                EstadoCivil = reader.IsDBNull(reader.GetOrdinal("estado_civil")) ? "Soltero" : reader.GetString(reader.GetOrdinal("estado_civil")),
                TipoSangre = reader.IsDBNull(reader.GetOrdinal("tipo_sangre")) ? null : reader.GetString(reader.GetOrdinal("tipo_sangre")),
                NumeroSeguroSocial = reader.IsDBNull(reader.GetOrdinal("seguro_social")) ? null : reader.GetString(reader.GetOrdinal("seguro_social")),
                ContactoEmergencia = reader.IsDBNull(reader.GetOrdinal("contacto_emergencia")) ? null : reader.GetString(reader.GetOrdinal("contacto_emergencia")),
                TelefonoEmergencia = reader.IsDBNull(reader.GetOrdinal("telefono_emergencia")) ? null : reader.GetString(reader.GetOrdinal("telefono_emergencia")),
                Alergias = reader.IsDBNull(reader.GetOrdinal("alergias")) ? null : reader.GetString(reader.GetOrdinal("alergias")),
                EstaActivo = reader.GetBoolean(reader.GetOrdinal("activo")),
                FechaRegistro = reader.GetDateTime(reader.GetOrdinal("fecha_registro"))
            };
        }
        
        /// <summary>
        /// Guarda o actualiza un paciente en la base de datos
        /// </summary>
        public bool Guardar(Paciente paciente)
        {
            try
            {
                if (paciente == null)
                    return false;
                    
                // Validar datos específicos del paciente
                if (string.IsNullOrEmpty(paciente.Nombre?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("El nombre del paciente es obligatorio.");
                    return false;
                }
                
                if (string.IsNullOrEmpty(paciente.Apellido?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("El apellido del paciente es obligatorio.");
                    return false;
                }
                
                if (string.IsNullOrEmpty(paciente.Cedula?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("La cédula del paciente es obligatoria.");
                    return false;
                }
                
                // Verificar cédula única
                if (ExisteCedula(paciente.Cedula, paciente.Id))
                {
                    System.Windows.Forms.MessageBox.Show("Ya existe un paciente con esa cédula.");
                    return false;
                }
                
                if (paciente.Id == 0)
                {
                    return Insertar(paciente);
                }
                else
                {
                    return Actualizar(paciente);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al guardar paciente: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Inserta un nuevo paciente en la base de datos
        /// </summary>
        private bool Insertar(Paciente paciente)
        {
            string sql = @"INSERT INTO pacientes 
                          (nombre, apellido, cedula, telefono, email, direccion, fecha_nacimiento, 
                           genero, estado_civil, tipo_sangre, seguro_social, contacto_emergencia, 
                           telefono_emergencia, alergias, activo) 
                          VALUES 
                          (@nombre, @apellido, @cedula, @telefono, @email, @direccion, @fechaNacimiento, 
                           @genero, @estadoCivil, @tipoSangre, @seguroSocial, @contactoEmergencia, 
                           @telefonoEmergencia, @alergias, @activo)";
            
            var parametros = CrearParametrosPaciente(paciente);
            int resultado = ConexionBD.EjecutarComando(sql, parametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Actualiza un paciente existente en la base de datos
        /// </summary>
        private bool Actualizar(Paciente paciente)
        {
            string sql = @"UPDATE pacientes SET 
                          nombre = @nombre, apellido = @apellido, cedula = @cedula, 
                          telefono = @telefono, email = @email, direccion = @direccion, 
                          fecha_nacimiento = @fechaNacimiento, genero = @genero, 
                          estado_civil = @estadoCivil, tipo_sangre = @tipoSangre, 
                          seguro_social = @seguroSocial, contacto_emergencia = @contactoEmergencia, 
                          telefono_emergencia = @telefonoEmergencia, alergias = @alergias, 
                          activo = @activo
                          WHERE id = @id";
            
            var parametros = CrearParametrosPaciente(paciente);
            var parametroId = new MySqlParameter("@id", paciente.Id);
            var todosParametros = parametros.Concat(new[] { parametroId }).ToArray();
            
            int resultado = ConexionBD.EjecutarComando(sql, todosParametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Elimina un paciente de la base de datos
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "DELETE FROM pacientes WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, new MySqlParameter("@id", id));
                
                if (resultado > 0)
                {
                    // Reorganizar IDs para mantener continuidad
                    ConexionBD.ReorganizarIDs("pacientes");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar paciente: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Crea los parámetros MySql para un paciente
        /// </summary>
        private MySqlParameter[] CrearParametrosPaciente(Paciente paciente)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@nombre", paciente.Nombre ?? ""),
                new MySqlParameter("@apellido", paciente.Apellido ?? ""),
                new MySqlParameter("@cedula", paciente.Cedula ?? ""),
                new MySqlParameter("@telefono", (object)paciente.Telefono ?? DBNull.Value),
                new MySqlParameter("@email", (object)paciente.Email ?? DBNull.Value),
                new MySqlParameter("@direccion", (object)paciente.Direccion ?? DBNull.Value),
                new MySqlParameter("@fechaNacimiento", paciente.FechaNacimiento == DateTime.Today ? DBNull.Value : paciente.FechaNacimiento),
                new MySqlParameter("@genero", paciente.Genero ?? "Masculino"),
                new MySqlParameter("@estadoCivil", paciente.EstadoCivil ?? "Soltero"),
                new MySqlParameter("@tipoSangre", (object)paciente.TipoSangre ?? DBNull.Value),
                new MySqlParameter("@seguroSocial", (object)paciente.NumeroSeguroSocial ?? DBNull.Value),
                new MySqlParameter("@contactoEmergencia", (object)paciente.ContactoEmergencia ?? DBNull.Value),
                new MySqlParameter("@telefonoEmergencia", (object)paciente.TelefonoEmergencia ?? DBNull.Value),
                new MySqlParameter("@alergias", (object)paciente.Alergias ?? DBNull.Value),
                new MySqlParameter("@activo", paciente.EstaActivo)
            };
        }
        
        /// <summary>
        /// Busca pacientes por nombre o apellido
        /// </summary>
        public List<Paciente> BuscarPorNombre(string termino)
        {
            if (string.IsNullOrEmpty(termino))
                return new List<Paciente>();
                
            var pacientes = new List<Paciente>();
            try
            {
                string sql = @"SELECT * FROM pacientes 
                              WHERE CONCAT(nombre, ' ', apellido) LIKE @termino 
                              OR nombre LIKE @termino 
                              OR apellido LIKE @termino
                              ORDER BY nombre, apellido";
                
                using (var reader = ConexionBD.EjecutarConsulta(sql, 
                    new MySqlParameter("@termino", $"%{termino}%")))
                {
                    while (reader?.Read() == true)
                    {
                        pacientes.Add(CrearPacienteDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar pacientes: {ex.Message}");
            }
            return pacientes;
        }
        
        /// <summary>
        /// Busca pacientes por cédula
        /// </summary>
        public Paciente BuscarPorCedula(string cedula)
        {
            if (string.IsNullOrEmpty(cedula))
                return null;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT * FROM pacientes WHERE cedula = @cedula", 
                    new MySqlParameter("@cedula", cedula)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearPacienteDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar por cédula: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Obtiene pacientes por tipo de sangre
        /// </summary>
        public List<Paciente> BuscarPorTipoSangre(string tipoSangre)
        {
            if (string.IsNullOrEmpty(tipoSangre))
                return new List<Paciente>();
                
            var pacientes = new List<Paciente>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT * FROM pacientes WHERE tipo_sangre = @tipoSangre AND activo = 1", 
                    new MySqlParameter("@tipoSangre", tipoSangre)))
                {
                    while (reader?.Read() == true)
                    {
                        pacientes.Add(CrearPacienteDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar por tipo de sangre: {ex.Message}");
            }
            return pacientes;
        }
        
        /// <summary>
        /// Obtiene estadísticas de pacientes
        /// </summary>
        public Dictionary<string, int> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, int>();
            
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT 
                        COUNT(*) as total,
                        SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) as activos,
                        SUM(CASE WHEN activo = 0 THEN 1 ELSE 0 END) as inactivos
                    FROM pacientes"))
                {
                    if (reader?.Read() == true)
                    {
                        estadisticas["Total"] = reader.GetInt32("total");
                        estadisticas["Activos"] = reader.GetInt32("activos");
                        estadisticas["Inactivos"] = reader.GetInt32("inactivos");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener estadísticas: {ex.Message}");
            }
            
            return estadisticas;
        }
        
        /// <summary>
        /// Cambia el estado activo de un paciente
        /// </summary>
        public bool CambiarEstado(int id, bool activo)
        {
            try
            {
                string sql = "UPDATE pacientes SET activo = @activo WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@activo", activo),
                    new MySqlParameter("@id", id));
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al cambiar estado: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Busca pacientes por texto (nombre, apellido o cédula)
        /// </summary>
        public List<Paciente> BuscarPorTexto(string texto)
        {
            return BuscarPorNombre(texto);
        }
        
        /// <summary>
        /// Filtra pacientes por estado activo
        /// </summary>
        public List<Paciente> FiltrarPorEstado(bool activo)
        {
            var pacientes = new List<Paciente>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT * FROM pacientes WHERE activo = @activo ORDER BY id", 
                    new MySqlParameter("@activo", activo)))
                {
                    while (reader?.Read() == true)
                    {
                        pacientes.Add(CrearPacienteDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al filtrar por estado: {ex.Message}");
            }
            return pacientes;
        }
        
        /// <summary>
        /// Busca paciente por número de seguro social
        /// </summary>
        public Paciente BuscarPorSeguroSocial(string numeroSeguro)
        {
            if (string.IsNullOrEmpty(numeroSeguro))
                return null;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT * FROM pacientes WHERE seguro_social = @seguro", 
                    new MySqlParameter("@seguro", numeroSeguro)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearPacienteDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar por seguro social: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Genera reporte de pacientes
        /// </summary>
        public string GenerarReportePacientes()
        {
            var estadisticas = ObtenerEstadisticas();
            var reporte = "=== REPORTE DE PACIENTES ===\n";
            reporte += $"Total de pacientes: {estadisticas.GetValueOrDefault("Total", 0)}\n";
            reporte += $"Pacientes activos: {estadisticas.GetValueOrDefault("Activos", 0)}\n";
            reporte += $"Pacientes inactivos: {estadisticas.GetValueOrDefault("Inactivos", 0)}\n";
            return reporte;
        }
        
        /// <summary>
        /// Cuenta total de pacientes
        /// </summary>
        public int Contar()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Total", 0);
        }
        
        /// <summary>
        /// Cuenta pacientes activos
        /// </summary>
        public int ContarPacientesActivos()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Activos", 0);
        }
        
        /// <summary>
        /// Verifica si existe una cédula de paciente
        /// </summary>
        private bool ExisteCedula(string cedula, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(cedula))
                return false;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM pacientes WHERE cedula = @cedula AND id != @excludeId", 
                    new MySqlParameter("@cedula", cedula.Trim()),
                    new MySqlParameter("@excludeId", excludeId)))
                {
                    if (reader?.Read() == true)
                    {
                        return reader.GetInt32("count") > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al verificar cédula: {ex.Message}");
            }
            return false;
        }
    }
}
