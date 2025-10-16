using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaHospitalario.Entidades;
using SistemaHospitalario.Datos;
using MySql.Data.MySqlClient;

namespace SistemaHospitalario.Repositorios
{
    /// <summary>
    /// Repositorio de Inventario - Conectado a MySQL
    /// </summary>
    public class RepositorioInventario
    {
        /// <summary>
        /// Obtiene todos los artículos del inventario
        /// </summary>
        public List<Inventario> ObtenerTodos()
        {
            var articulos = new List<Inventario>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT * FROM inventario 
                    ORDER BY nombre"))
                {
                    while (reader?.Read() == true)
                    {
                        articulos.Add(CrearInventarioDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener inventario: {ex.Message}");
            }
            return articulos;
        }

        /// <summary>
        /// Obtiene un artículo por su ID
        /// </summary>
        public Inventario ObtenerPorId(int id)
        {
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT * FROM inventario WHERE id = @id", 
                    new MySqlParameter("@id", id)))
                {
                    if (reader?.Read() == true)
                    {
                        return CrearInventarioDesdeReader(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener artículo: {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Guarda o actualiza un artículo en la base de datos
        /// </summary>
        public bool Guardar(Inventario articulo)
        {
            try
            {
                if (articulo == null) return false;

                // Validar datos
                if (string.IsNullOrEmpty(articulo.Nombre?.Trim()))
                {
                    MessageBox.Show("El nombre del artículo es obligatorio.");
                    return false;
                }

                if (string.IsNullOrEmpty(articulo.CodigoArticulo?.Trim()))
                {
                    MessageBox.Show("El código del artículo es obligatorio.");
                    return false;
                }

                // Verificar código único
                if (ExisteCodigo(articulo.CodigoArticulo, articulo.Id))
                {
                    MessageBox.Show("Ya existe un artículo con ese código.");
                    return false;
                }

                if (articulo.Id == 0)
                {
                    return Insertar(articulo);
                }
                else
                {
                    return Actualizar(articulo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar artículo: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Inserta un nuevo artículo
        /// </summary>
        private bool Insertar(Inventario articulo)
        {
            string sql = @"INSERT INTO inventario 
                          (codigo_articulo, nombre, descripcion, categoria, unidad_medida, 
                           cantidad_minima, cantidad_actual, precio_costo, precio_venta,
                           fecha_ingreso, fecha_vencimiento, proveedor, requiere_receta, 
                           controlado, activo) 
                          VALUES 
                          (@codigo_articulo, @nombre, @descripcion, @categoria, @unidad_medida,
                           @cantidad_minima, @cantidad_actual, @precio_costo, @precio_venta,
                           @fecha_ingreso, @fecha_vencimiento, @proveedor, @requiere_receta,
                           @controlado, @activo)";
            
            var parametros = CrearParametrosInventario(articulo);
            int resultado = ConexionBD.EjecutarComando(sql, parametros);
            return resultado > 0;
        }

        /// <summary>
        /// Actualiza un artículo existente
        /// </summary>
        private bool Actualizar(Inventario articulo)
        {
            string sql = @"UPDATE inventario SET 
                          codigo_articulo = @codigo_articulo, nombre = @nombre, 
                          descripcion = @descripcion, categoria = @categoria,
                          unidad_medida = @unidad_medida, cantidad_minima = @cantidad_minima,
                          cantidad_actual = @cantidad_actual, precio_costo = @precio_costo,
                          precio_venta = @precio_venta, fecha_ingreso = @fecha_ingreso,
                          fecha_vencimiento = @fecha_vencimiento, proveedor = @proveedor,
                          requiere_receta = @requiere_receta, controlado = @controlado,
                          activo = @activo
                          WHERE id = @id";
            
            var parametros = CrearParametrosInventario(articulo);
            var parametroId = new MySqlParameter("@id", articulo.Id);
            var todosParametros = new List<MySqlParameter>(parametros) { parametroId };
            
            int resultado = ConexionBD.EjecutarComando(sql, todosParametros.ToArray());
            return resultado > 0;
        }

        /// <summary>
        /// Elimina un artículo
        /// </summary>
        public bool Eliminar(int id)
        {
            try
            {
                string sql = "DELETE FROM inventario WHERE id = @id";
                int resultado = ConexionBD.EjecutarComando(sql, new MySqlParameter("@id", id));
                
                if (resultado > 0)
                {
                    // Reorganizar IDs para mantener continuidad
                    ConexionBD.ReorganizarIDs("inventario");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar artículo: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Busca artículos por nombre o código
        /// </summary>
        public List<Inventario> Buscar(string termino)
        {
            if (string.IsNullOrEmpty(termino))
                return new List<Inventario>();
                
            var articulos = new List<Inventario>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT * FROM inventario 
                    WHERE nombre LIKE @termino OR codigo_articulo LIKE @termino
                    ORDER BY nombre", 
                    new MySqlParameter("@termino", $"%{termino}%")))
                {
                    while (reader?.Read() == true)
                    {
                        articulos.Add(CrearInventarioDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar artículos: {ex.Message}");
            }
            return articulos;
        }

        /// <summary>
        /// Obtiene artículos con stock bajo
        /// </summary>
        public List<Inventario> ObtenerStockBajo()
        {
            var articulos = new List<Inventario>();
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT * FROM inventario 
                    WHERE cantidad_actual <= cantidad_minima AND activo = 1
                    ORDER BY nombre"))
                {
                    while (reader?.Read() == true)
                    {
                        articulos.Add(CrearInventarioDesdeReader(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener stock bajo: {ex.Message}");
            }
            return articulos;
        }

        /// <summary>
        /// Crea los parámetros MySql para un artículo
        /// </summary>
        private MySqlParameter[] CrearParametrosInventario(Inventario articulo)
        {
            return new MySqlParameter[]
            {
                new MySqlParameter("@codigo_articulo", articulo.CodigoArticulo?.Trim() ?? ""),
                new MySqlParameter("@nombre", articulo.Nombre?.Trim() ?? ""),
                new MySqlParameter("@descripcion", (object)articulo.Descripcion?.Trim() ?? DBNull.Value),
                new MySqlParameter("@categoria", (object)articulo.Categoria?.Trim() ?? DBNull.Value),
                new MySqlParameter("@unidad_medida", (object)articulo.UnidadMedida?.Trim() ?? DBNull.Value),
                new MySqlParameter("@cantidad_minima", articulo.CantidadMinima),
                new MySqlParameter("@cantidad_actual", articulo.CantidadActual),
                new MySqlParameter("@precio_costo", articulo.PrecioCosto),
                new MySqlParameter("@precio_venta", articulo.PrecioVenta),
                new MySqlParameter("@fecha_ingreso", (object)articulo.FechaIngreso ?? DBNull.Value),
                new MySqlParameter("@fecha_vencimiento", (object)articulo.FechaVencimiento ?? DBNull.Value),
                new MySqlParameter("@proveedor", (object)articulo.Proveedor?.Trim() ?? DBNull.Value),
                new MySqlParameter("@requiere_receta", articulo.RequiereReceta),
                new MySqlParameter("@controlado", articulo.Controlado),
                new MySqlParameter("@activo", articulo.Activo)
            };
        }

        /// <summary>
        /// Crea un objeto Inventario desde un MySqlDataReader
        /// </summary>
        private Inventario CrearInventarioDesdeReader(MySqlDataReader reader)
        {
            var articulo = new Inventario
            {
                Id = reader.GetInt32("id"),
                CodigoArticulo = reader.GetString("codigo_articulo"),
                Nombre = reader.GetString("nombre"),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion")) ? null : reader.GetString("descripcion"),
                Categoria = reader.IsDBNull(reader.GetOrdinal("categoria")) ? null : reader.GetString("categoria"),
                UnidadMedida = reader.IsDBNull(reader.GetOrdinal("unidad_medida")) ? null : reader.GetString("unidad_medida"),
                CantidadMinima = reader.GetInt32("cantidad_minima"),
                CantidadActual = reader.GetInt32("cantidad_actual"),
                PrecioCosto = reader.GetDecimal("precio_costo"),
                PrecioVenta = reader.GetDecimal("precio_venta"),
                FechaIngreso = reader.IsDBNull(reader.GetOrdinal("fecha_ingreso")) ? (DateTime?)null : reader.GetDateTime("fecha_ingreso"),
                FechaVencimiento = reader.IsDBNull(reader.GetOrdinal("fecha_vencimiento")) ? (DateTime?)null : reader.GetDateTime("fecha_vencimiento"),
                Proveedor = reader.IsDBNull(reader.GetOrdinal("proveedor")) ? null : reader.GetString("proveedor"),
                RequiereReceta = reader.GetBoolean("requiere_receta"),
                Controlado = reader.GetBoolean("controlado"),
                Activo = reader.GetBoolean("activo"),
                FechaCreacion = reader.GetDateTime("fecha_creacion"),
                FechaActualizacion = reader.GetDateTime("fecha_actualizacion")
            };
            
            return articulo;
        }

        /// <summary>
        /// Verifica si existe un código de artículo
        /// </summary>
        private bool ExisteCodigo(string codigo, int excludeId = 0)
        {
            if (string.IsNullOrEmpty(codigo))
                return false;
                
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(
                    "SELECT COUNT(*) as count FROM inventario WHERE codigo_articulo = @codigo AND id != @excludeId", 
                    new MySqlParameter("@codigo", codigo.Trim()),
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
                MessageBox.Show($"Error al verificar código: {ex.Message}");
            }
            return false;
        }

        /// <summary>
        /// Obtiene estadísticas del inventario
        /// </summary>
        public Dictionary<string, object> ObtenerEstadisticas()
        {
            var estadisticas = new Dictionary<string, object>();
            
            try
            {
                using (var reader = ConexionBD.EjecutarConsulta(@"
                    SELECT 
                        COUNT(*) as total,
                        SUM(CASE WHEN activo = 1 THEN 1 ELSE 0 END) as activos,
                        SUM(CASE WHEN cantidad_actual <= cantidad_minima THEN 1 ELSE 0 END) as stock_bajo,
                        SUM(cantidad_actual * precio_costo) as valor_total
                    FROM inventario"))
                {
                    if (reader?.Read() == true)
                    {
                        estadisticas["Total"] = reader.GetInt32("total");
                        estadisticas["Activos"] = reader.GetInt32("activos");
                        estadisticas["StockBajo"] = reader.GetInt32("stock_bajo");
                        estadisticas["ValorTotal"] = reader.GetDecimal("valor_total");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al obtener estadísticas: {ex.Message}");
            }
            
            return estadisticas;
        }
    }
}