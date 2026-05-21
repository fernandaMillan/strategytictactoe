using TicTacToe.Models;

namespace TicTacToe.Strategies;

// Interfaz que define el contrato para todas las estrategias de movimiento
// Cualquier tipo de jugador (humano o CPU) debe implementar este método
public interface IEstrategiaMovimiento
{
    // Devuelve la posición (0-8) donde se realizará el movimiento
    int ObtenerMovimiento(Tablero tablero, string simbolo);
}