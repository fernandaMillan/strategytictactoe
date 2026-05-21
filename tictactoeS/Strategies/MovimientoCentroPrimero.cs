using TicTacToe.Models;

namespace TicTacToe.Strategies;

// Estrategia de movimiento que prioriza ocupar el centro del tablero (posición 4)
// Si el centro ya está ocupado, elige una casilla aleatoria
public class MovimientoCentroPrimero : IEstrategiaMovimiento
{
    // Instancia de Random para cuando el centro ya esté tomado
    private Random random = new Random();

    // Intenta tomar el centro; si no está disponible, elige aleatoriamente
    public int ObtenerMovimiento(Tablero tablero, string simbolo)
    {
        // La posición 4 es el centro del tablero (índice en array de 9 casillas)
        if (tablero.EstaDisponible(4))
            return 4;

        // El centro está ocupado: obtiene las casillas libres restantes
        List<int> disponibles = tablero.ObtenerCasillasDisponibles();

        // Si no hay casillas disponibles, devuelve -1 como señal de error
        if (disponibles.Count == 0)
            return -1;

        // Elige una casilla libre al azar
        int indice = random.Next(disponibles.Count);
        return disponibles[indice];
    }
}