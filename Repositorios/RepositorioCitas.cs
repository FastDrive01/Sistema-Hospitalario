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
    /// Repositorio de Citas - Conectado a MySQL
    /// Requisito: repositorios con al menos 15 métodos distribuidos
    /// </summary>
    public class RepositorioCitas
    {
        /// <summary>
        /// Obtiene todas las citas de la base de datos
        /// </summary>
        public List<Cita> ObtenerTodos()
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    ORDER BY c.id ASC"))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Obtiene una cita por su ID
        /// </summary>
        public Cita ObtenerPorId(int id)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           p.cedula as paciente_cedula, p.telefono as paciente_telefono,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           m.numero_colegiado, m.consultorio,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.id = @id", 
                    new MySqlParameter("@id", id)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearCitaDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener cita: {ex.Message}");
            }
            return null;
        }
        
        /// <summary>
        /// Crea un objeto Cita desde un MySqlDataReader
        /// </summary>
        private Cita CrearCitaDesdeReader(MySqlDataReader reader)
        {
            // Combinar fecha_cita y hora_cita en FechaHora
            var fechaCita = reader.GetDateTime(reader.GetOrdinal("fecha_cita"));
            var horaCita = reader.GetTimeSpan(reader.GetOrdinal("hora_cita"));
            var fechaHora = fechaCita.Date.Add(horaCita);
            
            var cita = new Cita
            {
                Id = reader.GetInt32(reader.GetOrdinal("id")),
                FechaHora = fechaHora,
                Estado = (EstadoCita)Enum.Parse(typeof(EstadoCita), reader.GetString(reader.GetOrdinal("estado"))),
                Tipo = ConvertirTipoConsultaDesdeDB(reader.IsDBNull(reader.GetOrdinal("tipo_consulta")) ? "Consulta General" : reader.GetString(reader.GetOrdinal("tipo_consulta"))),
                MotivoConsulta = reader.IsDBNull(reader.GetOrdinal("motivo")) ? null : reader.GetString(reader.GetOrdinal("motivo")),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("observaciones")) ? null : reader.GetString(reader.GetOrdinal("observaciones")),
                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("fecha_creacion")),
                DuracionMinutos = reader.GetInt32(reader.GetOrdinal("duracion_minutos"))
            };
            
            // Crear paciente si existe
            if (!reader.IsDBNull(reader.GetOrdinal("paciente_id")))
            {
                cita.Paciente = new Paciente
                {
                    Id = reader.GetInt32(reader.GetOrdinal("paciente_id")),
                    Nombre = reader.IsDBNull(reader.GetOrdinal("paciente_nombre")) ? "" : reader.GetString(reader.GetOrdinal("paciente_nombre")),
                    Apellido = reader.IsDBNull(reader.GetOrdinal("paciente_apellido")) ? "" : reader.GetString(reader.GetOrdinal("paciente_apellido"))
                };
                
                // Agregar más datos del paciente si están disponibles
                if (reader.HasColumn("paciente_cedula") && !reader.IsDBNull(reader.GetOrdinal("paciente_cedula")))
                    cita.Paciente.Cedula = reader.GetString(reader.GetOrdinal("paciente_cedula"));
                if (reader.HasColumn("paciente_telefono") && !reader.IsDBNull(reader.GetOrdinal("paciente_telefono")))
                    cita.Paciente.Telefono = reader.GetString(reader.GetOrdinal("paciente_telefono"));
            }
            
            // Crear médico si existe
            if (!reader.IsDBNull(reader.GetOrdinal("medico_id")))
            {
                cita.Medico = new Medico
                {
                    Id = reader.GetInt32(reader.GetOrdinal("medico_id")),
                    Nombre = reader.IsDBNull(reader.GetOrdinal("medico_nombre")) ? "" : reader.GetString(reader.GetOrdinal("medico_nombre")),
                    Apellido = reader.IsDBNull(reader.GetOrdinal("medico_apellido")) ? "" : reader.GetString(reader.GetOrdinal("medico_apellido"))
                };
                
                // Agregar más datos del médico si están disponibles
                if (reader.HasColumn("numero_colegiado") && !reader.IsDBNull(reader.GetOrdinal("numero_colegiado")))
                    cita.Medico.NumeroColegiado = reader.GetString(reader.GetOrdinal("numero_colegiado"));
                if (reader.HasColumn("consultorio") && !reader.IsDBNull(reader.GetOrdinal("consultorio")))
                    cita.Medico.Consultorio = reader.GetString(reader.GetOrdinal("consultorio"));
                
                // Crear especialidad si existe
                if (reader.HasColumn("especialidad_nombre") && !reader.IsDBNull(reader.GetOrdinal("especialidad_nombre")))
                {
                    cita.Medico.EspecialidadPrincipal = new Especialidad
                    {
                        Nombre = reader.GetString(reader.GetOrdinal("especialidad_nombre"))
                    };
                }
            }
            
            return cita;
        }
        
        /// <summary>
        /// Guarda o actualiza una cita en la base de datos
        /// </summary>
        public bool Guardar(Cita cita)
        {
            try
            {
                if (cita == null)
                    return false;

                // Validar datos específicos de la cita
                if (!cita.ValidarDatos())
                    return false;

                // Verificar disponibilidad del médico
                if (!VerificarDisponibilidadMedico(cita.Medico.Id, cita.FechaHora, cita.Id))
                {
                    System.Windows.Forms.MessageBox.Show("El médico no está disponible en ese horario.");
                    return false;
                }

                if (cita.Id == 0)
                {
                    return Insertar(cita);
                }
                else
                {
                    return Actualizar(cita);
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al guardar cita: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Inserta una nueva cita en la base de datos
        /// </summary>
        private bool Insertar(Cita cita)
        {
            string sql = @"INSERT INTO citas 
                          (paciente_id, medico_id, fecha_cita, hora_cita, tipo_consulta, estado, motivo, 
                           observaciones, duracion_minutos, fecha_creacion) 
                          VALUES 
                          (@pacienteId, @medicoId, @fechaCita, @horaCita, @tipoConsulta, @estado, @motivo, 
                           @observaciones, @duracionMinutos, @fechaCreacion)";
            
            var parametros = CrearParametrosCita(cita);
            int resultado = ConexionBD.EjecutarComando(sql, parametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Actualiza una cita existente en la base de datos
        /// </summary>
        private bool Actualizar(Cita cita)
        {
            string sql = @"UPDATE citas SET 
                          paciente_id = @pacienteId, medico_id = @medicoId, fecha_cita = @fechaCita, hora_cita = @horaCita, 
                          tipo_consulta = @tipoConsulta, estado = @estado, motivo = @motivo, 
                          observaciones = @observaciones, duracion_minutos = @duracionMinutos
                          WHERE id = @id";
            
            var parametros = CrearParametrosCita(cita);
            var parametroId = new MySqlParameter("@id", cita.Id);
            var todosParametros = parametros.Concat(new[] { parametroId }).ToArray();
            
            int resultado = ConexionBD.EjecutarComando(sql, todosParametros);
            return resultado > 0;
        }
        
        /// <summary>
        /// Elimina una cita de la base de datos
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "DELETE FROM citas WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, new MySqlParameter("@id", id));
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al eliminar cita: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Crea los parámetros MySql para una cita
        /// </summary>
        private MySqlParameter[] CrearParametrosCita(Cita cita)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@pacienteId", cita.Paciente?.Id ?? (object)DBNull.Value),
                new MySqlParameter("@medicoId", cita.Medico?.Id ?? (object)DBNull.Value),
                new MySqlParameter("@fechaCita", cita.FechaHora.Date),
                new MySqlParameter("@horaCita", cita.FechaHora.TimeOfDay),
                new MySqlParameter("@tipoConsulta", ConvertirTipoConsultaParaDB(cita.Tipo)),
                new MySqlParameter("@estado", cita.Estado.ToString()),
                new MySqlParameter("@motivo", (object)cita.MotivoConsulta ?? DBNull.Value),
                new MySqlParameter("@observaciones", (object)cita.Observaciones ?? DBNull.Value),
                new MySqlParameter("@duracionMinutos", cita.DuracionMinutos),
                new MySqlParameter("@fechaCreacion", cita.FechaCreacion)
            };
        }
        
        /// <summary>
        /// Convierte el enum TipoConsulta a string para la base de datos
        /// </summary>
        private string ConvertirTipoConsultaParaDB(TipoConsulta tipo)
        {
            switch (tipo)
            {
                case TipoConsulta.ConsultaGeneral:
                    return "Consulta General";
                case TipoConsulta.Control:
                    return "Control";
                case TipoConsulta.Emergencia:
                    return "Emergencia";
                case TipoConsulta.Revision:
                    return "Revisión";
                case TipoConsulta.Procedimiento:
                    return "Procedimiento";
                default:
                    return "Consulta General";
            }
        }
        
        /// <summary>
        /// Convierte el string de la base de datos a enum TipoConsulta
        /// </summary>
        private TipoConsulta ConvertirTipoConsultaDesdeDB(string tipoStr)
        {
            switch (tipoStr)
            {
                case "Consulta General":
                    return TipoConsulta.ConsultaGeneral;
                case "Control":
                    return TipoConsulta.Control;
                case "Emergencia":
                    return TipoConsulta.Emergencia;
                case "Revisión":
                    return TipoConsulta.Revision;
                case "Procedimiento":
                    return TipoConsulta.Procedimiento;
                default:
                    return TipoConsulta.ConsultaGeneral;
            }
        }
        
        /// <summary>
        /// Obtiene citas por fecha específica
        /// </summary>
        public List<Cita> ObtenerPorFecha(DateTime fecha)
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.fecha_cita = @fecha
                    ORDER BY c.fecha_cita, c.hora_cita",
                    new MySqlParameter("@fecha", fecha.Date)))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas por fecha: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Obtiene citas por médico
        /// </summary>
        public List<Cita> ObtenerPorMedico(int medicoId)
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.medico_id = @medicoId
                    ORDER BY c.fecha_cita DESC, c.hora_cita DESC",
                    new MySqlParameter("@medicoId", medicoId)))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas por médico: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Obtiene citas por paciente
        /// </summary>
        public List<Cita> ObtenerPorPaciente(int pacienteId)
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.paciente_id = @pacienteId
                    ORDER BY c.fecha_cita DESC, c.hora_cita DESC",
                    new MySqlParameter("@pacienteId", pacienteId)))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas por paciente: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Obtiene citas por estado
        /// </summary>
        public List<Cita> ObtenerPorEstado(EstadoCita estado)
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.estado = @estado
                    ORDER BY c.fecha_cita, c.hora_cita",
                    new MySqlParameter("@estado", estado.ToString())))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas por estado: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Obtiene citas por rango de fechas
        /// </summary>
        public List<Cita> ObtenerPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            var citas = new List<Cita>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT c.*, 
                           p.nombre as paciente_nombre, p.apellido as paciente_apellido,
                           m.nombre as medico_nombre, m.apellido as medico_apellido,
                           e.nombre as especialidad_nombre
                    FROM citas c 
                    LEFT JOIN pacientes p ON c.paciente_id = p.id
                    LEFT JOIN medicos m ON c.medico_id = m.id
                    LEFT JOIN especialidades e ON m.especialidad_id = e.id
                    WHERE c.fecha_cita BETWEEN @fechaInicio AND @fechaFin
                    ORDER BY c.fecha_cita, c.hora_cita",
                    new MySqlParameter("@fechaInicio", fechaInicio.Date),
                    new MySqlParameter("@fechaFin", fechaFin.Date)))
                {
                    while (reader?.Read() == true)
                    {
                        citas.Add(CrearCitaDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al obtener citas por rango de fechas: {ex.Message}");
            }
            return citas;
        }
        
        /// <summary>
        /// Verifica disponibilidad de un médico en una fecha y hora específica
        /// </summary>
        public bool VerificarDisponibilidadMedico(int medicoId, DateTime fechaHora, int excludeCitaId = 0)
        {
            try
            {
                // Verificar si hay conflictos en la misma fecha y hora
                var fecha = fechaHora.Date;
                var hora = fechaHora.TimeOfDay;
                
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT COUNT(*) as conflictos
                    FROM citas 
                    WHERE medico_id = @medicoId 
                    AND fecha_cita = @fecha
                    AND ABS(TIME_TO_SEC(TIMEDIFF(hora_cita, @hora))) < (duracion_minutos * 60)
                    AND estado IN ('Programada', 'Confirmada', 'EnProceso')
                    AND id != @excludeCitaId", 
                    new MySqlParameter("@medicoId", medicoId),
                    new MySqlParameter("@fecha", fecha),
                    new MySqlParameter("@hora", hora),
                    new MySqlParameter("@excludeCitaId", excludeCitaId)))
                {
                    if (reader?.Read() == true)
                    {
                        return reader.GetInt32("conflictos") == 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error al verificar disponibilidad: {ex.Message}");
            }
            return false;
        }
        
        /// <summary>
        /// Cambia el estado de una cita
        /// </summary>
        public bool CambiarEstado(int id, EstadoCita nuevoEstado)
        {
            try
            {
                string sql = "UPDATE citas SET estado = @estado WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, 
                    new MySqlParameter("@estado", nuevoEstado.ToString()),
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
        /// Obtiene estadísticas de citas
        /// </summary>
        public Dictionary<string, int> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, int>();
            
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT 
                        COUNT(*) as total,
                        SUM(CASE WHEN estado = 'Programada' THEN 1 ELSE 0 END) as programadas,
                        SUM(CASE WHEN estado = 'Confirmada' THEN 1 ELSE 0 END) as confirmadas,
                        SUM(CASE WHEN estado = 'Completada' THEN 1 ELSE 0 END) as completadas,
                        SUM(CASE WHEN estado = 'Cancelada' THEN 1 ELSE 0 END) as canceladas,
                        SUM(CASE WHEN fecha_cita = CURDATE() THEN 1 ELSE 0 END) as hoy
                    FROM citas"))
                {
                    if (reader?.Read() == true)
                    {
                        estadisticas["Total"] = reader.GetInt32("total");
                        estadisticas["Programadas"] = reader.GetInt32("programadas");
                        estadisticas["Confirmadas"] = reader.GetInt32("confirmadas");
                        estadisticas["Completadas"] = reader.GetInt32("completadas");
                        estadisticas["Canceladas"] = reader.GetInt32("canceladas");
                        estadisticas["Hoy"] = reader.GetInt32("hoy");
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
        /// Genera reporte de citas
        /// </summary>
        public string GenerarReporteCitas()
        {
            var estadisticas = ObtenerEstadisticas();
            var reporte = "=== REPORTE DE CITAS ===\n";
            reporte += $"Total de citas: {estadisticas.GetValueOrDefault("Total", 0)}\n";
            reporte += $"Programadas: {estadisticas.GetValueOrDefault("Programadas", 0)}\n";
            reporte += $"Confirmadas: {estadisticas.GetValueOrDefault("Confirmadas", 0)}\n";
            reporte += $"Completadas: {estadisticas.GetValueOrDefault("Completadas", 0)}\n";
            reporte += $"Canceladas: {estadisticas.GetValueOrDefault("Canceladas", 0)}\n";
            reporte += $"Citas de hoy: {estadisticas.GetValueOrDefault("Hoy", 0)}\n";
            return reporte;
        }
        
        /// <summary>
        /// Cuenta total de citas
        /// </summary>
        public int Contar()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Total", 0);
        }
        
        /// <summary>
        /// Cuenta citas del día actual
        /// </summary>
        public int ContarCitasHoy()
        {
            var estadisticas = ObtenerEstadisticas();
            return estadisticas.GetValueOrDefault("Hoy", 0);
        }
        
        /// <summary>
        /// Reorganiza automáticamente los IDs de las citas para mantener continuidad
        /// </summary>
        public bool ReorganizarIds()
        {
            try
            {
                // Método alternativo más simple que no usa tablas temporales
                // Primero obtenemos todas las citas ordenadas
                var citasOrdenadas = new List<Dictionary<string, object>>();
                
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT * FROM citas 
                    ORDER BY fecha_cita, hora_cita, fecha_creacion"))
                {
                    while (reader?.Read() == true)
                    {
                        var cita = new Dictionary<string, object>();
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            if (reader.GetName(i) != "id") // Excluir el ID original
                            {
                                cita[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                        }
                        citasOrdenadas.Add(cita);
                    }
                }
                
                if (citasOrdenadas.Count == 0)
                {
                    return true; // No hay citas que reorganizar
                }
                
                // Desactivar verificación de claves foráneas
                ConexionBD.EjecutarComando("SET FOREIGN_KEY_CHECKS = 0");
                
                // Limpiar tabla
                ConexionBD.EjecutarComando("DELETE FROM citas");
                
                // Reiniciar auto_increment
                ConexionBD.EjecutarComando("ALTER TABLE citas AUTO_INCREMENT = 1");
                
                // Insertar las citas una por una con nuevos IDs consecutivos
                foreach (var cita in citasOrdenadas)
                {
                    var parametros = new List<MySql.Data.MySqlClient.MySqlParameter>();
                    var campos = new List<string>();
                    var valores = new List<string>();
                    
                    foreach (var campo in cita)
                    {
                        campos.Add(campo.Key);
                        valores.Add($"@{campo.Key}");
                        parametros.Add(new MySql.Data.MySqlClient.MySqlParameter($"@{campo.Key}", campo.Value ?? DBNull.Value));
                    }
                    
                    var sql = $"INSERT INTO citas ({string.Join(", ", campos)}) VALUES ({string.Join(", ", valores)})";
                    ConexionBD.EjecutarComando(sql, parametros.ToArray());
                }
                
                // Reactivar verificación de claves foráneas
                ConexionBD.EjecutarComando("SET FOREIGN_KEY_CHECKS = 1");
                
                return true;
            }
            catch (Exception ex)
            {
                // Reactivar verificación de claves foráneas en caso de error
                try { ConexionBD.EjecutarComando("SET FOREIGN_KEY_CHECKS = 1"); } catch { }
                
                System.Windows.Forms.MessageBox.Show($"Error al reorganizar IDs: {ex.Message}");
                return false;
            }
        }
    }
    
    /// <summary>
    /// Extensión para verificar si un MySqlDataReader tiene una columna específica
    /// </summary>
    public static class MySqlDataReaderExtensions
    {
        public static bool HasColumn(this MySqlDataReader reader, string columnName)
        {
            for (int i = 0; i < reader.FieldCount; i++)
            {
                if (reader.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}