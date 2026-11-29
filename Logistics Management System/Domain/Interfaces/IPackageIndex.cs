using Logistics_Management_System.Domain.Entities;

namespace Logistics_Management_System.Domain.Interfaces;

/// <summary>
/// Contrato de un índice de paquetes que permite búsqueda eficiente por número de guía.
/// </summary>
public interface IPackageIndex
{
    /// <summary>Número total de paquetes en el índice.</summary>
    int Count { get; }

    /// <summary>
    /// Inserta un paquete en el índice.
    /// </summary>
    /// <param name="package">Paquete a indexar.</param>
    void Insert(Package package);

    /// <summary>
    /// Busca un paquete por su número de guía (TrackingNumber).
    /// </summary>
    /// <param name="trackingNumber">Guía a buscar.</param>
    /// <returns>El paquete encontrado, o <c>null</c> si no existe.</returns>
    Package? Search(string trackingNumber);

    /// <summary>
    /// Elimina el paquete con el número de guía indicado del índice.
    /// </summary>
    /// <param name="trackingNumber">Guía del paquete a eliminar.</param>
    /// <returns><c>true</c> si se eliminó; <c>false</c> si no se encontró.</returns>
    bool Delete(string trackingNumber);

    /// <summary>
    /// Devuelve todos los paquetes en orden ascendente de número de guía
    /// mediante recorrido In-Order del árbol.
    /// </summary>
    /// <returns>Arreglo de paquetes ordenados.</returns>
    Package[] GetAllInOrder();
}
