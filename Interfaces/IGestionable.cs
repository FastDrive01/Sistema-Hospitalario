using System;
using System.Collections.Generic;

namespace SistemaHospitalario.Interfaces
{
    /// <summary>
    /// Interface genérica IGestionable para operaciones CRUD
    /// Requisito: al menos 3 interfaces/clases abstractas
    /// </summary>
    /// <typeparam name="T">Tipo de entidad a gestionar</typeparam>
    public interface IGestionable<T> where T : class
    {
        /// <summary>
        /// Agrega una nueva entidad
        /// </summary>
        /// <param name="entidad">Entidad a agregar</param>
        /// <returns>ID de la entidad creada</returns>
        int Agregar(T entidad);
        
        /// <summary>
        /// Obtiene una entidad por su ID
        /// </summary>
        /// <param name="id">ID de la entidad</param>
        /// <returns>Entidad encontrada o null</returns>
        T ObtenerPorId(int id);
        
        /// <summary>
        /// Obtiene todas las entidades
        /// </summary>
        /// <returns>Lista de todas las entidades</returns>
        List<T> ObtenerTodos();
        
        /// <summary>
        /// Actualiza una entidad existente
        /// </summary>
        /// <param name="entidad">Entidad con datos actualizados</param>
        /// <returns>True si se actualizó correctamente</returns>
        bool Actualizar(T entidad);
        
        /// <summary>
        /// Elimina una entidad por su ID
        /// </summary>
        /// <param name="id">ID de la entidad a eliminar</param>
        /// <returns>True si se eliminó correctamente</returns>
        bool Eliminar(int id);
        
        /// <summary>
        /// Cuenta el total de entidades
        /// </summary>
        /// <returns>Número total de entidades</returns>
        int Contar();
        
        /// <summary>
        /// Verifica si existe una entidad con el ID especificado
        /// </summary>
        /// <param name="id">ID a verificar</param>
        /// <returns>True si existe</returns>
        bool Existe(int id);
    }
}