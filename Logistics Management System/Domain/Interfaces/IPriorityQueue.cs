namespace Logistics_Management_System.Domain.Interfaces;

/// <summary>
/// Contrato de una cola de prioridad mínima genérica.
/// El elemento con menor valor de clave tiene mayor prioridad.
/// </summary>
/// <typeparam name="T">Tipo de elemento almacenado.</typeparam>
public interface IPriorityQueue<T>
{
    /// <summary>Número de elementos en la cola.</summary>
    int Count { get; }

    /// <summary>Indica si la cola está vacía.</summary>
    bool IsEmpty { get; }

    /// <summary>
    /// Inserta un elemento con la clave de prioridad indicada.
    /// Menor clave = mayor prioridad (min-heap).
    /// </summary>
    /// <param name="item">Elemento a encolar.</param>
    /// <param name="priority">Clave de prioridad (menor = más urgente).</param>
    void Enqueue(T item, double priority);

    /// <summary>
    /// Extrae y devuelve el elemento con la menor clave de prioridad.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la cola está vacía.</exception>
    T Dequeue();

    /// <summary>
    /// Devuelve el elemento de mayor prioridad sin extraerlo.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si la cola está vacía.</exception>
    T Peek();
}
