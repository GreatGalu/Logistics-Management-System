using Logistics_Management_System.Domain.Interfaces;

namespace Logistics_Management_System.DataStructures;

/// <summary>
/// Pila LIFO implementada con nodos enlazados (lista enlazada simple).
/// NO usa System.Collections.Generic. Las referencias huérfanas se nulificarán
/// explícitamente al hacer <see cref="Pop"/> para evitar retención en el Managed Heap.
/// </summary>
/// <typeparam name="T">Tipo de elemento almacenado.</typeparam>
public sealed class LinkedAuditStack<T> : IStack<T>
{
    // ── Nodo enlazado interno ────────────────────────────────────────────────

    private sealed class StackNode
    {
        public T         Value;
        public StackNode? Next;

        public StackNode(T value)
        {
            Value = value;
            Next  = null;
        }
    }

    // ── Estado de la pila ────────────────────────────────────────────────────

    private StackNode? _top;   // Cima de la pila
    private int        _count; // Contador de elementos

    // ── Propiedades de la interfaz ───────────────────────────────────────────

    /// <inheritdoc/>
    public int  Count   => _count;

    /// <inheritdoc/>
    public bool IsEmpty => _count == 0;

    // ── Métodos públicos ─────────────────────────────────────────────────────

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(1).</remarks>
    public void Push(T item)
    {
        StackNode node = new(item);
        node.Next = _top;  // Encadenar con el nodo actual de la cima
        _top      = node;
        _count++;
    }

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(1).</remarks>
    public T Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("La pila de auditoría está vacía.");

        T value = _top!.Value;

        // Avanzar la cima y nulificar el enlace del nodo extraído (limpieza de memoria)
        StackNode orphan = _top!;
        _top             = _top.Next;
        orphan.Next      = default!; // Nulificar referencia huérfana
        orphan           = default!;
        _count--;

        return value;
    }

    /// <inheritdoc/>
    /// <remarks>Complejidad: O(1).</remarks>
    public T Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("La pila de auditoría está vacía.");
        return _top!.Value;
    }
}
