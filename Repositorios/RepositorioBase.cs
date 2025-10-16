using System;
using System.Collections.Generic;
using System.Linq;
using SistemaHospitalario.Interfaces;

namespace SistemaHospitalario.Repositorios
{
    /// <summary>
    /// Clase abstracta RepositorioBase - Implementa funcionalidades comunes
    /// Requisito: al menos 3 interfaces/clases abstractas
    /// </summary>
    /// <typeparam name="T">Tipo de entidad del repositorio</typeparam>
    public abstract class RepositorioBase<T> : IGestionable<T>, IBuscable<T> where T : class
    {
        // Lista protegida para almacenar entidades - Requisito: uso de listas
        protected List<T> entidades;
        
        // Contador para generar IDs únicos
        protected int siguienteId;
        
        // Constructor base
        public RepositorioBase()
        {
            entidades = new List<T>();
            siguienteId = 1;
        }
        
        // Método abstracto para obtener el ID de una entidad
        protected abstract int ObtenerIdEntidad(T entidad);
        
        // Método abstracto para establecer el ID de una entidad
        protected abstract void EstablecerIdEntidad(T entidad, int id);
        
        // Método abstracto para validar entidad antes de operaciones
        protected abstract bool ValidarEntidad(T entidad);
        
        // Método abstracto para obtener nombre de la entidad para búsquedas
        protected abstract string ObtenerNombreEntidad(T entidad);
        
        // Implementación de IGestionable - Agregar entidad
        public virtual int Agregar(T entidad)
        {
            if (entidad == null)
                throw new ArgumentNullException(nameof(entidad));
                
            if (!ValidarEntidad(entidad))
                throw new ArgumentException("La entidad no es válida", nameof(entidad));
                
            EstablecerIdEntidad(entidad, siguienteId);
            entidades.Add(entidad);
            
            return siguienteId++;
        }
        
        // Implementación de IGestionable - Obtener por ID
        public virtual T ObtenerPorId(int id)
        {
            return entidades.FirstOrDefault(e => ObtenerIdEntidad(e) == id);
        }
        
        // Implementación de IGestionable - Obtener todos
        public virtual List<T> ObtenerTodos()
        {
            return new List<T>(entidades);
        }
        
        // Implementación de IGestionable - Actualizar
        public virtual bool Actualizar(T entidad)
        {
            if (entidad == null || !ValidarEntidad(entidad))
                return false;
                
            var id = ObtenerIdEntidad(entidad);
            var indice = entidades.FindIndex(e => ObtenerIdEntidad(e) == id);
            
            if (indice >= 0)
            {
                entidades[indice] = entidad;
                return true;
            }
            
            return false;
        }
        
        // Implementación de IGestionable - Eliminar
        public virtual bool Eliminar(int id)
        {
            var entidad = ObtenerPorId(id);
            if (entidad != null)
            {
                return entidades.Remove(entidad);
            }
            
            return false;
        }
        
        // Implementación de IGestionable - Contar
        public virtual int Contar()
        {
            return entidades.Count;
        }
        
        // Implementación de IGestionable - Existe
        public virtual bool Existe(int id)
        {
            return entidades.Any(e => ObtenerIdEntidad(e) == id);
        }
        
        // Implementación de IBuscable - Buscar por nombre
        public virtual List<T> BuscarPorNombre(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                return new List<T>();
                
            return entidades
                .Where(e => ObtenerNombreEntidad(e)
                    .Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        
        // Implementación de IBuscable - Buscar por criterios (implementación base)
        public virtual List<T> BuscarPorCriterios(Dictionary<string, object> criterios)
        {
            // Implementación básica - las clases derivadas pueden sobrescribir
            return entidades.ToList();
        }
        
        // Implementación de IBuscable - Buscar por rango de fechas (implementación base)
        public virtual List<T> BuscarPorRangoFechas(DateTime fechaInicio, DateTime fechaFin)
        {
            // Implementación básica - las clases derivadas deben sobrescribir
            return entidades.ToList();
        }
        
        // Implementación de IBuscable - Buscar por texto libre
        public virtual List<T> BuscarPorTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return new List<T>();
                
            return entidades
                .Where(e => ObtenerNombreEntidad(e)
                    .Contains(texto, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        
        // Implementación de IBuscable - Filtrar por estado (implementación base)
        public virtual List<T> FiltrarPorEstado(bool activo)
        {
            // Implementación básica - las clases derivadas deben sobrescribir
            return entidades.ToList();
        }
        
        // Implementación de IBuscable - Ordenar por campo (implementación base)
        public virtual List<T> OrdenarPor(string campo, bool ascendente = true)
        {
            // Implementación básica por nombre
            var lista = entidades.ToList();
            
            if (ascendente)
            {
                return lista.OrderBy(e => ObtenerNombreEntidad(e)).ToList();
            }
            else
            {
                return lista.OrderByDescending(e => ObtenerNombreEntidad(e)).ToList();
            }
        }
        
        // Métodos adicionales útiles
        
        // Método que retorna List<T> - Obtener primeros N elementos
        public virtual List<T> ObtenerPrimeros(int cantidad)
        {
            return entidades.Take(cantidad).ToList();
        }
        
        // Método que retorna List<T> - Obtener últimos N elementos
        public virtual List<T> ObtenerUltimos(int cantidad)
        {
            return entidades.Skip(Math.Max(0, entidades.Count - cantidad)).ToList();
        }
        
        // Método sin retorno - Limpiar repositorio
        public virtual void LimpiarTodo()
        {
            entidades.Clear();
            siguienteId = 1;
        }
        
        // Método que retorna bool - Verificar si está vacío
        public virtual bool EstaVacio()
        {
            return entidades.Count == 0;
        }
        
        // Método que retorna T - Obtener elemento aleatorio
        public virtual T ObtenerAleatorio()
        {
            if (entidades.Count == 0) return null;
            
            var random = new Random();
            var indice = random.Next(entidades.Count);
            return entidades[indice];
        }
        
        // Método que retorna int - Obtener próximo ID disponible
        public virtual int ObtenerProximoId()
        {
            return siguienteId;
        }
    }
}