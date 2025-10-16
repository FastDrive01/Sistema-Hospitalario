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
    /// Repositorio de Médicos - Conectado a MySQL
    /// Requisito: repositorios con al menos 15 métodos distribuidos
    /// </summary>
    public class RepositorioMedico
    {
        /// <summary>
        /// Obtiene todos los médicos de la base de datos
        /// </summary>
        public List<Medico> ObtenerTodos()
        {
            var medicos = new List<Medico>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    ORDER BY m.id"))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener médicos: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Obtiene un médico por su ID
        /// </summary>
        public Medico ObtenerPorId(int id)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.id = @id", 
                    new MySqlParameter("@id", id)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearMedicoDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener médico: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Crea un objeto Medico desde un MySqlDataReader
        /// </summary>
        private Medico CrearMedicoDesdeReader(MySqlDataReader reader)
        {
            var medico = new Medico
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Apellido = reader.GetString(reader.GetOrdinal("apellido")),
                Cedula = reader.GetString(reader.GetOrdinal("cedula")),
                Telefono = reader.IsDBNull(reader.GetOrdinal("telefono")) ? null : reader.GetString(reader.GetOrdinal("telefono")),
                Email = reader.IsDBNull(reader.GetOrdinal("email")) ? null : reader.GetString(reader.GetOrdinal("email")),
                FechaNacimiento = reader.IsDBNull(reader.GetOrdinal("fecha_nacimiento")) ? DateTime.Today : reader.GetDateTime(reader.GetOrdinal("fecha_nacimiento")),
                Genero = reader.IsDBNull(reader.GetOrdinal("genero")) ? "Masculino" : reader.GetString(reader.GetOrdinal("genero")),
                EstadoCivil = reader.IsDBNull(reader.GetOrdinal("estado_civil")) ? "Soltero" : reader.GetString(reader.GetOrdinal("estado_civil")),
                NumeroColegiado = reader.IsDBNull(reader.GetOrdinal("numero_colegiado")) ? null : reader.GetString(reader.GetOrdinal("numero_colegiado")),
                FechaIngreso = reader.IsDBNull(reader.GetOrdinal("fecha_ingreso")) ? DateTime.Today : reader.GetDateTime(reader.GetOrdinal("fecha_ingreso")),
                SalarioBase = reader.IsDBNull(reader.GetOrdinal("salario_base")) ? 0 : reader.GetDecimal(reader.GetOrdinal("salario_base")),
                Consultorio = reader.IsDBNull(reader.GetOrdinal("consultorio")) ? null : reader.GetString(reader.GetOrdinal("consultorio")),
                HorarioAtencion = reader.IsDBNull(reader.GetOrdinal("horario_trabajo")) ? null : reader.GetString(reader.GetOrdinal("horario_trabajo")),
                EstaDisponible = reader.GetBoolean(reader.GetOrdinal("disponible")),
                // Observaciones - opcional por si no existe la columna en la BD
                Observaciones = TryGetObservaciones(reader),
                // Años de experiencia - opcional por si no existe la columna en la BD
                AnosExperiencia = TryGetAnosExperiencia(reader)
            };
            
            // Crear especialidad si existe
            if (!reader.IsDBNull(reader.GetOrdinal("especialidad_id")) && 
                !reader.IsDBNull(reader.GetOrdinal("especialidad_nombre")))
            {
                medico.EspecialidadPrincipal = new Especialidad
                {
                    Id = reader.GetInt32(reader.GetOrdinal("especialidad_id")),
                    Nombre = reader.GetString(reader.GetOrdinal("especialidad_nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("especialidad_desc")) ? null : reader.GetString(reader.GetOrdinal("especialidad_desc"))
                };
            }
            
            return medico;
        }
        
        /// <summary>
        /// Intenta obtener las observaciones del reader, devuelve null si no existe la columna
        /// </summary>
        private string TryGetObservaciones(MySqlDataReader reader)
        {
            try
            {
                var ordinal = reader.GetOrdinal("observaciones");
                return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
            }
            catch
            {
                // La columna observaciones no existe en la BD aún
                return null;
            }
        }
        
        /// <summary>
        /// Intenta obtener los años de experiencia del reader, devuelve 0 si no existe la columna
        /// </summary>
        private int TryGetAnosExperiencia(MySqlDataReader reader)
        {
            try
            {
                var ordinal = reader.GetOrdinal("anos_experiencia");
                return reader.IsDBNull(ordinal) ? 0 : reader.GetInt32(ordinal);
            }
            catch
            {
                // La columna anos_experiencia no existe en la BD aún
                return 0;
            }
        }
        
        /// <summary>
        /// Guarda o actualiza un médico en la base de datos
        /// </summary>
        public bool Guardar(Medico medico)
        {
            try
            {
                if (medico == null)
                    return false;

                // Validar campos obligatorios
                if (string.IsNullOrWhiteSpace(medico.Nombre))
                {
                    System.Windows.Forms.MessageBox.Show("El nombre del médico es obligatorio.");
                    return false;
                }
                if (string.IsNullOrWhiteSpace(medico.Apellido))
                {
                    System.Windows.Forms.MessageBox.Show("El apellido del médico es obligatorio.");
                    return false;
                }
                if (string.IsNullOrWhiteSpace(medico.Cedula))
                {
                    System.Windows.Forms.MessageBox.Show("La cédula del médico es obligatoria.");
                    return false;
                }

                // Validar datos específicos del médico
                if (!medico.ValidarDatos())
                    return false;

                // Verificar cédula única
                if (ExisteCedula(medico.Cedula, medico.Id))
                {
                    System.Windows.Forms.MessageBox.Show("Ya existe un médico con esa cédula.");
                    return false;
                }

                // Verificar colegiatura única
                if (ExisteColegiatura(medico.NumeroColegiado, medico.Id))
                {
                    System.Windows.Forms.MessageBox.Show("Ya existe un médico con ese número de colegiado.");
                    return false;
                }

                if (medico.Id == 0)
                {
                    return Insertar(medico);
                }
                else
                {
                    return Actualizar(medico);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al guardar médico: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Inserta un nuevo médico en la base de datos
        /// </summary>
        private bool Insertar(Medico medico)
        {
            string sql = @"INSERT INTO medicos 
                          (nombre, apellido, cedula, telefono, email, fecha_nacimiento, 
                           genero, estado_civil, numero_colegiado, especialidad_id, fecha_ingreso, 
                           salario_base, consultorio, horario_trabajo, disponible, observaciones, anos_experiencia) 
                          VALUES 
                          (@nombre, @apellido, @cedula, @telefono, @email, @fechaNacimiento, 
                           @genero, @estadoCivil, @numeroColegiado, @especialidadId, @fechaIngreso, 
                           @salarioBase, @consultorio, @horarioTrabajo, @disponible, @observaciones, @anosExperiencia)";
            
            var parametros = CrearParametrosMedico(medico);
            int resultado = ConexionBD.EjecutarComando(sql, parametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Actualiza un médico existente en la base de datos
        /// </summary>
        private bool Actualizar(Medico medico)
        {
            string sql = @"UPDATE medicos SET 
                          nombre = @nombre, apellido = @apellido, cedula = @cedula, 
                          telefono = @telefono, email = @email, 
                          fecha_nacimiento = @fechaNacimiento, genero = @genero, 
                          estado_civil = @estadoCivil, numero_colegiado = @numeroColegiado, 
                          especialidad_id = @especialidadId, fecha_ingreso = @fechaIngreso, 
                          salario_base = @salarioBase, consultorio = @consultorio, 
                          horario_trabajo = @horarioTrabajo, disponible = @disponible, 
                          observaciones = @observaciones, anos_experiencia = @anosExperiencia
                          WHERE id = @id";
            
            var parametros = CrearParametrosMedico(medico);
            var parametroId = new MySqlParameter("@id", medico.Id);
            var todosParametros = parametros.Concat(new[] { parametroId }).ToArray();
            
            int resultado = ConexionBD.EjecutarComando(sql, todosParametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Elimina un médico de la base de datos
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "DELETE FROM medicos WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, new MySqlParameter("@id", id));
                
                if (resultado > 0)
                {
                    // Reorganizar IDs para mantener continuidad
                    ConexionBD.ReorganizarIDs("medicos");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar médico: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Crea los parámetros MySql para un médico
        /// </summary>
        private MySqlParameter[] CrearParametrosMedico(Medico medico)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@nombre", medico.Nombre ?? ""),
                new MySqlParameter("@apellido", medico.Apellido ?? ""),
                new MySqlParameter("@cedula", medico.Cedula ?? ""),
                new MySqlParameter("@telefono", (object)medico.Telefono ?? DBNull.Value),
                new MySqlParameter("@email", (object)medico.Email ?? DBNull.Value),
                new MySqlParameter("@fechaNacimiento", medico.FechaNacimiento == DateTime.Today ? DBNull.Value : medico.FechaNacimiento),
                new MySqlParameter("@genero", medico.Genero ?? "Masculino"),
                new MySqlParameter("@estadoCivil", medico.EstadoCivil ?? "Soltero"),
                new MySqlParameter("@numeroColegiado", (object)medico.NumeroColegiado ?? DBNull.Value),
                new MySqlParameter("@especialidadId", medico.EspecialidadPrincipal?.Id ?? (object)DBNull.Value),
                new MySqlParameter("@fechaIngreso", medico.FechaIngreso == DateTime.Today ? DBNull.Value : medico.FechaIngreso),
                new MySqlParameter("@salarioBase", medico.SalarioBase),
                new MySqlParameter("@consultorio", (object)medico.Consultorio ?? DBNull.Value),
                new MySqlParameter("@horarioTrabajo", (object)medico.HorarioAtencion ?? DBNull.Value),
                new MySqlParameter("@disponible", medico.EstaDisponible),
                new MySqlParameter("@observaciones", (object)medico.Observaciones ?? DBNull.Value),
                new MySqlParameter("@anosExperiencia", medico.AnosExperiencia)
            };
        }
        
        /// <summary>
        /// Busca médicos por nombre o apellido
        /// </summary>
        public List<Medico> BuscarPorNombre(string termino)
        {
            if (string.IsNullOrEmpty(termino))
                return new List<Medico>();
                
            var medicos = new List<Medico>();
            try
            {
                string sql = @"SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                              FROM medicos m 
                              LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                              WHERE CONCAT(m.nombre, ' ', m.apellido) LIKE @termino 
                              OR m.nombre LIKE @termino 
                              OR m.apellido LIKE @termino
                              ORDER BY m.id";
                
                using (var reader = ConexionBD.EjecutarConsulta(sql, 
                    new MySqlParameter("@termino", $"%{termino}%")))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar médicos: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Busca médico por número de colegiado
        /// </summary>
        public Medico BuscarPorColegiatura(string numeroColegiado)
        {
            if (string.IsNullOrEmpty(numeroColegiado))
                return null;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.numero_colegiado = @numeroColegiado", 
                    new MySqlParameter("@numeroColegiado", numeroColegiado)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearMedicoDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar por colegiatura: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Obtiene médicos por especialidad
        /// </summary>
        public List<Medico> ObtenerPorEspecialidad(int especialidadId)
        {
            var medicos = new List<Medico>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.especialidad_id = @especialidadId AND m.disponible = 1
                    ORDER BY m.id",
                    new MySqlParameter("@especialidadId", especialidadId)))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener médicos por especialidad: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Obtiene médicos disponibles
        /// </summary>
        public List<Medico> ObtenerDisponibles()
        {
            var medicos = new List<Medico>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.disponible = 1 
                    ORDER BY m.id"))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener médicos disponibles: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Cambia la disponibilidad de un médico
        /// </summary>
        public bool CambiarDisponibilidad(int id, bool disponible)
        {
            try
            {
                string sql = "UPDATE medicos SET disponible = @disponible WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@disponible", disponible),
                    new MySqlParameter("@id", id));
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al cambiar disponibilidad: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Verifica si existe una cédula en la base de datos (excluyendo el ID actual)
        /// </summary>
        private bool ExisteCedula(string cedula, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(cedula))
                return false;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM medicos WHERE cedula = @cedula AND id != @excludeId", 
                    new MySqlParameter("@cedula", cedula),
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
        
        /// <summary>
        /// Verifica si existe un número de colegiado
        /// </summary>
        private bool ExisteColegiatura(string numeroColegiado, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(numeroColegiado))
                return false;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM medicos WHERE numero_colegiado = @numeroColegiado AND id != @excludeId", 
                    new MySqlParameter("@numeroColegiado", numeroColegiado),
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
                System.Windows.Forms.MessageBox.Show($"Error al verificar colegiatura: {ex.Message}");
            }
            return false;
        }
        
        /// <summary>
        /// Obtiene estadísticas de médicos
        /// </summary>
        public Dictionary<string, int> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, int>();
            
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT 
                        COUNT(*) as total,
                        SUM(CASE WHEN disponible = 1 THEN 1 ELSE 0 END) as disponibles,
                        SUM(CASE WHEN disponible = 0 THEN 1 ELSE 0 END) as no_disponibles,
                        SUM(CASE WHEN especialidad_id IS NOT NULL THEN 1 ELSE 0 END) as con_especialidad
                    FROM medicos"))
                {
                    if (reader?.Read() == true)
                    {
                        estadisticas["Total"] = reader.GetInt32("total");
                        estadisticas["Disponibles"] = reader.GetInt32("disponibles");
                        estadisticas["No Disponibles"] = reader.GetInt32("no_disponibles");
                        estadisticas["Con Especialidad"] = reader.GetInt32("con_especialidad");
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
        /// Busca médicos por texto libre
        /// </summary>
        public List<Medico> BuscarPorTexto(string texto)
        {
            return BuscarPorNombre(texto);
        }
        
        /// <summary>
        /// Genera reporte de médicos
        /// </summary>
        public string GenerarReporteMedicos()
        {
            var estadisticas = ObtenerEstadisticas();
            var reporte = "=== REPORTE DE MÉDICOS ===\n";
            reporte += $"Total de médicos: {estadisticas.GetValueOrDefault("Total", 0)}\n";
            reporte += $"Médicos disponibles: {estadisticas.GetValueOrDefault("Disponibles", 0)}\n";
            reporte += $"Médicos no disponibles: {estadisticas.GetValueOrDefault("No Disponibles", 0)}\n";
            reporte += $"Médicos con especialidad: {estadisticas.GetValueOrDefault("Con Especialidad", 0)}\n";
            return reporte;
        }
        
        /// <summary>
        /// Cuenta total de médicos
        /// </summary>
        public int Contar()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Total", 0);
        }
        
        /// <summary>
        /// Cuenta médicos disponibles
        /// </summary>
        public int ContarDisponibles()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Disponibles", 0);
        }
        
        /// <summary>
        /// Busca médicos por consultorio
        /// </summary>
        public List<Medico> BuscarPorConsultorio(string consultorio)
        {
            if (string.IsNullOrEmpty(consultorio))
                return new List<Medico>();
                
            var medicos = new List<Medico>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.consultorio LIKE @consultorio
                    ORDER BY m.id",
                    new MySqlParameter("@consultorio", $"%{consultorio}%")))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar por consultorio: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Filtra médicos por estado activo/disponible
        /// </summary>
        public List<Medico> FiltrarPorEstado(bool disponible)
        {
            var medicos = new List<Medico>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT m.*, e.nombre as especialidad_nombre, e.descripcion as especialidad_desc
                    FROM medicos m 
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id 
                    WHERE m.disponible = @disponible
                    ORDER BY m.id",
                    new MySqlParameter("@disponible", disponible)))
                {
                    while (reader?.Read() == true)
                    {
                        medicos.Add(CrearMedicoDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al filtrar por estado: {ex.Message}");
            }
            return medicos;
        }
        
        /// <summary>
        /// Cuenta médicos disponibles (alias para compatibilidad)
        /// </summary>
        public int ContarMedicosDisponibles()
        {
            return ContarDisponibles();
        }
        
        /// <summary>
        /// Verifica y agrega la columna anos_experiencia si no existe
        /// </summary>
        public void VerificarYAgregarColumnaExperiencia()
        {
            try
            {
                // Verificar si la columna ya existe
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT COUNT(*) as count 
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_SCHEMA = DATABASE() 
                    AND TABLE_NAME = 'medicos' 
                    AND COLUMN_NAME = 'anos_experiencia'"))
                {
                    if (reader?.Read() == true)
                    {
                        int count = reader.GetInt32("count");
                        if (count == 0)
                        {
                            // La columna no existe, agregarla
                            ConexionBD.EjecutarComando(@"
                                ALTER TABLE medicos 
                                ADD COLUMN anos_experiencia INT DEFAULT 0 NOT NULL");
                            
                            System.Windows.Forms.MessageBox.Show(
                                "Se ha agregado la columna 'anos_experiencia' a la tabla medicos.", 
                                "Base de datos actualizada", 
                                System.Windows.Forms.MessageBoxButtons.OK, 
                                System.Windows.Forms.MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al verificar/agregar columna anos_experiencia: {ex.Message}", 
                    "Error de base de datos", 
                    System.Windows.Forms.MessageBoxButtons.OK, 
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
    }
}