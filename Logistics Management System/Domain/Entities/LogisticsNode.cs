using Logistics_Management_System.Domain.Enums;

namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Representa un nodo dentro de la red logística (almacén, centro o punto de entrega).
/// </summary>
public sealed class LogisticsNode
{
    /// <summary>Identificador numérico del nodo en el grafo (índice de vértice).</summary>
    public int NodeId { get; }

    /// <summary>Nombre descriptivo del nodo (ej. "Centro Norte").</summary>
    public string Name { get; set; }

    /// <summary>Tipo funcional del nodo dentro de la red.</summary>
    public LogisticsNodeType NodeType { get; set; }

    /// <summary>
    /// Inicializa el nodo con su identificador, nombre y tipo.
    /// </summary>
    public LogisticsNode(int nodeId, string name, LogisticsNodeType nodeType)
    {
        NodeId   = nodeId;
        Name     = name;
        NodeType = nodeType;
    }

    /// <inheritdoc/>
    public override string ToString() => $"[{NodeId}] {Name} ({NodeType})";
}
