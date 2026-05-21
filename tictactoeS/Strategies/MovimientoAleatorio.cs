using TicTacToe.Models;

namespace TicTacToe.Strategies;

// Estrategia de movimiento que elige una casilla al azar entre las disponibles
public class MovimientoAleatorio : IEstrategiaMovimiento
{
    // Instancia de Random para generar números aleatorios
    private Random random = new Random();

    // Selecciona una posición aleatoria entre las casillas libres del tablero
    public int ObtenerMovimiento(Tablero tablero, string simbolo)
    {
        // Obtiene la lista de casillas que aún no han sido ocupadas
        List<int> disponibles = tablero.ObtenerCasillasDisponibles();

        // Si no hay casillas disponibles, devuelve -1 como señal de error
        if (disponibles.Count == 0)
            return -1;

        // Elige un índice aleatorio y devuelve la casilla correspondiente
        int indice = random.Next(disponibles.Count);
        return disponibles[indice];
    }
}