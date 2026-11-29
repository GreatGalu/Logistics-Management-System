namespace Logistics_Management_System.Domain.Entities;

/// <summary>
/// Nodo de lista de adyacencia para el grafo ponderado.
/// Representa una arista dirigida desde un vértice de origen hacia <see cref="Destination"/>
/// con un costo en <see cref="Weight"/> (ej. kilómetros o minutos de viaje).
/// La referencia <see cref="Next"/> encadena las aristas del mismo origen como lista enlazada.
/// </summary>
public sealed class RoadEdge
{
    /// <summary>Índice del vértice de destino de esta arista.</summary>
    public int Destination { get; }

    /// <summary>Costo o distancia asociada a esta arista (siempre positivo).</summary>
    public double Weight { get; }

    /// <summary>
    /// Referencia al siguiente nodo en la lista de adyacencia del mismo origen.
    /// <c>null</c> si esta arista es la última en la lista.
    /// </summary>
    public RoadEdge? Next { get; set; }

    /// <summary>
    /// Crea una arista dirigida hacia <paramref name="destination"/> con el peso indicado.
    /// </summary>
    public RoadEdge(int destination, double weight)
    {
        Destination = destination;
        Weight      = weight;
        Next        = null;
    }
}
