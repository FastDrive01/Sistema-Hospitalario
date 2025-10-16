using System;
using System.Drawing;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using SistemaHospitalario.Datos;

namespace SistemaHospitalario.Modelos
{
    public class ConfiguracionSistema
    {
        // Configuración General
        public string NombreHospital { get; set; } = "Hospital General";
        public string DireccionHospital { get; set; } = "";
        public string TelefonoHospital { get; set; } = "";
        public string EmailContacto { get; set; } = "";
        public string SitioWeb { get; set; } = "";
        public string NIT { get; set; } = "";
        public string Idioma { get; set; } = "Español";
        public bool BackupAutomatico { get; set; } = false;
        public int DiasEntreBackups { get; set; } = 7;
        public bool LogActividades { get; set; } = true;

        // Configuración de Apariencia
        public string Tema { get; set; } = "Claro";
        public bool ModoOscuro { get; set; } = false;
        public string FuenteSistema { get; set; } = "Arial";
        public int TamanoFuente { get; set; } = 12;
        public bool AnimacionesHabilitadas { get; set; } = true;
        public int VelocidadAnimacion { get; set; } = 5;
        public bool SonidosHabilitados { get; set; } = true;
        public int VolumenSonidos { get; set; } = 50;
        public string ColorPrimario { get; set; } = "#ADD8E6"; // LightBlue
        public string ColorSecundario { get; set; } = "#90EE90"; // LightGreen
        public string ColorFondo { get; set; } = "#FFFFFF"; // White

        // Configuración de Seguridad
        public int TiempoSesionMinutos { get; set; } = 60;
        public int MaxIntentosLogin { get; set; } = 3;
        public bool ValidacionSegura { get; set; } = true;
        public bool CifrarDatos { get; set; } = true;
        public bool AuditoriaCompleta { get; set; } = true;
        public bool NotificacionAccesos { get; set; } = true;
        public List<string> UsuariosBloqueados { get; set; } = new List<string>();

        // Configuración de Base de Datos
        public string ServidorBD { get; set; } = "localhost";
        public string NombreBD { get; set; } = "SistemaHospitalario";
        public string UsuarioBD { get; set; } = "admin";
        public string PasswordBD { get; set; } = "password";
        public string CadenaConexion { get; set; } = "";
        public DateTime UltimaOptimizacion { get; set; } = DateTime.Now.AddDays(-1);
        public DateTime UltimoBackup { get; set; } = DateTime.Now.AddDays(-1);

        // ID de la configuración en la base de datos
        public int Id { get; set; } = 0;

        /// <summary>
        /// Carga la configuración desde la base de datos MySQL
        /// </summary>
        /// <returns>Configuración del sistema</returns>
        public static ConfiguracionSistema CargarConfiguracion()
        {
            try
            {
                // Inicializar la base de datos si es necesario
                ConexionBD.InicializarBaseDatos();
                
                // Actualizar estructura si es necesario
                ConexionBD.ActualizarEstructuraBD();
                
                string sql = "SELECT * FROM configuracion_sistema ORDER BY id DESC LIMIT 1";
                
                using (var reader = ConexionBD.EjecutarConsulta(sql))
                {
                    if (reader != null && reader.Read())
                    {
                        var config = new ConfiguracionSistema();
                        
                        config.Id = reader.GetInt32("id");
                        config.NombreHospital = reader.GetString("nombre_hospital");
                        config.DireccionHospital = reader["direccion_hospital"] as string ?? "";
                        config.TelefonoHospital = reader["telefono_hospital"] as string ?? "";
                        config.EmailContacto = reader["email_contacto"] as string ?? "";
                        config.SitioWeb = reader["sitio_web"] as string ?? "";
                        config.NIT = reader["nit"] as string ?? "";
                        config.Idioma = reader.GetString("idioma");
                        config.BackupAutomatico = reader.GetBoolean("backup_automatico");
                        config.DiasEntreBackups = reader.GetInt32("dias_entre_backups");
                        config.LogActividades = reader.GetBoolean("log_actividades");
                        
                        config.Tema = reader.GetString("tema");
                        config.ModoOscuro = reader.GetBoolean("modo_oscuro");
                        config.FuenteSistema = reader.GetString("fuente_sistema");
                        config.TamanoFuente = reader.GetInt32("tamano_fuente");
                        config.AnimacionesHabilitadas = reader.GetBoolean("animaciones_habilitadas");
                        config.VelocidadAnimacion = reader.GetInt32("velocidad_animacion");
                        config.SonidosHabilitados = reader.GetBoolean("sonidos_habilitados");
                        config.VolumenSonidos = reader.GetInt32("volumen_sonidos");
                        config.ColorPrimario = reader.GetString("color_primario");
                        config.ColorSecundario = reader.GetString("color_secundario");
                        config.ColorFondo = reader.GetString("color_fondo");
                        
                        config.TiempoSesionMinutos = reader.GetInt32("tiempo_sesion_minutos");
                        config.MaxIntentosLogin = reader.GetInt32("max_intentos_login");
                        config.ValidacionSegura = reader.GetBoolean("validacion_segura");
                        config.CifrarDatos = reader.GetBoolean("cifrar_datos");
                        config.AuditoriaCompleta = reader.GetBoolean("auditoria_completa");
                        config.NotificacionAccesos = reader.GetBoolean("notificacion_accesos");
                        
                        config.ServidorBD = reader.GetString("servidor_bd");
                        config.NombreBD = reader.GetString("nombre_bd");
                        config.UsuarioBD = reader.GetString("usuario_bd");
                        config.PasswordBD = reader["password_bd"] as string ?? "";
                        
                        // Cargar usuarios bloqueados
                        config.CargarUsuariosBloqueados();
                        
                        return config;
                    }
                }
                
                // Si no hay configuración, crear una por defecto y guardarla
                var configDefecto = new ConfiguracionSistema();
                configDefecto.GuardarConfiguracion();
                return configDefecto;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al cargar configuración desde BD: {ex.Message}\nSe usarán valores por defecto.",
                    "Error de Configuración",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning
                );
                return new ConfiguracionSistema();
            }
        }

        /// <summary>
        /// Guarda la configuración en la base de datos MySQL
        /// </summary>
        /// <returns>True si se guardó exitosamente</returns>
        public bool GuardarConfiguracion()
        {
            try
            {
                string sql;
                List<MySqlParameter> parametros = new List<MySqlParameter>();
                
                if (Id == 0)
                {
                    // Insertar nueva configuración
                    sql = @"INSERT INTO configuracion_sistema 
                           (nombre_hospital, direccion_hospital, telefono_hospital, email_contacto, sitio_web, nit, 
                            idioma, backup_automatico, dias_entre_backups, log_actividades,
                            tema, modo_oscuro, fuente_sistema, tamano_fuente, animaciones_habilitadas, 
                            velocidad_animacion, sonidos_habilitados, volumen_sonidos, 
                            color_primario, color_secundario, color_fondo,
                            tiempo_sesion_minutos, max_intentos_login, validacion_segura, 
                            cifrar_datos, auditoria_completa, notificacion_accesos,
                            servidor_bd, nombre_bd, usuario_bd, password_bd)
                           VALUES 
                           (@nombre_hospital, @direccion_hospital, @telefono_hospital, @email_contacto, @sitio_web, @nit,
                            @idioma, @backup_automatico, @dias_entre_backups, @log_actividades,
                            @tema, @modo_oscuro, @fuente_sistema, @tamano_fuente, @animaciones_habilitadas,
                            @velocidad_animacion, @sonidos_habilitados, @volumen_sonidos,
                            @color_primario, @color_secundario, @color_fondo,
                            @tiempo_sesion_minutos, @max_intentos_login, @validacion_segura,
                            @cifrar_datos, @auditoria_completa, @notificacion_accesos,
                            @servidor_bd, @nombre_bd, @usuario_bd, @password_bd)";
                }
                else
                {
                    // Actualizar configuración existente
                    sql = @"UPDATE configuracion_sistema SET 
                           nombre_hospital = @nombre_hospital,
                           direccion_hospital = @direccion_hospital,
                           telefono_hospital = @telefono_hospital,
                           email_contacto = @email_contacto,
                           sitio_web = @sitio_web,
                           nit = @nit,
                           idioma = @idioma,
                           backup_automatico = @backup_automatico,
                           dias_entre_backups = @dias_entre_backups,
                           log_actividades = @log_actividades,
                           tema = @tema,
                           modo_oscuro = @modo_oscuro,
                           fuente_sistema = @fuente_sistema,
                           tamano_fuente = @tamano_fuente,
                           animaciones_habilitadas = @animaciones_habilitadas,
                           velocidad_animacion = @velocidad_animacion,
                           sonidos_habilitados = @sonidos_habilitados,
                           volumen_sonidos = @volumen_sonidos,
                           color_primario = @color_primario,
                           color_secundario = @color_secundario,
                           color_fondo = @color_fondo,
                           tiempo_sesion_minutos = @tiempo_sesion_minutos,
                           max_intentos_login = @max_intentos_login,
                           validacion_segura = @validacion_segura,
                           cifrar_datos = @cifrar_datos,
                           auditoria_completa = @auditoria_completa,
                           notificacion_accesos = @notificacion_accesos,
                           servidor_bd = @servidor_bd,
                           nombre_bd = @nombre_bd,
                           usuario_bd = @usuario_bd,
                           password_bd = @password_bd
                           WHERE id = @id";
                    
                    parametros.Add(new MySqlParameter("@id", Id));
                }
                
                // Agregar parámetros
                parametros.AddRange(new MySqlParameter[] {
                    new MySqlParameter("@nombre_hospital", NombreHospital),
                    new MySqlParameter("@direccion_hospital", DireccionHospital),
                    new MySqlParameter("@telefono_hospital", TelefonoHospital),
                    new MySqlParameter("@email_contacto", EmailContacto),
                    new MySqlParameter("@sitio_web", SitioWeb),
                    new MySqlParameter("@nit", NIT),
                    new MySqlParameter("@idioma", Idioma),
                    new MySqlParameter("@backup_automatico", BackupAutomatico),
                    new MySqlParameter("@dias_entre_backups", DiasEntreBackups),
                    new MySqlParameter("@log_actividades", LogActividades),
                    new MySqlParameter("@tema", Tema),
                    new MySqlParameter("@modo_oscuro", ModoOscuro),
                    new MySqlParameter("@fuente_sistema", FuenteSistema),
                    new MySqlParameter("@tamano_fuente", TamanoFuente),
                    new MySqlParameter("@animaciones_habilitadas", AnimacionesHabilitadas),
                    new MySqlParameter("@velocidad_animacion", VelocidadAnimacion),
                    new MySqlParameter("@sonidos_habilitados", SonidosHabilitados),
                    new MySqlParameter("@volumen_sonidos", VolumenSonidos),
                    new MySqlParameter("@color_primario", ColorPrimario),
                    new MySqlParameter("@color_secundario", ColorSecundario),
                    new MySqlParameter("@color_fondo", ColorFondo),
                    new MySqlParameter("@tiempo_sesion_minutos", TiempoSesionMinutos),
                    new MySqlParameter("@max_intentos_login", MaxIntentosLogin),
                    new MySqlParameter("@validacion_segura", ValidacionSegura),
                    new MySqlParameter("@cifrar_datos", CifrarDatos),
                    new MySqlParameter("@auditoria_completa", AuditoriaCompleta),
                    new MySqlParameter("@notificacion_accesos", NotificacionAccesos),
                    new MySqlParameter("@servidor_bd", ServidorBD),
                    new MySqlParameter("@nombre_bd", NombreBD),
                    new MySqlParameter("@usuario_bd", UsuarioBD),
                    new MySqlParameter("@password_bd", PasswordBD)
                });
                
                int resultado = ConexionBD.EjecutarComando(sql, parametros.ToArray());
                
                if (resultado > 0)
                {
                    // Guardar usuarios bloqueados
                    GuardarUsuariosBloqueados();
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al guardar configuración en BD: {ex.Message}",
                    "Error de Configuración",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
                return false;
            }
        }

        public void RestaurarPorDefecto()
        {
            // Configuración General
            NombreHospital = "Hospital General";
            DireccionHospital = "";
            TelefonoHospital = "";
            EmailContacto = "";
            SitioWeb = "";
            NIT = "";
            Idioma = "Español";
            BackupAutomatico = false;
            DiasEntreBackups = 7;
            LogActividades = true;

            // Configuración de Apariencia
            Tema = "Claro";
            ModoOscuro = false;
            FuenteSistema = "Arial";
            TamanoFuente = 12;
            AnimacionesHabilitadas = true;
            VelocidadAnimacion = 5;
            SonidosHabilitados = true;
            VolumenSonidos = 50;
            ColorPrimario = "#ADD8E6";
            ColorSecundario = "#90EE90";
            ColorFondo = "#FFFFFF";

            // Configuración de Seguridad
            TiempoSesionMinutos = 60;
            MaxIntentosLogin = 3;
            ValidacionSegura = true;
            CifrarDatos = true;
            AuditoriaCompleta = true;
            NotificacionAccesos = true;
            UsuariosBloqueados.Clear();

            // Configuración de Base de Datos
            ServidorBD = "localhost";
            NombreBD = "SistemaHospitalario";
            UsuarioBD = "admin";
            PasswordBD = "password";
            CadenaConexion = "";
        }

        // Métodos de utilidad para conversión de colores
        public Color ObtenerColorPrimario()
        {
            return ColorTranslator.FromHtml(ColorPrimario);
        }

        public Color ObtenerColorSecundario()
        {
            return ColorTranslator.FromHtml(ColorSecundario);
        }

        public Color ObtenerColorFondo()
        {
            return ColorTranslator.FromHtml(ColorFondo);
        }

        public void EstablecerColorPrimario(Color color)
        {
            ColorPrimario = ColorTranslator.ToHtml(color);
        }

        public void EstablecerColorSecundario(Color color)
        {
            ColorSecundario = ColorTranslator.ToHtml(color);
        }

        public void EstablecerColorFondo(Color color)
        {
            ColorFondo = ColorTranslator.ToHtml(color);
        }

        // Validaciones
        public List<string> ValidarConfiguracion()
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(NombreHospital))
                errores.Add("El nombre del hospital es obligatorio.");

            if (TiempoSesionMinutos < 5)
                errores.Add("El tiempo de sesión debe ser de al menos 5 minutos.");

            if (MaxIntentosLogin < 1)
                errores.Add("Debe permitir al menos 1 intento de login.");

            if (DiasEntreBackups < 1)
                errores.Add("Los días entre backups deben ser al menos 1.");

            if (TamanoFuente < 8 || TamanoFuente > 72)
                errores.Add("El tamaño de fuente debe estar entre 8 y 72 puntos.");

            return errores;
        }
        
        /// <summary>
        /// Carga la lista de usuarios bloqueados desde la base de datos
        /// </summary>
        private void CargarUsuariosBloqueados()
        {
            try
            {
                UsuariosBloqueados.Clear();
                string sql = "SELECT email_usuario FROM usuarios_bloqueados ORDER BY fecha_bloqueo DESC";
                
                using (var reader = ConexionBD.EjecutarConsulta(sql))
                {
                    while (reader != null && reader.Read())
                    {
                        UsuariosBloqueados.Add(reader.GetString("email_usuario"));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al cargar usuarios bloqueados: {ex.Message}",
                    "Error de Base de Datos",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning
                );
            }
        }
        
        /// <summary>
        /// Guarda la lista de usuarios bloqueados en la base de datos
        /// </summary>
        private void GuardarUsuariosBloqueados()
        {
            try
            {
                // Limpiar usuarios bloqueados existentes
                ConexionBD.EjecutarComando("DELETE FROM usuarios_bloqueados");
                
                // Insertar usuarios bloqueados actuales
                foreach (var usuario in UsuariosBloqueados)
                {
                    string sql = "INSERT INTO usuarios_bloqueados (email_usuario, razon_bloqueo) VALUES (@email, @razon)";
                    ConexionBD.EjecutarComando(sql, 
                        new MySqlParameter("@email", usuario),
                        new MySqlParameter("@razon", "Bloqueado por administrador")
                    );
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al guardar usuarios bloqueados: {ex.Message}",
                    "Error de Base de Datos",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning
                );
            }
        }
        
        /// <summary>
        /// Agrega un usuario a la lista de bloqueados
        /// </summary>
        /// <param name="emailUsuario">Email del usuario a bloquear</param>
        /// <param name="razon">Razón del bloqueo</param>
        /// <returns>True si se agregó exitosamente</returns>
        public bool BloquearUsuario(string emailUsuario, string razon = "Bloqueado por administrador")
        {
            try
            {
                if (!UsuariosBloqueados.Contains(emailUsuario))
                {
                    UsuariosBloqueados.Add(emailUsuario);
                    
                    string sql = "INSERT INTO usuarios_bloqueados (email_usuario, razon_bloqueo) VALUES (@email, @razon)";
                    int resultado = ConexionBD.EjecutarComando(sql,
                        new MySqlParameter("@email", emailUsuario),
                        new MySqlParameter("@razon", razon)
                    );
                    
                    return resultado > 0;
                }
                return true; // Ya está bloqueado
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al bloquear usuario: {ex.Message}",
                    "Error de Base de Datos",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
                return false;
            }
        }
        
        /// <summary>
        /// Desbloquea un usuario
        /// </summary>
        /// <param name="emailUsuario">Email del usuario a desbloquear</param>
        /// <returns>True si se desbloqué exitosamente</returns>
        public bool DesbloquearUsuario(string emailUsuario)
        {
            try
            {
                UsuariosBloqueados.Remove(emailUsuario);
                
                string sql = "DELETE FROM usuarios_bloqueados WHERE email_usuario = @email";
                int resultado = ConexionBD.EjecutarComando(sql,
                    new MySqlParameter("@email", emailUsuario)
                );
                
                return resultado > 0;
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al desbloquear usuario: {ex.Message}",
                    "Error de Base de Datos",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
                return false;
            }
        }
        
        /// <summary>
        /// Limpia todos los usuarios bloqueados
        /// </summary>
        /// <returns>True si se limpiaron exitosamente</returns>
        public bool LimpiarUsuariosBloqueados()
        {
            try
            {
                UsuariosBloqueados.Clear();
                
                string sql = "DELETE FROM usuarios_bloqueados";
                int resultado = ConexionBD.EjecutarComando(sql);
                
                return true; // Siempre retorna true, aunque no haya registros que eliminar
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    $"Error al limpiar usuarios bloqueados: {ex.Message}",
                    "Error de Base de Datos",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error
                );
                return false;
            }
        }
    }
}
