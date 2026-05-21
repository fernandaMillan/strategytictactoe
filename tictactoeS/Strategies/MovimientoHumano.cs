using TicTacToe.Models;

namespace TicTacToe.Strategies;

// Estrategia de movimiento controlada por el jugador humano
// La posición se asigna desde la interfaz gráfica antes de llamar a ObtenerMovimiento
public class MovimientoHumano : IEstrategiaMovimiento
{
    // Posición que el humano seleccionó al hacer clic en un botón del tablero
    public int PosicionSeleccionada { get; set; }

    // Devuelve la posición que fue establecida externamente por la UI
    public int ObtenerMovimiento(Tablero tablero, string simbolo)
    {
        return PosicionSeleccionada;
    }
}