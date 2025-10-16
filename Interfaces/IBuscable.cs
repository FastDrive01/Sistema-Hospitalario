using System;
using System.Collections.Generic;

namespace SistemaHospitalario.Interfaces
{
    /// <summary>
    /// Interface IBuscable para operaciones de búsqueda especializada
    /// Requisito: al menos 3 interfaces/clases abstractas
    /// </summary>
    /// <typeparam name="T">Tipo de entidad en la cual buscar</typeparam>
    public interface IBuscable<T> where T : class
    {
        /// <summary>
        /// Busca entidades por nombre
        /// </summary>
        /// <param name="nombre">Nombre a buscar</param>
        /// <returns>Lista de entidades encontradas</returns>
        List<T> BuscarPorNombre(string nombre);
        
        /// <summary>
        /// Busca entidades por criterios múltiples
        /// </summary>
        /// <param name="criterios">Diccionario de criterios de búsqueda</param>
        /// <returns>Lista de entidades que cumplen los criterios</returns>
        List<T> BuscarPorCriterios(Dictionary<string, object> criterios);
        
        /// <summary>
        /// Busca entidades por rango de fechas
        /// </summary>
        /// <param name="fechaInicio">Fecha inicial del rango</param>
        /// <param name="fechaFin">Fecha final del rango</param>
        /// <returns>Lista de entidades en el rango</returns>
        List<T> BuscarPorRangoFechas(DateTime fechaInicio, DateTime fechaFin);
        
        /// <summary>
        /// Busca entidades por texto libre
        /// </summary>
        /// <param name="texto">Texto a buscar en cualquier campo</param>
        /// <returns>Lista de entidades que contienen el texto</returns>
        List<T> BuscarPorTexto(string texto);
        
        /// <summary>
        /// Filtra entidades activas/inactivas
        /// </summary>
        /// <param name="activo">True para activos, false para inactivos</param>
        /// <returns>Lista filtrada</returns>
        List<T> FiltrarPorEstado(bool activo);
        
        /// <summary>
        /// Obtiene entidades ordenadas por un campo específico
        /// </summary>
        /// <param name="campo">Campo por el cual ordenar</param>
        /// <param name="ascendente">True para orden ascendente</param>
        /// <returns>Lista ordenada</returns>
        List<T> OrdenarPor(string campo, bool ascendente = true);
    }
}