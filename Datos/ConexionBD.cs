using System;
using MySql.Data.MySqlClient;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace SistemaHospitalario.Datos
{
    public static class ConexionBD
    {
        // ========================================
        // CONFIGURACIÓN DE CONEXIÓN A BASE DE DATOS
        // ========================================
        
        // Datos de conexión - MODIFICA ESTOS VALORES SEGÚN TU CONFIGURACIÓN
        private static readonly string SERVIDOR = "localhost";
        private static readonly string PUERTO = "3306";
        private static readonly string BASE_DATOS = "sistema_hospitalario";
        private static readonly string USUARIO = "root";
        private static readonly string PASSWORD = ""; // Cambia por tu contraseña
        
        // ========================================
        // CADENA DE CONEXIÓN
        // ========================================
        
        private static string CadenaConexion => 
            $"Server={SERVIDOR};Port={PUERTO};Database={BASE_DATOS};Uid={USUARIO};Pwd={PASSWORD};";
        
        // ========================================
        // MÉTODOS DE CONEXIÓN
        // ========================================
        
        /// <summary>
        /// Obtiene una nueva conexión a la base de datos
        /// </summary>
        /// <returns>Conexión MySqlConnection</returns>
        public static MySqlConnection ObtenerConexion()
        {
            try
            {
                var conexion = new MySqlConnection(CadenaConexion);
                return conexion;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear conexión: {ex.Message}", 
                              "Error de Conexión", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return null;
            }
        }
        
        /// <summary>
        /// Prueba la conexión a la base de datos
        /// </summary>
        /// <returns>True si la conexión es exitosa</returns>
        public static bool ProbarConexion()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        return conexion.State == System.Data.ConnectionState.Open;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al probar conexión: {ex.Message}", 
                              "Error de Conexión", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return false;
            }
        }
        
        /// <summary>
        /// Obtiene información sobre el estado de la base de datos
        /// </summary>
        /// <returns>String con información de la BD</returns>
        public static string ObtenerInformacionBD()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        
                        var info = "Información de la Base de Datos:\n";
                        info += "=====================================\n";
                        info += $"Servidor: {conexion.DataSource}\n";
                        info += $"Base de Datos: {conexion.Database}\n";
                        info += $"Versión del Servidor: {conexion.ServerVersion}\n";
                        info += $"Estado de Conexión: {conexion.State}\n";
                        info += $"Tiempo de Conexión: {DateTime.Now:yyyy-MM-dd HH:mm:ss}\n";
                        
                        return info;
                    }
                }
                return "No se pudo obtener información de la base de datos.";
            }
            catch (Exception ex)
            {
                return $"Error al obtener información: {ex.Message}";
            }
        }
        
        /// <summary>
        /// Actualiza la estructura de la base de datos si es necesario
        /// </summary>
        /// <returns>True si la actualización es exitosa</returns>
        public static bool ActualizarEstructuraBD()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        
                        // Actualizar columnas de colores si es necesario
                        string[] sqlActualizar = {
                            "ALTER TABLE configuracion_sistema MODIFY COLUMN color_primario VARCHAR(20) DEFAULT '#ADD8E6'",
                            "ALTER TABLE configuracion_sistema MODIFY COLUMN color_secundario VARCHAR(20) DEFAULT '#90EE90'",
                            "ALTER TABLE configuracion_sistema MODIFY COLUMN color_fondo VARCHAR(20) DEFAULT '#FFFFFF'"
                        };
                        
                        foreach (var sql in sqlActualizar)
                        {
                            try
                            {
                                using (var comando = new MySqlCommand(sql, conexion))
                                {
                                    comando.ExecuteNonQuery();
                                }
                            }
                            catch
                            {
                                // Ignorar errores si la columna ya tiene el tamaño correcto
                            }
                        }
                        
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al actualizar estructura BD: {ex.Message}");
                return false;
            }
        }
        
        /// <summary>
        /// Inicializa la base de datos creando las tablas necesarias
        /// </summary>
        /// <returns>True si la inicialización es exitosa</returns>
        public static bool InicializarBaseDatos()
        {
            try
            {
                // Leer y ejecutar el esquema completo desde el archivo SQL
                string scriptSQL = System.IO.File.ReadAllText("SQL/esquema_completo_hospitalario.sql");
                return EjecutarScript(scriptSQL);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al leer el script SQL: {ex.Message}");
                // Fallback a creación manual si no se encuentra el archivo
                return InicializarBaseDatosManual();
            }
        }
        
        /// <summary>
        /// Ejecuta un script SQL completo
        /// </summary>
        /// <param name="script">Script SQL a ejecutar</param>
        /// <returns>True si la ejecución es exitosa</returns>
        private static bool EjecutarScript(string script)
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        
                        // Dividir el script en comandos individuales
                        string[] comandos = script.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                        
                        foreach (string comando in comandos)
                        {
                            string cmd = comando.Trim();
                            if (!string.IsNullOrEmpty(cmd) && 
                                !cmd.StartsWith("--") && 
                                !cmd.StartsWith("SHOW") && 
                                !cmd.StartsWith("SELECT 'Esquema"))
                            {
                                try
                                {
                                    using (var mysqlCmd = new MySqlCommand(cmd, conexion))
                                    {
                                        mysqlCmd.ExecuteNonQuery();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Error en comando SQL: {cmd} - Error: {ex.Message}");
                                }
                            }
                        }
                        
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar script SQL: {ex.Message}", 
                              "Error de Base de Datos", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return false;
            }
        }
        
        /// <summary>
        /// Inicialización manual como fallback
        /// </summary>
        /// <returns>True si la inicialización es exitosa</returns>
        private static bool InicializarBaseDatosManual()
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        
                        // Crear tabla de configuración si no existe
                        string sqlCrearTabla = @"
                        CREATE TABLE IF NOT EXISTS configuracion_sistema (
                            id INT PRIMARY KEY AUTO_INCREMENT,
                            nombre_hospital VARCHAR(255) NOT NULL,
                            direccion_hospital TEXT,
                            telefono_hospital VARCHAR(50),
                            email_contacto VARCHAR(100),
                            sitio_web VARCHAR(100),
                            nit VARCHAR(50),
                            idioma VARCHAR(50) DEFAULT 'Español',
                            backup_automatico BOOLEAN DEFAULT FALSE,
                            dias_entre_backups INT DEFAULT 7,
                            log_actividades BOOLEAN DEFAULT TRUE,
                            tema VARCHAR(50) DEFAULT 'Claro',
                            modo_oscuro BOOLEAN DEFAULT FALSE,
                            fuente_sistema VARCHAR(50) DEFAULT 'Arial',
                            tamano_fuente INT DEFAULT 12,
                            animaciones_habilitadas BOOLEAN DEFAULT TRUE,
                            velocidad_animacion INT DEFAULT 5,
                            sonidos_habilitados BOOLEAN DEFAULT TRUE,
                            volumen_sonidos INT DEFAULT 50,
                            color_primario VARCHAR(20) DEFAULT '#ADD8E6',
                            color_secundario VARCHAR(20) DEFAULT '#90EE90',
                            color_fondo VARCHAR(20) DEFAULT '#FFFFFF',
                            tiempo_sesion_minutos INT DEFAULT 60,
                            max_intentos_login INT DEFAULT 3,
                            validacion_segura BOOLEAN DEFAULT TRUE,
                            cifrar_datos BOOLEAN DEFAULT TRUE,
                            auditoria_completa BOOLEAN DEFAULT TRUE,
                            notificacion_accesos BOOLEAN DEFAULT TRUE,
                            servidor_bd VARCHAR(100) DEFAULT 'localhost',
                            nombre_bd VARCHAR(100) DEFAULT 'sistema_hospitalario',
                            usuario_bd VARCHAR(100) DEFAULT 'root',
                            password_bd VARCHAR(255) DEFAULT '',
                            fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                            fecha_actualizacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
                        )";
                        
                        using (var comando = new MySqlCommand(sqlCrearTabla, conexion))
                        {
                            comando.ExecuteNonQuery();
                        }
                        
                        // Crear tabla para usuarios bloqueados
                        string sqlUsuariosBloqueados = @"
                        CREATE TABLE IF NOT EXISTS usuarios_bloqueados (
                            id INT PRIMARY KEY AUTO_INCREMENT,
                            email_usuario VARCHAR(255) NOT NULL,
                            fecha_bloqueo TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                            razon_bloqueo TEXT
                        )";
                        
                        using (var comando = new MySqlCommand(sqlUsuariosBloqueados, conexion))
                        {
                            comando.ExecuteNonQuery();
                        }
                        
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar base de datos: {ex.Message}", 
                              "Error de Inicialización", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return false;
            }
        }
        
        /// <summary>
        /// Ejecuta un comando SQL y retorna el número de filas afectadas
        /// </summary>
        /// <param name="sql">Comando SQL a ejecutar</param>
        /// <param name="parametros">Parámetros del comando</param>
        /// <returns>Número de filas afectadas</returns>
        public static int EjecutarComando(string sql, params MySqlParameter[] parametros)
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        using (var comando = new MySqlCommand(sql, conexion))
                        {
                            if (parametros != null)
                            {
                                comando.Parameters.AddRange(parametros);
                            }
                            return comando.ExecuteNonQuery();
                        }
                    }
                }
                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar comando: {ex.Message}", 
                              "Error de Base de Datos", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return 0;
            }
        }
        
        /// <summary>
        /// Ejecuta una consulta SQL y retorna un MySqlDataReader
        /// IMPORTANTE: El caller debe cerrar el reader y la conexión
        /// </summary>
        /// <param name="sql">Consulta SQL</param>
        /// <param name="parametros">Parámetros de la consulta</param>
        /// <returns>MySqlDataReader con los resultados</returns>
        public static MySqlDataReader EjecutarConsulta(string sql, params MySqlParameter[] parametros)
        {
            try
            {
                var conexion = ObtenerConexion();
                if (conexion != null)
                {
                    conexion.Open();
                    var comando = new MySqlCommand(sql, conexion);
                    if (parametros != null)
                    {
                        comando.Parameters.AddRange(parametros);
                    }
                    return comando.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ejecutar consulta: {ex.Message}", 
                              "Error de Base de Datos", 
                              MessageBoxButtons.OK, 
                              MessageBoxIcon.Error);
                return null;
            }
        }
        
        /// <summary>
        /// Reorganiza los IDs de una tabla para que sean continuos
        /// </summary>
        /// <param name="nombreTabla">Nombre de la tabla</param>
        /// <returns>True si la reorganización fue exitosa</returns>
        public static bool ReorganizarIDs(string nombreTabla)
        {
            try
            {
                using (var conexion = ObtenerConexion())
                {
                    if (conexion != null)
                    {
                        conexion.Open();
                        
                        // Obtener todos los registros ordenados por ID
                        var registros = new List<Dictionary<string, object>>();
                        
                        // 1. Leer todos los datos
                        using (var readCmd = new MySqlCommand($"SELECT * FROM {nombreTabla} ORDER BY id", conexion))
                        using (var reader = readCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var registro = new Dictionary<string, object>();
                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    var nombreColumna = reader.GetName(i);
                                    var valor = reader.IsDBNull(i) ? null : reader.GetValue(i);
                                    registro[nombreColumna] = valor;
                                }
                                registros.Add(registro);
                            }
                        }
                        
                        if (registros.Count == 0) return true; // No hay registros que reorganizar
                        
                        // 2. Deshabilitar checks de claves foráneas
                        using (var cmd = new MySqlCommand("SET FOREIGN_KEY_CHECKS = 0", conexion))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        
                        // 3. Eliminar todos los registros
                        using (var deleteCmd = new MySqlCommand($"DELETE FROM {nombreTabla}", conexion))
                        {
                            deleteCmd.ExecuteNonQuery();
                        }
                        
                        // 4. Reinsertar con IDs consecutivos
                        int nuevoId = 1;
                        foreach (var registro in registros)
                        {
                            // Construir la consulta INSERT
                            var columnas = registro.Keys.Where(k => k != "id").ToList();
                            var columnasStr = string.Join(", ", columnas);
                            var parametrosStr = string.Join(", ", columnas.Select(c => $"@{c}"));
                            
                            var insertSql = $"INSERT INTO {nombreTabla} (id, {columnasStr}) VALUES (@id, {parametrosStr})";
                            
                            using (var insertCmd = new MySqlCommand(insertSql, conexion))
                            {
                                insertCmd.Parameters.AddWithValue("@id", nuevoId);
                                
                                foreach (var columna in columnas)
                                {
                                    insertCmd.Parameters.AddWithValue($"@{columna}", registro[columna] ?? DBNull.Value);
                                }
                                
                                insertCmd.ExecuteNonQuery();
                            }
                            
                            nuevoId++;
                        }
                        
                        // 5. Resetear AUTO_INCREMENT
                        using (var resetCmd = new MySqlCommand($"ALTER TABLE {nombreTabla} AUTO_INCREMENT = {nuevoId}", conexion))
                        {
                            resetCmd.ExecuteNonQuery();
                        }
                        
                        // 6. Rehabilitar checks de claves foráneas
                        using (var cmd = new MySqlCommand("SET FOREIGN_KEY_CHECKS = 1", conexion))
                        {
                            cmd.ExecuteNonQuery();
                        }
                        
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                // Si hay error, loguear pero no mostrar al usuario para evitar interrupciones
                System.Diagnostics.Debug.WriteLine($"Error al reorganizar IDs: {ex.Message}");
                return false;
            }
        }
    }
    
    /// <summary>
    /// Extensiones para MySqlDataReader
    /// </summary>
    public static class MySqlDataReaderExtensions
    {
        /// <summary>
        /// Verifica si el DataReader tiene una columna específica
        /// </summary>
        /// <param name="reader">El MySqlDataReader</param>
        /// <param name="columnName">Nombre de la columna</param>
        /// <returns>True si la columna existe</returns>
        public static bool HasColumn(this MySqlDataReader reader, string columnName)
        {
            try
            {
                return reader.GetOrdinal(columnName) >= 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
