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
    /// Repositorio de Especialidades - Conectado a MySQL
    /// Requisito: repositorios con al menos 15 métodos distribuidos
    /// </summary>
    public class RepositorioEspecialidad
    {
        /// <summary>
        /// Obtiene todas las especialidades de la base de datos
        /// </summary>
        public List<Especialidad> ObtenerTodos()
        {
            var especialidades = new List<Especialidad>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT e.*, 
                           COUNT(m.id) as total_medicos,
                           COUNT(CASE WHEN m.disponible = 1 THEN 1 END) as medicos_disponibles
                    FROM especialidades e 
                    LEFT JOIN medicos m ON e.id = m.especialidad_id 
                    GROUP BY e.id, e.nombre, e.area_medica, e.codigo_especialidad, e.duracion_consulta_minutos, e.costo_consulta, e.descripcion, e.activa
                    ORDER BY e.id"))
                {
                    while (reader?.Read() == true)
                    {
                        especialidades.Add(CrearEspecialidadDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener especialidades: {ex.Message}");
            }
            return especialidades;
        }
        
        /// <summary>
        /// Obtiene una especialidad por su ID
        /// </summary>
        public Especialidad ObtenerPorId(int id)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT e.*, 
                           COUNT(m.id) as total_medicos,
                           COUNT(CASE WHEN m.disponible = 1 THEN 1 END) as medicos_disponibles
                    FROM especialidades e 
                    LEFT JOIN medicos m ON e.id = m.especialidad_id 
                    WHERE e.id = @id
                    GROUP BY e.id, e.nombre, e.descripcion, e.activa", 
                    new MySqlParameter("@id", id)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearEspecialidadDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener especialidad: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Crea un objeto Especialidad desde un MySqlDataReader
        /// </summary>
        private Especialidad CrearEspecialidadDesdeReader(MySqlDataReader reader)
        {
            var especialidad = new Especialidad
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString(reader.GetOrdinal("descripcion")),
                EstaActiva = reader.GetBoolean(reader.GetOrdinal("activa"))
            };
            
            // Agregar campos adicionales del esquema si están disponibles
            if (reader.HasColumn("area_medica") && !reader.IsDBNull(reader.GetOrdinal("area_medica")))
                especialidad.AreaMedica = reader.GetString(reader.GetOrdinal("area_medica"));
            
            if (reader.HasColumn("codigo_especialidad") && !reader.IsDBNull(reader.GetOrdinal("codigo_especialidad")))
                especialidad.CodigoEspecialidad = reader.GetString(reader.GetOrdinal("codigo_especialidad"));
            
            if (reader.HasColumn("duracion_consulta_minutos"))
                especialidad.DuracionConsultaMinutos = reader.GetInt32(reader.GetOrdinal("duracion_consulta_minutos"));
            
            if (reader.HasColumn("costo_consulta"))
                especialidad.CostoConsulta = reader.GetDecimal(reader.GetOrdinal("costo_consulta"));
            
            // Agregar información adicional si está disponible
            if (reader.HasColumn("total_medicos"))
                especialidad.TotalMedicos = reader.GetInt32(reader.GetOrdinal("total_medicos"));
            
            if (reader.HasColumn("medicos_disponibles"))
                especialidad.MedicosDisponibles = reader.GetInt32(reader.GetOrdinal("medicos_disponibles"));
            
            return especialidad;
        }
        
        /// <summary>
        /// Guarda o actualiza una especialidad en la base de datos
        /// </summary>
        public bool Guardar(Especialidad especialidad)
        {
            try
            {
                if (especialidad == null)
                    return false;

                // Validar datos específicos de la especialidad
                if (string.IsNullOrEmpty(especialidad.Nombre?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("El nombre de la especialidad es obligatorio.");
                    return false;
                }

                // Verificar nombre único
                if (ExisteNombre(especialidad.Nombre, especialidad.Id))
                {
                    System.Windows.Forms.MessageBox.Show("Ya existe una especialidad con ese nombre.");
                    return false;
                }

                if (especialidad.Id == 0)
                {
                    return Insertar(especialidad);
                }
                else
                {
                    return Actualizar(especialidad);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al guardar especialidad: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Inserta una nueva especialidad en la base de datos
        /// </summary>
        private bool Insertar(Especialidad especialidad)
        {
            string sql = @"INSERT INTO especialidades 
                          (nombre, area_medica, codigo_especialidad, duracion_consulta_minutos, costo_consulta, descripcion, activa) 
                          VALUES 
                          (@nombre, @area_medica, @codigo_especialidad, @duracion_consulta_minutos, @costo_consulta, @descripcion, @activa)";
            
            var parametros = CrearParametrosEspecialidad(especialidad);
            int resultado = ConexionBD.EjecutarComando(sql, parametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Actualiza una especialidad existente en la base de datos
        /// </summary>
        private bool Actualizar(Especialidad especialidad)
        {
            string sql = @"UPDATE especialidades SET 
                          nombre = @nombre, area_medica = @area_medica, codigo_especialidad = @codigo_especialidad, 
                          duracion_consulta_minutos = @duracion_consulta_minutos, costo_consulta = @costo_consulta,
                          descripcion = @descripcion, activa = @activa
                          WHERE id = @id";
            
            var parametros = CrearParametrosEspecialidad(especialidad);
            var parametroId = new MySqlParameter("@id", especialidad.Id);
            var todosParametros = parametros.Concat(new[] { parametroId }).ToArray();
            
            int resultado = ConexionBD.EjecutarComando(sql, todosParametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Elimina una especialidad de la base de datos
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                // Verificar si tiene médicos asignados
                if (TieneMedicos(id))
                {
                    System.Windows.Forms.MessageBox.Show("No se puede eliminar la especialidad porque tiene médicos asignados.");
                    return false;
                }
                
                string sql = "DELETE FROM especialidades WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, new MySqlParameter("@id", id));
                
                if (resultado > 0)
                {
                    // Reorganizar IDs para mantener continuidad
                    ConexionBD.ReorganizarIDs("especialidades");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar especialidad: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Crea los parámetros MySql para una especialidad
        /// </summary>
        private MySqlParameter[] CrearParametrosEspecialidad(Especialidad especialidad)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@nombre", especialidad.Nombre?.Trim() ?? ""),
                new MySqlParameter("@area_medica", (object)especialidad.AreaMedica?.Trim() ?? DBNull.Value),
                new MySqlParameter("@codigo_especialidad", (object)especialidad.CodigoEspecialidad?.Trim() ?? DBNull.Value),
                new MySqlParameter("@duracion_consulta_minutos", especialidad.DuracionConsultaMinutos),
                new MySqlParameter("@costo_consulta", especialidad.CostoConsulta),
                new MySqlParameter("@descripcion", (object)especialidad.Descripcion?.Trim() ?? DBNull.Value),
                new MySqlParameter("@activa", especialidad.EstaActiva)
            };
        }
        
        /// <summary>
        /// Busca especialidades por nombre
        /// </summary>
        public List<Especialidad> BuscarPorNombre(string termino)
        {
            if (string.IsNullOrEmpty(termino))
                return new List<Especialidad>();
                
            var especialidades = new List<Especialidad>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT e.*, 
                           COUNT(m.id) as total_medicos,
                           COUNT(CASE WHEN m.disponible = 1 THEN 1 END) as medicos_disponibles
                    FROM especialidades e 
                    LEFT JOIN medicos m ON e.id = m.especialidad_id 
                    WHERE e.nombre LIKE @termino OR e.descripcion LIKE @termino
                    GROUP BY e.id, e.nombre, e.descripcion, e.activa
                    ORDER BY e.nombre", 
                    new MySqlParameter("@termino", $"%{termino}%")))
                {
                    while (reader?.Read() == true)
                    {
                        especialidades.Add(CrearEspecialidadDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al buscar especialidades: {ex.Message}");
            }
            return especialidades;
        }
        
        /// <summary>
        /// Obtiene especialidades activas
        /// </summary>
        public List<Especialidad> ObtenerActivas()
        {
            var especialidades = new List<Especialidad>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT e.*, 
                           COUNT(m.id) as total_medicos,
                           COUNT(CASE WHEN m.disponible = 1 THEN 1 END) as medicos_disponibles
                    FROM especialidades e 
                    LEFT JOIN medicos m ON e.id = m.especialidad_id 
                    WHERE e.activa = 1
                    GROUP BY e.id, e.nombre, e.descripcion, e.activa
                    ORDER BY e.nombre"))
                {
                    while (reader?.Read() == true)
                    {
                        especialidades.Add(CrearEspecialidadDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener especialidades activas: {ex.Message}");
            }
            return especialidades;
        }
        
        /// <summary>
        /// Cambia el estado activo de una especialidad
        /// </summary>
        public bool CambiarEstado(int id, bool activa)
        {
            try
            {
                string sql = "UPDATE especialidades SET activa = @activa WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@activa", activa),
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
        /// Verifica si existe un nombre de especialidad
        /// </summary>
        private bool ExisteNombre(string nombre, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(nombre))
                return false;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM especialidades WHERE nombre = @nombre AND id != @excludeId", 
                    new MySqlParameter("@nombre", nombre.Trim()),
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
                System.Windows.Forms.MessageBox.Show($"Error al verificar nombre: {ex.Message}");
            }
            return false;
        }
        
        /// <summary>
        /// Verifica si la especialidad tiene médicos asignados
        /// </summary>
        private bool TieneMedicos(int especialidadId)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM medicos WHERE especialidad_id = @especialidadId", 
                    new MySqlParameter("@especialidadId", especialidadId)))
                {
                    if (reader?.Read() == true)
                    {
                        return reader.GetInt32("count") > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al verificar médicos: {ex.Message}");
            }
            return false;
        }
        
        /// <summary>
        /// Obtiene estadísticas de especialidades
        /// </summary>
        public Dictionary<string, int> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, int>();
            
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT 
                        COUNT(*) as total,
                        SUM(CASE WHEN activa = 1 THEN 1 ELSE 0 END) as activas,
                        SUM(CASE WHEN activa = 0 THEN 1 ELSE 0 END) as inactivas
                    FROM especialidades"))
                {
                    if (reader?.Read() == true)
                    {
                        estadisticas["Total"] = reader.GetInt32("total");
                        estadisticas["Activas"] = reader.GetInt32("activas");
                        estadisticas["Inactivas"] = reader.GetInt32("inactivas");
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
        /// Filtra especialidades por estado
        /// </summary>
        public List<Especialidad> FiltrarPorEstado(bool activa)
        {
            var especialidades = new List<Especialidad>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT e.*, 
                           COUNT(m.id) as total_medicos,
                           COUNT(CASE WHEN m.disponible = 1 THEN 1 END) as medicos_disponibles
                    FROM especialidades e 
                    LEFT JOIN medicos m ON e.id = m.especialidad_id 
                    WHERE e.activa = @activa
                    GROUP BY e.id, e.nombre, e.descripcion, e.activa
                    ORDER BY e.nombre", 
                    new MySqlParameter("@activa", activa)))
                {
                    while (reader?.Read() == true)
                    {
                        especialidades.Add(CrearEspecialidadDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al filtrar por estado: {ex.Message}");
            }
            return especialidades;
        }
        
        /// <summary>
        /// Genera reporte de especialidades
        /// </summary>
        public string GenerarReporteEspecialidades()
        {
            var estadisticas = ObtenerEstadisticas();
            var reporte = "=== REPORTE DE ESPECIALIDADES ===\n";
            reporte += $"Total de especialidades: {estadisticas.GetValueOrDefault("Total", 0)}\n";
            reporte += $"Especialidades activas: {estadisticas.GetValueOrDefault("Activas", 0)}\n";
            reporte += $"Especialidades inactivas: {estadisticas.GetValueOrDefault("Inactivas", 0)}\n";
            return reporte;
        }
        
        /// <summary>
        /// Cuenta total de especialidades
        /// </summary>
        public int Contar()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Total", 0);
        }
        
        /// <summary>
        /// Cuenta especialidades activas
        /// </summary>
        public int ContarActivas()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Activas", 0);
        }
        
        /// <summary>
        /// Cuenta las subespecialidades de una especialidad específica
        /// </summary>
        public int ContarSubespecialidades(int especialidadId)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM subespecialidades WHERE especialidad_id = @especialidadId AND activa = 1", 
                    new MySqlParameter("@especialidadId", especialidadId)))
                {
                    if (reader?.Read() == true)
                    {
                        return reader.GetInt32("count");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al contar subespecialidades: {ex.Message}");
            }
            return 0;
        }
        
        /// <summary>
        /// Obtiene las subespecialidades de una especialidad específica
        /// </summary>
        public List<string> ObtenerSubespecialidades(int especialidadId)
        {
            var subespecialidades = new List<string>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT nombre FROM subespecialidades WHERE especialidad_id = @especialidadId AND activa = 1 ORDER BY nombre", 
                    new MySqlParameter("@especialidadId", especialidadId)))
                {
                    while (reader?.Read() == true)
                    {
                        subespecialidades.Add(reader.GetString("nombre"));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener subespecialidades: {ex.Message}");
            }
            return subespecialidades;
        }
        
        /// <summary>
        /// Agrega una nueva subespecialidad a una especialidad
        /// </summary>
        public bool AgregarSubespecialidad(int especialidadId, string nombre)
        {
            try
            {
                if (string.IsNullOrEmpty(nombre?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("El nombre de la subespecialidad no puede estar vacío.");
                    return false;
                }
                
                // Verificar si ya existe la subespecialidad
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM subespecialidades WHERE especialidad_id = @especialidadId AND nombre = @nombre", 
                    new MySqlParameter("@especialidadId", especialidadId),
                    new MySqlParameter("@nombre", nombre.Trim())))
                {
                    if (reader?.Read() == true && reader.GetInt32("count") > 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Ya existe una subespecialidad con ese nombre.");
                        return false;
                    }
                }
                
                // Insertar la nueva subespecialidad
                string sql = "INSERT INTO subespecialidades (especialidad_id, nombre, activa) VALUES (@especialidadId, @nombre, 1)";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@especialidadId", especialidadId),
                    new MySqlParameter("@nombre", nombre.Trim()));
                
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al agregar subespecialidad: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Actualiza el nombre de una subespecialidad
        /// </summary>
        public bool ActualizarSubespecialidad(int especialidadId, string nombreAnterior, string nuevoNombre)
        {
            try
            {
                if (string.IsNullOrEmpty(nuevoNombre?.Trim()))
                {
                    System.Windows.Forms.MessageBox.Show("El nuevo nombre de la subespecialidad no puede estar vacío.");
                    return false;
                }
                
                // Verificar si ya existe una subespecialidad con el nuevo nombre
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM subespecialidades WHERE especialidad_id = @especialidadId AND nombre = @nuevoNombre AND nombre != @nombreAnterior", 
                    new MySqlParameter("@especialidadId", especialidadId),
                    new MySqlParameter("@nuevoNombre", nuevoNombre.Trim()),
                    new MySqlParameter("@nombreAnterior", nombreAnterior)))
                {
                    if (reader?.Read() == true && reader.GetInt32("count") > 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Ya existe una subespecialidad con ese nombre.");
                        return false;
                    }
                }
                
                // Actualizar el nombre de la subespecialidad
                string sql = "UPDATE subespecialidades SET nombre = @nuevoNombre WHERE especialidad_id = @especialidadId AND nombre = @nombreAnterior";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@nuevoNombre", nuevoNombre.Trim()),
                    new MySqlParameter("@especialidadId", especialidadId),
                    new MySqlParameter("@nombreAnterior", nombreAnterior));
                
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al actualizar subespecialidad: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Elimina una subespecialidad de una especialidad
        /// </summary>
        public bool EliminarSubespecialidad(int especialidadId, string nombre)
        {
            try
            {
                string sql = "DELETE FROM subespecialidades WHERE especialidad_id = @especialidadId AND nombre = @nombre";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@especialidadId", especialidadId),
                    new MySqlParameter("@nombre", nombre));
                
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar subespecialidad: {ex.Message}");
                return false;
            }
        }
    }
}
