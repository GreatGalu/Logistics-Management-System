namespace Logistics_Management_System.Domain.Interfaces;

/// <summary>
/// Contrato de una pila LIFO genérica.
/// </summary>
/// <typeparam name="T">Tipo de elemento almacenado.</typeparam>
public interface IStack<T>
{
    /// <summary>Número de elementos actualmente en la pila.</summary>
    int Count { get; }

    /// <summary>Inserta un elemento en la cima de la pila.</summary>
    void Push(T item);

    /// <summary>
    /// Extrae y devuelve el elemento de la cima.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la pila está vacía.</exception>
    T Pop();

    /// <summary>
    /// Devuelve el elemento de la cima sin extraerlo.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la pila está vacía.</exception>
    T Peek();

    /// <summary>Indica si la pila no contiene elementos.</summary>
    bool IsEmpty { get; }
}
